using Microsoft.EntityFrameworkCore;
using Web_API;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<BankingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// =========================================================================
// TỰ ĐỘNG TẠO/CẬP NHẬT BẢNG SQL SERVER VÀ DỮ LIỆU MẪU KHI CHẠY (F5)
// =========================================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<BankingContext>();
        
        // Đảm bảo database đã tồn tại
        db.Database.EnsureCreated();

        // Kiểm tra và cập nhật cấu trúc bảng Accounts nếu là bảng cũ (thiếu Id hoặc RowVersion)
        string initSql = @"
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Accounts')
   AND NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Accounts') AND name = 'Id')
BEGIN
    IF OBJECT_ID('Transactions', 'U') IS NOT NULL DROP TABLE Transactions;
    DROP TABLE Accounts;
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Accounts')
BEGIN
    CREATE TABLE Accounts (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        AccountNumber NVARCHAR(20) NOT NULL UNIQUE,
        Balance DECIMAL(18,2) NOT NULL,
        RowVersion ROWVERSION NOT NULL
    );
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Transactions')
BEGIN
    CREATE TABLE Transactions (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        SenderAccountNumber NVARCHAR(20) NOT NULL,
        ReceiverAccountNumber NVARCHAR(20) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Timestamp DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        Status NVARCHAR(20) NOT NULL,
        Note NVARCHAR(255) NULL,
        IdempotencyKey NVARCHAR(100) NULL
    );
END

IF COL_LENGTH('Transactions', 'IdempotencyKey') IS NULL
BEGIN
    ALTER TABLE Transactions ADD IdempotencyKey NVARCHAR(100) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LedgerEntries')
BEGIN
    CREATE TABLE LedgerEntries (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TransactionId INT NOT NULL,
        AccountNumber NVARCHAR(20) NOT NULL,
        EntryType NVARCHAR(10) NOT NULL CHECK (EntryType IN ('DEBIT', 'CREDIT')),
        Amount DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_LedgerEntries_Transactions FOREIGN KEY (TransactionId) REFERENCES Transactions(Id) ON DELETE CASCADE
    );
    CREATE INDEX IX_LedgerEntries_TransactionId ON LedgerEntries(TransactionId);
    CREATE INDEX IX_LedgerEntries_AccountNumber ON LedgerEntries(AccountNumber);
END

-- Nap du lieu mau chua co
IF NOT EXISTS (SELECT 1 FROM Accounts WHERE AccountNumber = 'ACC001')
BEGIN
    INSERT INTO Accounts (AccountNumber, Balance) VALUES ('ACC001', 5000.00);
END

IF NOT EXISTS (SELECT 1 FROM Accounts WHERE AccountNumber = 'ACC002')
BEGIN
    INSERT INTO Accounts (AccountNumber, Balance) VALUES ('ACC002', 5000.00);
END
";
        db.Database.ExecuteSqlRaw(initSql);

        // Tạo Unique Filtered Index cho IdempotencyKey ở batch riêng (sau khi đảm bảo cột đã tồn tại)
        string indexSql = @"
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Transactions_IdempotencyKey'
      AND object_id = OBJECT_ID('Transactions')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_Transactions_IdempotencyKey
    ON Transactions(IdempotencyKey)
    WHERE IdempotencyKey IS NOT NULL;
END
";
        db.Database.ExecuteSqlRaw(indexSql);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[DB AutoInit] Thông báo/Cảnh báo: {ex.Message}");
    }
}

// Luôn bật Swagger (kể cả Production) để demo đồ án
app.UseDefaultFiles();   // phục vụ index.html mặc định từ wwwroot
app.UseStaticFiles();    // phục vụ toàn bộ wwwroot
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Banking API v1");
    c.RoutePrefix = "swagger"; // Truy cập tại /swagger
});

app.MapOpenApi();

// ── Serve Dashboard trực tiếp (không phụ thuộc UseStaticFiles) ──
async Task ServeDashboard(HttpContext context)
{
    var filePath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "index.html");
    if (System.IO.File.Exists(filePath))
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.SendFileAsync(filePath);
    }
    else
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync($"index.html not found at: {filePath}");
    }
}

app.MapGet("/", ServeDashboard).ExcludeFromDescription();
app.MapGet("/index.html", ServeDashboard).ExcludeFromDescription();

app.UseAuthorization();
app.MapControllers();

app.Run();
