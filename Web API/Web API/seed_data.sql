-- ============================================================
--  SCRIPT KHỞI TẠO DỮ LIỆU MẪU - BankingPentestDB
--  Đề tài: Phát hiện, khai thác và phòng chống Race Condition
--  Chạy script này trong SQL Server Management Studio (SSMS)
-- ============================================================

USE BankingPentestDB;
GO

-- ============================================================
-- 1. XÓA DỮ LIỆU CŨ (nếu có) để chạy lại từ đầu
-- ============================================================
IF OBJECT_ID('LedgerEntries', 'U') IS NOT NULL DELETE FROM LedgerEntries;
DELETE FROM Transactions;
DELETE FROM Accounts;
DELETE FROM Users;
GO

-- Reset IDENTITY
IF OBJECT_ID('LedgerEntries', 'U') IS NOT NULL DBCC CHECKIDENT ('LedgerEntries', RESEED, 0);
DBCC CHECKIDENT ('Accounts',    RESEED, 0);
DBCC CHECKIDENT ('Transactions', RESEED, 0);
DBCC CHECKIDENT ('Users',       RESEED, 0);
GO

-- ============================================================
-- 2. TẠO DỮ LIỆU NGƯỜI DÙNG (Users)
-- ============================================================
INSERT INTO Users (UserID, Username, PasswordHash, FullName)
VALUES
  (1, 'nguyenvana', 'hash_abc123', N'Nguyễn Văn A'),
  (2, 'tranthib',   'hash_def456', N'Trần Thị B'),
  (3, 'levanc',     'hash_ghi789', N'Lê Văn C'),
  (4, 'phamthid',   'hash_jkl012', N'Phạm Thị D'),
  (5, 'hoangvane',  'hash_mno345', N'Hoàng Văn E');
GO

-- ============================================================
-- 3. TẠO TÀI KHOẢN NGÂN HÀNG (Accounts)
--    RowVersion sẽ tự động được SQL Server gán giá trị
-- ============================================================
INSERT INTO Accounts (AccountNumber, Balance)
VALUES
  -- Tài khoản chính dùng để demo Race Condition
  ('ACC001', 5000.00),   -- Nguyễn Văn A  – số dư 5,000,000 VNĐ (giả định x1000)
  ('ACC002', 3000.00),   -- Trần Thị B    – số dư 3,000,000 VNĐ
  ('ACC003', 10000.00),  -- Lê Văn C      – số dư 10,000,000 VNĐ (tài khoản giàu)
  ('ACC004', 500.00),    -- Phạm Thị D    – số dư 500,000 VNĐ
  ('ACC005', 1500.00);   -- Hoàng Văn E   – số dư 1,500,000 VNĐ
GO

-- ============================================================
-- 4. TẠO LỊCH SỬ GIAO DỊCH MẪU (Transactions)
-- ============================================================
INSERT INTO Transactions (SenderAccountNumber, ReceiverAccountNumber, Amount, Timestamp, Status, Note)
VALUES
  -- Các giao dịch thành công
  ('ACC003', 'ACC001', 200.00,  DATEADD(DAY, -10, GETUTCDATE()), 'Success',  N'Chuyển tiền học phí'),
  ('ACC001', 'ACC002', 100.00,  DATEADD(DAY,  -8, GETUTCDATE()), 'Success',  N'Thanh toán tiền ăn'),
  ('ACC002', 'ACC003', 50.00,   DATEADD(DAY,  -6, GETUTCDATE()), 'Success',  N'Mua sắm online'),
  ('ACC003', 'ACC004', 500.00,  DATEADD(DAY,  -5, GETUTCDATE()), 'Success',  N'Chuyển tiền thuê nhà'),
  ('ACC001', 'ACC005', 300.00,  DATEADD(DAY,  -3, GETUTCDATE()), 'Success',  N'Thanh toán điện nước'),

  -- Các giao dịch thất bại (số dư không đủ)
  ('ACC004', 'ACC001', 1000.00, DATEADD(DAY,  -4, GETUTCDATE()), 'Failed',   N'Số dư không đủ'),
  ('ACC005', 'ACC003', 2000.00, DATEADD(DAY,  -2, GETUTCDATE()), 'Failed',   N'Số dư không đủ'),

  -- Các giao dịch bị xung đột đồng thời (Race Condition – dùng để demo báo cáo)
  ('ACC001', 'ACC002', 100.00,  DATEADD(HOUR, -5, GETUTCDATE()), 'Conflict', N'Phát hiện xung đột đồng thời (Race Condition) - giao dịch bị từ chối'),
  ('ACC001', 'ACC002', 100.00,  DATEADD(HOUR, -5, GETUTCDATE()), 'Conflict', N'Phát hiện xung đột đồng thời (Race Condition) - giao dịch bị từ chối'),
  ('ACC001', 'ACC002', 100.00,  DATEADD(HOUR, -5, GETUTCDATE()), 'Conflict', N'Phát hiện xung đột đồng thời (Race Condition) - giao dịch bị từ chối'),
  ('ACC001', 'ACC002', 100.00,  DATEADD(HOUR, -4, GETUTCDATE()), 'Success',  N'Giao dịch thành công sau khi hệ thống phòng thủ Race Condition');
GO

-- ============================================================
-- 5. KIỂM TRA DỮ LIỆU ĐÃ ĐƯỢC TẠO
-- ============================================================

-- Xem danh sách tài khoản và số dư
SELECT
  Id,
  AccountNumber,
  FORMAT(Balance, 'N2') AS Balance,
  RowVersion
FROM Accounts
ORDER BY Id;
GO

-- Xem lịch sử giao dịch
SELECT
  Id,
  SenderAccountNumber   AS [Nguồn],
  ReceiverAccountNumber AS [Đích],
  FORMAT(Amount, 'N2')  AS [Số tiền],
  FORMAT(Timestamp, 'yyyy-MM-dd HH:mm:ss') AS [Thời gian],
  Status                AS [Trạng thái],
  Note                  AS [Ghi chú]
FROM Transactions
ORDER BY Timestamp DESC;
GO

-- Thống kê giao dịch theo trạng thái
SELECT
  Status                       AS [Trạng thái],
  COUNT(*)                     AS [Số lượng],
  FORMAT(SUM(Amount), 'N2')    AS [Tổng tiền]
FROM Transactions
GROUP BY Status;
GO

PRINT N'✅ Khởi tạo dữ liệu mẫu thành công!';
PRINT N'   - 5 Người dùng';
PRINT N'   - 5 Tài khoản ngân hàng (ACC001 → ACC005)';
PRINT N'   - 11 Lịch sử giao dịch (Success / Failed / Conflict)';

