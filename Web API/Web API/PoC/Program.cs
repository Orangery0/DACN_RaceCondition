using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;

// =========================================================================
//  CÔNG CỤ KIỂM ĐỊNH BẢO MẬT TỰ ĐỘNG (PoC - RACE CONDITION EXPLOIT TOOL)
//  Đề tài: Kiểm định và chống lỗi Race Condition trong ứng dụng Ngân hàng số
// =========================================================================

const string BaseUrl = "http://localhost:5000";
const string Sender = "ACC001";
const string Receiver = "ACC002";
const decimal Amount = 1000m;      // Mỗi request chuyển 1,000 VNĐ
const int ParallelCount = 20;     // Bắn đồng thời 20 requests

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
Console.WriteLine("║     CÔNG CỤ KIỂM ĐỊNH BẢO MẬT: KHAI THÁC LỖ HỔNG RACE CONDITION   ║");
Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝");
Console.ResetColor();

Console.WriteLine($"\n[Cấu hình kiểm thử]");
Console.WriteLine($"• Server Target : {BaseUrl}");
Console.WriteLine($"• Tài khoản gửi : {Sender} (Số dư ban đầu: 5,000)");
Console.WriteLine($"• Tài khoản nhận: {Receiver}");
Console.WriteLine($"• Số tiền chuyển: {Amount:N0} VNĐ / request");
Console.WriteLine($"• Số luồng bắn  : {ParallelCount} requests đồng thời");

Console.WriteLine("\nChọn kịch bản kiểm thử:");
Console.WriteLine(" [1] KHAI THÁC LỖ HỔNG (Target: /api/Banking/transfer-vulnerable)");
Console.WriteLine(" [2] KIỂM ĐỊNH CƠ CHẾ PHÒNG THỦ KHÓA LẠC QUAN (Target: /api/Banking/transfer)");
Console.Write("Nhập lựa chọn của bạn (1 hoặc 2) [Mặc định: 2]: ");

string? choice = Console.ReadLine()?.Trim();
string endpoint = (choice == "1") ? "/api/Banking/transfer-vulnerable" : "/api/Banking/transfer";
string modeName = (choice == "1") ? "KHAI THÁC (VULNERABLE)" : "PHÒNG THỦ AN TOÀN (PROTECTED)";

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine($"\n>>> ĐANG TIẾN HÀNH BẮN {ParallelCount} REQUESTS ĐỒNG THỜI VÀO: {endpoint} <<<\n");
Console.ResetColor();

var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
};
using var client = new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) };

var payload = new
{
    SenderAccountNumber = Sender,
    ReceiverAccountNumber = Receiver,
    Amount = Amount
};

// Chuẩn bị các Task bắn đồng thời bằng Task.WhenAll
var stopwatch = Stopwatch.StartNew();

var tasks = Enumerable.Range(1, ParallelCount)
    .Select(i => SendConcurrentRequestAsync(client, endpoint, payload, i))
    .ToList();

var responses = await Task.WhenAll(tasks);
stopwatch.Stop();

// Thống kê kết quả
int okCount = responses.Count(r => r == HttpStatusCode.OK);
int conflictCount = responses.Count(r => r == HttpStatusCode.Conflict);
int badRequestCount = responses.Count(r => r == HttpStatusCode.BadRequest);
int otherCount = responses.Count(r => r != HttpStatusCode.OK && r != HttpStatusCode.Conflict && r != HttpStatusCode.BadRequest);

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n╔════════════════════════════════════════════════════════════════════╗");
Console.WriteLine($"║  KẾT QUẢ KIỂM ĐỊNH [{modeName}]");
Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝");
Console.ResetColor();

Console.WriteLine($"• Thời gian hoàn tất     : {stopwatch.ElapsedMilliseconds} ms");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"• Giao dịch thành công (200 OK)      : {okCount} / {ParallelCount}");
Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine($"• Giao dịch xung đột   (409 Conflict): {conflictCount} / {ParallelCount}");
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine($"• Giao dịch từ chối    (400 BadReq)  : {badRequestCount} / {ParallelCount}");
if (otherCount > 0)
    Console.WriteLine($"• Lỗi khác                           : {otherCount} / {ParallelCount}");
Console.ResetColor();

Console.WriteLine("\n──────────────────────────────────────────────────────────────────────");
if (choice == "1")
{
    if (okCount > 1)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  KẾT QUẢ ĐÁNH GIÁ: ĐÃ KHAI THÁC THÀNH CÔNG LỖ HỔNG RACE CONDITION!");
        Console.WriteLine($"   - Có tới {okCount} request cùng rút được tiền trong khi số dư chỉ đủ cho ít hơn!");
        Console.WriteLine("   - Lỗi Double Spending xảy ra do hệ thống không kiểm soát tương tranh.");
        Console.ResetColor();
    }
}
else
{
    if (conflictCount > 0 && okCount <= 1)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("  KẾT QUẢ ĐÁNH GIÁ: CƠ CHẾ PHÒNG THỦ KHÓA LẠC QUAN HOẠT ĐỘNG HOÀN HẢO!");
        Console.WriteLine($"   - Chỉ có đúng {okCount} giao dịch đầu tiên được chấp nhận.");
        Console.WriteLine($"   - {conflictCount} giao dịch còn lại đã bị EF Core phát hiện xung đột RowVersion");
        Console.WriteLine("     và trả về mã 409 Conflict. Số dư tài khoản được bảo toàn tuyệt đối!");
        Console.ResetColor();
    }
}
Console.WriteLine("──────────────────────────────────────────────────────────────────────\n");

Console.WriteLine("Nhấn phím bất kỳ để thoát...");
Console.ReadKey();

static async Task<HttpStatusCode> SendConcurrentRequestAsync(HttpClient client, string endpoint, object body, int index)
{
    try
    {
        var response = await client.PostAsJsonAsync(endpoint, body);
        var statusCode = response.StatusCode;
        
        string badge = statusCode switch
        {
            HttpStatusCode.OK => " [200 OK - THÀNH CÔNG]  ",
            HttpStatusCode.Conflict => " [409 CONFLICT - BỊ CHẶN]",
            HttpStatusCode.BadRequest => " [400 BAD REQUEST]      ",
            _ => $" [{(int)statusCode} {statusCode}]"
        };

        ConsoleColor color = statusCode switch
        {
            HttpStatusCode.OK => ConsoleColor.Green,
            HttpStatusCode.Conflict => ConsoleColor.Yellow,
            _ => ConsoleColor.Red
        };

        Console.ForegroundColor = color;
        Console.WriteLine($"  -> Request #{index:D2} | Trạng thái:{badge}");
        Console.ResetColor();

        return statusCode;
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  -> Request #{index:D2} | LỖI: {ex.Message}");
        Console.ResetColor();
        return HttpStatusCode.InternalServerError;
    }
}
