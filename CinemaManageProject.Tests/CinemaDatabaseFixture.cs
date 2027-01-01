using System.IO;
using CinemaManageProject.Helpers;
using Microsoft.Data.Sqlite;
using Xunit;

namespace CinemaManageProject.Tests;

/// <summary>
/// Fixture cô lập dữ liệu SQLite cho toàn bộ bộ test: khôi phục sạch cinema.db từ bản gốc bất biến cinema.seed.db
/// trước mỗi test để không làm thay đổi dữ liệu nguồn của dự án và đảm bảo mọi lần chạy lặp lại đều ổn định.
/// </summary>
public sealed class CinemaDatabaseFixture : IDisposable
{
    private readonly string _runtimeDbPath;
    private readonly string _seedDbPath;

    public CinemaDatabaseFixture()
    {
        var dbDirectory = Path.Combine(AppContext.BaseDirectory, "Database");
        Directory.CreateDirectory(dbDirectory);

        _runtimeDbPath = Path.Combine(dbDirectory, "cinema.db");
        _seedDbPath = Path.Combine(dbDirectory, "cinema.seed.db");

        // Dữ liệu mẫu tính ngày theo hôm nay nên mỗi lần chạy test phải tạo lại bản gốc.
        SqliteConnection.ClearAllPools();
        File.Delete(_runtimeDbPath);
        DatabaseHelper.EnsureCreated();
        SqliteConnection.ClearAllPools();
        File.Copy(_runtimeDbPath, _seedDbPath, overwrite: true);

        ResetDatabase();
    }

    public void ResetDatabase()
    {
        // 8 giờ sáng: mọi suất chiếu mẫu của hôm nay đều chưa bắt đầu, dù test chạy lúc nào trong ngày.
        AppClock.Now = () => DateTime.Today.AddHours(8);

        SqliteConnection.ClearAllPools();

        foreach (var suffix in new[] { "-wal", "-shm", "-journal" })
        {
            var sidecarPath = _runtimeDbPath + suffix;
            if (File.Exists(sidecarPath))
            {
                File.Delete(sidecarPath);
            }
        }

        File.Copy(_seedDbPath, _runtimeDbPath, overwrite: true);
    }

    public void Dispose()
    {
        ResetDatabase();
    }
}

[CollectionDefinition("CinemaDatabase")]
public sealed class CinemaDatabaseCollection : ICollectionFixture<CinemaDatabaseFixture>;
