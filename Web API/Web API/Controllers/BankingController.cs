using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Web_API.Models;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankingController(BankingContext context) : ControllerBase
    {
        private readonly BankingContext _context = context;

        /// <summary>
        /// ENDPOINT 1 (VULNERABLE - PHỤC VỤ MINH CHỨNG PoC):
        /// Mô phỏng hệ thống ngân hàng bị lỗ hổng Race Condition (Time-of-Check to Time-of-Use - TOCTOU).
        /// Khi nhận nhiều request đồng thời, cả 15-20 luồng đều đọc số dư cũ trước khi dòng lệnh trừ tiền kịp thực thi.
        /// </summary>
        [HttpPost("transfer-vulnerable")]
        public async Task<IActionResult> TransferVulnerable([FromBody] TransferRequest request)
        {
            if (request.Amount <= 0)
                return BadRequest(new { message = "Số tiền phải lớn hơn 0" });

            if (string.Equals(request.SenderAccountNumber, request.ReceiverAccountNumber, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Tài khoản gửi và tài khoản nhận không được trùng nhau" });

            // BƯỚC 1: Đọc số dư hiện tại của tài khoản
            var sender = await _context.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.AccountNumber == request.SenderAccountNumber);
            var receiver = await _context.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.AccountNumber == request.ReceiverAccountNumber);

            if (sender == null || receiver == null)
                return NotFound(new { message = "Không tìm thấy tài khoản gửi hoặc nhận" });

            // KIỂM TRA ĐIỀU KIỆN (Check):
            if (sender.Balance < request.Amount)
                return BadRequest(new { message = "Số dư tài khoản gửi không đủ" });

            // GIẢ LẬP ĐỘ TRỄ MẠNG / XỬ LÝ NGẪU NHIÊN (50-220ms) để cửa sổ TOCTOU biến thiên thực tế
            try
            {
                await Task.Delay(Random.Shared.Next(50, 220), HttpContext.RequestAborted);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, new { message = "Yêu cầu đã bị hủy bởi người dùng" });
            }

            // BƯỚC 2: Cập nhật trực tiếp số dư (Act) - Không có khóa Concurrency Token
            // LỖ HỔNG: Tài khoản gửi bị lỗi Lost Update (ghi đè số dư tính từ bộ nhớ cũ).
            // Tài khoản nhận được ghi có (cộng dồn) cho mỗi giao dịch được phê duyệt.
            decimal newSenderBalance = sender.Balance - request.Amount;

            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Accounts SET Balance = {newSenderBalance} WHERE AccountNumber = {request.SenderAccountNumber}");

            // Tài khoản đích cộng dồn tiền nhận được từ mỗi request thành công
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Accounts SET Balance = Balance + {request.Amount} WHERE AccountNumber = {request.ReceiverAccountNumber}");

            // Ghi nhận lịch sử giao dịch
            var trans = new Transaction
            {
                SenderAccountNumber = request.SenderAccountNumber,
                ReceiverAccountNumber = request.ReceiverAccountNumber,
                Amount = request.Amount,
                Status = TransactionStatus.Success,
                Note = "Giao dịch thành công (Hệ thống không khóa đồng thời)"
            };
            _context.Transactions.Add(trans);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Giao dịch thành công (Vulnerable Mode)",
                senderBalance = newSenderBalance
            });
        }

        /// <summary>
        /// ENDPOINT 2 (FIXED / SAFE - HIỆN THỰC HÓA VÁ LỖI):
        /// POST /api/Banking/transfer
        /// Chuyển tiền an toàn áp dụng cơ chế phòng thủ Khóa Lạc Quan (Optimistic Concurrency Control).
        /// Sử dụng trường [Timestamp] / RowVersion. Khi phát hiện xung đột, ném DbUpdateConcurrencyException,
        /// tự động Rollback toàn bộ và trả về HTTP 409 Conflict bảo toàn số dư tài khoản.
        /// </summary>
        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferRequest request)
        {
            if (request.Amount <= 0)
                return BadRequest(new { message = "Số tiền phải lớn hơn 0" });

            if (string.Equals(request.SenderAccountNumber, request.ReceiverAccountNumber, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Tài khoản gửi và tài khoản nhận không được trùng nhau" });

            // BƯỚC 1: Đọc tài khoản (EF Core theo dõi thực thể và giá trị RowVersion ban đầu)
            var sender = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == request.SenderAccountNumber);
            var receiver = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == request.ReceiverAccountNumber);

            if (sender == null || receiver == null)
                return NotFound(new { message = "Không tìm thấy tài khoản gửi hoặc nhận" });

            if (sender.Balance < request.Amount)
                return BadRequest(new { message = "Số dư tài khoản gửi không đủ" });

            // Giả lập độ trễ xử lý nghiệp vụ ngẫu nhiên (30-120ms) trước khi ghi nhận giao dịch
            try
            {
                await Task.Delay(Random.Shared.Next(30, 120), HttpContext.RequestAborted);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, new { message = "Yêu cầu đã bị hủy bởi người dùng" });
            }

            // BƯỚC 2: Mở Database Transaction để đảm bảo tính nguyên tử (Atomicity)
            await using var dbTx = await _context.Database.BeginTransactionAsync();

            try
            {
                // Cập nhật số dư
                sender.Balance -= request.Amount;
                receiver.Balance += request.Amount;

                // Ghi lịch sử giao dịch thành công
                _context.Transactions.Add(new Transaction
                {
                    SenderAccountNumber = request.SenderAccountNumber,
                    ReceiverAccountNumber = request.ReceiverAccountNumber,
                    Amount = request.Amount,
                    Status = TransactionStatus.Success,
                    Note = "Giao dịch thành công (Đã kiểm soát xung đột RowVersion)"
                });

                // EF Core sinh câu lệnh: UPDATE Accounts SET Balance = ... WHERE Id = ... AND RowVersion = @originalRowVersion
                // Nếu luồng khác đã cập nhật trước, RowVersion thay đổi -> ném DbUpdateConcurrencyException
                await _context.SaveChangesAsync();
                await dbTx.CommitAsync();

                return Ok(new
                {
                    message = "Giao dịch thành công (Safe Mode)",
                    senderBalance = sender.Balance,
                    receiverBalance = receiver.Balance
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                // PHÁT HIỆN TẤN CÔNG / XUNG ĐỘT RACE CONDITION:
                // 1. Rollback toàn bộ transaction
                await dbTx.RollbackAsync();

                // 2. Xóa sạch ChangeTracker (gỡ bỏ cả sender, receiver và bản ghi Transaction Success bị hủy)
                _context.ChangeTracker.Clear();

                // 3. Ghi lại lịch sử giao dịch với trạng thái Conflict để phục vụ điều tra/audit
                _context.Transactions.Add(new Transaction
                {
                    SenderAccountNumber = request.SenderAccountNumber,
                    ReceiverAccountNumber = request.ReceiverAccountNumber,
                    Amount = request.Amount,
                    Status = TransactionStatus.Conflict,
                    Note = "Phát hiện xung đột đồng thời (Race Condition) - Giao dịch bị từ chối an toàn"
                });
                await _context.SaveChangesAsync();

                // 4. Trả về HTTP 409 Conflict
                return StatusCode(StatusCodes.Status409Conflict, new
                {
                    message = "Giao dịch bị từ chối do xung đột đồng thời (Race Condition). Số dư đã được bảo toàn!",
                    status = "Conflict"
                });
            }
            catch (Exception ex)
            {
                await dbTx.RollbackAsync();
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        // =========================================================================
        // ENDPOINT 3 (RESILIENT - TỐI ƯU CHỐNG RACE CONDITION, REPLAY & DEADLOCK):
        // POST /api/Banking/transfer-resilient
        // Tích hợp 3 cơ chế:
        //   1. Idempotency Check (chống Replay Attack theo IdempotencyKey)
        //   2. Canonical Lock Ordering (sắp xếp thứ tự tài khoản chống Deadlock)
        //   3. OCC (RowVersion) + Smart Retry (Exponential Backoff & Random Jitter)
        //      kèm ghi sổ cái bút toán kép LedgerEntries (DEBIT + CREDIT = 0)
        // =========================================================================
        [HttpPost("transfer-resilient")]
        public async Task<IActionResult> TransferResilient([FromBody] TransferRequest request)
        {
            if (request.Amount <= 0)
                return BadRequest(new { message = "Số tiền phải lớn hơn 0" });

            if (string.IsNullOrWhiteSpace(request.SenderAccountNumber) ||
                string.IsNullOrWhiteSpace(request.ReceiverAccountNumber))
                return BadRequest(new { message = "Tài khoản gửi và tài khoản nhận không được để trống" });

            if (string.Equals(request.SenderAccountNumber, request.ReceiverAccountNumber, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Tài khoản gửi và tài khoản nhận không được trùng nhau" });

            string? idempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey)
                ? null
                : request.IdempotencyKey.Trim();

            // CƠ CHẾ 1: Idempotency Check (Chống Replay Attack)
            if (idempotencyKey != null)
            {
                var existing = await _context.Transactions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.IdempotencyKey == idempotencyKey, HttpContext.RequestAborted);

                if (existing != null)
                {
                    return Ok(new
                    {
                        message = "Giao dịch đã được xử lý trước đó (Idempotency Key trùng lặp)",
                        isDuplicate = true,
                        transactionId = existing.Id,
                        senderAccountNumber = existing.SenderAccountNumber,
                        receiverAccountNumber = existing.ReceiverAccountNumber,
                        amount = existing.Amount,
                        status = existing.Status.ToString(),
                        retryCount = 0
                    });
                }
            }

            // CƠ CHẾ 2: Canonical Lock Ordering (Chống Deadlock chuyển tiền chéo)
            bool senderFirst = string.CompareOrdinal(request.SenderAccountNumber, request.ReceiverAccountNumber) < 0;
            string firstAccountNumber = senderFirst ? request.SenderAccountNumber : request.ReceiverAccountNumber;
            string secondAccountNumber = senderFirst ? request.ReceiverAccountNumber : request.SenderAccountNumber;

            // CƠ CHẾ 3: OCC + Smart Retry (Exponential Backoff & Random Jitter)
            const int maxRetries = 3; // Tối đa 4 lần thử (attempt = 0..3)
            const int baseDelayMs = 15;

            for (int attempt = 0; attempt <= maxRetries; attempt++)
            {
                Account? sender = null;
                Account? receiver = null;

                await using var dbTx = await _context.Database.BeginTransactionAsync(HttpContext.RequestAborted);

                try
                {
                    // Truy vấn 2 tài khoản theo đúng thứ tự chuẩn (Canonical Order)
                    var firstAcc = await _context.Accounts
                        .FirstOrDefaultAsync(a => a.AccountNumber == firstAccountNumber, HttpContext.RequestAborted);
                    var secondAcc = await _context.Accounts
                        .FirstOrDefaultAsync(a => a.AccountNumber == secondAccountNumber, HttpContext.RequestAborted);

                    sender = senderFirst ? firstAcc : secondAcc;
                    receiver = senderFirst ? secondAcc : firstAcc;

                    if (sender == null || receiver == null)
                    {
                        await dbTx.RollbackAsync();
                        return NotFound(new { message = "Không tìm thấy tài khoản gửi hoặc nhận" });
                    }

                    if (sender.Balance < request.Amount)
                    {
                        await dbTx.RollbackAsync();
                        return BadRequest(new { message = "Số dư tài khoản gửi không đủ" });
                    }

                    // Cập nhật số dư theo thứ tự chuẩn
                    if (senderFirst)
                    {
                        firstAcc!.Balance -= request.Amount;
                        secondAcc!.Balance += request.Amount;
                    }
                    else
                    {
                        firstAcc!.Balance += request.Amount;
                        secondAcc!.Balance -= request.Amount;
                    }

                    var txRecord = new Transaction
                    {
                        SenderAccountNumber = request.SenderAccountNumber,
                        ReceiverAccountNumber = request.ReceiverAccountNumber,
                        Amount = request.Amount,
                        Status = TransactionStatus.Success,
                        IdempotencyKey = idempotencyKey,
                        Note = attempt == 0
                            ? "Giao dịch thành công (Resilient OCC + Ledger)"
                            : $"Giao dịch thành công sau {attempt} lần retry (Resilient OCC + Backoff)"
                    };

                    _context.Transactions.Add(txRecord);

                    // Ghi sổ cái bút toán kép (Double-Entry Ledger: DEBIT + CREDIT = 0)
                    _context.LedgerEntries.AddRange(
                        new LedgerEntry
                        {
                            Transaction = txRecord,
                            AccountNumber = request.SenderAccountNumber,
                            EntryType = "DEBIT",
                            Amount = -request.Amount
                        },
                        new LedgerEntry
                        {
                            Transaction = txRecord,
                            AccountNumber = request.ReceiverAccountNumber,
                            EntryType = "CREDIT",
                            Amount = request.Amount
                        }
                    );

                    await _context.SaveChangesAsync(HttpContext.RequestAborted);
                    await dbTx.CommitAsync(HttpContext.RequestAborted);

                    return Ok(new
                    {
                        message = attempt == 0
                            ? "Giao dịch thành công (Resilient Mode)"
                            : $"Giao dịch thành công sau {attempt} lần tự động retry (Resilient Mode)",
                        isDuplicate = false,
                        transactionId = txRecord.Id,
                        senderAccountNumber = request.SenderAccountNumber,
                        receiverAccountNumber = request.ReceiverAccountNumber,
                        amount = request.Amount,
                        senderBalance = sender.Balance,
                        receiverBalance = receiver.Balance,
                        retryCount = attempt,
                        idempotencyKey
                    });
                }
                catch (DbUpdateConcurrencyException)
                {
                    await dbTx.RollbackAsync();

                    // Giải phóng thực thể khỏi ChangeTracker để lần retry đọc RowVersion mới nhất từ DB
                    if (sender != null) _context.Entry(sender).State = EntityState.Detached;
                    if (receiver != null) _context.Entry(receiver).State = EntityState.Detached;
                    _context.ChangeTracker.Clear();

                    if (attempt < maxRetries)
                    {
                        int delayMs = (int)(baseDelayMs * Math.Pow(2, attempt)) + Random.Shared.Next(0, 25);
                        await Task.Delay(delayMs, HttpContext.RequestAborted);
                        continue;
                    }

                    // Hết lượt retry -> ghi log Conflict (không giữ IdempotencyKey để tránh khóa vĩnh viễn)
                    _context.Transactions.Add(new Transaction
                    {
                        SenderAccountNumber = request.SenderAccountNumber,
                        ReceiverAccountNumber = request.ReceiverAccountNumber,
                        Amount = request.Amount,
                        Status = TransactionStatus.Conflict,
                        IdempotencyKey = null,
                        Note = $"Xung đột đồng thời sau {maxRetries} lần retry (OCC Resilient) - Giao dịch bị từ chối an toàn"
                    });
                    await _context.SaveChangesAsync();

                    return StatusCode(StatusCodes.Status409Conflict, new
                    {
                        message = $"Giao dịch bị từ chối do xung đột đồng thời sau {maxRetries} lần thử lại (OCC + Backoff).",
                        status = "Conflict",
                        retryCount = maxRetries
                    });
                }
                catch (DbUpdateException ex) when (idempotencyKey != null && IsUniqueConstraintViolation(ex))
                {
                    await dbTx.RollbackAsync();
                    _context.ChangeTracker.Clear();

                    var existing = await _context.Transactions
                        .AsNoTracking()
                        .FirstOrDefaultAsync(t => t.IdempotencyKey == idempotencyKey, HttpContext.RequestAborted);

                    if (existing != null)
                    {
                        return Ok(new
                        {
                            message = "Giao dịch đã được xử lý trước đó (Idempotency Key trùng lặp)",
                            isDuplicate = true,
                            transactionId = existing.Id,
                            senderAccountNumber = existing.SenderAccountNumber,
                            receiverAccountNumber = existing.ReceiverAccountNumber,
                            amount = existing.Amount,
                            status = existing.Status.ToString(),
                            retryCount = attempt
                        });
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
                }
                catch (OperationCanceledException)
                {
                    try { await dbTx.RollbackAsync(); } catch { }
                    return StatusCode(499, new { message = "Yêu cầu đã bị hủy bởi người dùng" });
                }
                catch (Exception ex)
                {
                    await dbTx.RollbackAsync();
                    return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
                }
            }

            return StatusCode(StatusCodes.Status409Conflict, new
            {
                message = "Giao dịch bị từ chối do xung đột đồng thời.",
                status = "Conflict",
                retryCount = maxRetries
            });
        }

        private static bool IsUniqueConstraintViolation(DbUpdateException ex)
        {
            return ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627);
        }

        // =========================================================================
        // ENDPOINT 4: GET /api/Banking/status
        // Trả về danh sách tài khoản, tổng quỹ và đối soát sổ cái LedgerEntries
        // =========================================================================
        [HttpGet("status")]
        [Produces("application/json")]
        public async Task<IActionResult> GetStatus()
        {
            try
            {
                var list = await _context.Accounts
                    .AsNoTracking()
                    .OrderBy(a => a.AccountNumber)
                    .ToListAsync();

                var accounts = list.Select(a => new
                {
                    a.AccountNumber,
                    a.Balance,
                    RowVersion = a.RowVersion != null ? Convert.ToBase64String(a.RowVersion) : string.Empty
                }).ToList();

                decimal totalBalance = accounts.Sum(a => a.Balance);
                decimal ledgerBalanceSum = await _context.LedgerEntries
                    .AsNoTracking()
                    .SumAsync(l => (decimal?)l.Amount) ?? 0m;
                int ledgerCount = await _context.LedgerEntries.AsNoTracking().CountAsync();
                int transactionCount = await _context.Transactions.AsNoTracking().CountAsync();

                return Ok(new
                {
                    accounts,
                    totalBalance,
                    ledgerBalanceSum,
                    ledgerCount,
                    isLedgerBalanced = ledgerBalanceSum == 0m,
                    transactionCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Lỗi truy vấn trạng thái hệ thống: " + ex.Message
                });
            }
        }

        // =========================================================================
        // ENDPOINT 5: GET /api/Banking/accounts
        // Trả về danh sách tài khoản với số dư và RowVersion (Base64)
        // =========================================================================
        [HttpGet("accounts")]
        [Produces("application/json")]
        public async Task<IActionResult> GetAccounts()
        {
            try
            {
                var list = await _context.Accounts
                    .AsNoTracking()
                    .OrderBy(a => a.AccountNumber)
                    .ToListAsync();

                var result = list.Select(a => new
                {
                    a.AccountNumber,
                    a.Balance,
                    RowVersion = a.RowVersion != null ? Convert.ToBase64String(a.RowVersion) : string.Empty
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Lỗi truy vấn danh sách tài khoản: " + ex.Message
                });
            }
        }

        // =========================================================================
        // ENDPOINT 6: POST /api/Banking/reset
        // Reset số dư ACC001 và ACC002, xóa toàn bộ LedgerEntries và Transactions
        // =========================================================================
        [HttpPost("reset")]
        public async Task<IActionResult> Reset([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ResetRequest? req = null)
        {
            decimal bal1 = req?.Acc001Balance ?? 5000m;
            decimal bal2 = req?.Acc002Balance ?? 5000m;

            if (bal1 < 0 || bal2 < 0)
                return BadRequest(new { message = "Số dư khởi tạo không được nhỏ hơn 0" });

            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Accounts SET Balance = {bal1} WHERE AccountNumber = 'ACC001'");
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Accounts SET Balance = {bal2} WHERE AccountNumber = 'ACC002'");
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM LedgerEntries");
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM Transactions");

            return Ok(new
            {
                message = $"Đã thiết lập lại số dư: ACC001 = {bal1:N0} VND, ACC002 = {bal2:N0} VND. Đã xóa sạch LedgerEntries và Transactions.",
                acc001Balance = bal1,
                acc002Balance = bal2,
                ledgerBalanceSum = 0m,
                ledgerCount = 0
            });
        }

        // =========================================================================
        // ENDPOINT 7: GET /api/Banking/transactions
        // Truy vấn lịch sử giao dịch mới nhất từ SQL Server để đối chiếu trực tiếp
        // =========================================================================
        [HttpGet("transactions")]
        [Produces("application/json")]
        public async Task<IActionResult> GetTransactions([FromQuery] int limit = 100)
        {
            try
            {
                int take = Math.Clamp(limit, 1, 500);

                var totalCount = await _context.Transactions.AsNoTracking().CountAsync();
                var successCount = await _context.Transactions.AsNoTracking()
                    .CountAsync(t => t.Status == TransactionStatus.Success);
                var conflictCount = await _context.Transactions.AsNoTracking()
                    .CountAsync(t => t.Status == TransactionStatus.Conflict);

                var list = await _context.Transactions
                    .AsNoTracking()
                    .OrderByDescending(t => t.Id)
                    .Take(take)
                    .ToListAsync();

                var items = list.Select(t => new
                {
                    t.Id,
                    t.SenderAccountNumber,
                    t.ReceiverAccountNumber,
                    t.Amount,
                    t.Timestamp,
                    Status = t.Status.ToString(),
                    t.Note,
                    t.IdempotencyKey
                });

                return Ok(new
                {
                    totalCount,
                    successCount,
                    conflictCount,
                    items
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Lỗi truy vấn lịch sử giao dịch: " + ex.Message
                });
            }
        }
    }

    public class TransferRequest
    {
        public string SenderAccountNumber { get; set; } = string.Empty;
        public string ReceiverAccountNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? IdempotencyKey { get; set; }
    }

    public class ResetRequest
    {
        public decimal? Acc001Balance { get; set; }
        public decimal? Acc002Balance { get; set; }
    }
}
