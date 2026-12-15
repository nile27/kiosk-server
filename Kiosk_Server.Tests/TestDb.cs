using Kiosk_Server.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Kiosk_Server.Tests;

// 테스트용 SQLite 메모리 DB (테스트마다 새로)
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;

    // 연결 열기 + 테이블 생성
    public TestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var db = CreateContext();
        db.Database.EnsureCreated();
    }

    // 같은 DB를 보는 새 DbContext
    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        return new AppDbContext(options);
    }

    // 연결 닫기 (DB 삭제)
    public void Dispose()
    {
        _connection.Dispose();
    }
}
