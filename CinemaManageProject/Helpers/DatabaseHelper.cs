using System.Data;
using System.Globalization;
using System.IO;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CinemaManageProject.Helpers;

/// <summary>
/// Quản lý chuỗi kết nối và mở kết nối SQLite tới cinema.db.
/// </summary>
public static class DatabaseHelper
{
    static DatabaseHelper()
    {
        // SQLite trả về Int64 cho số tròn (1.0 -> 1) và Double cho số lẻ (1.25) trên cùng một cột NUMERIC;
        // TypeHandler giúp Dapper luôn chuyển đổi an toàn sang decimal và DateOnly bất kể kiểu động từng dòng.
        SqlMapper.AddTypeHandler(new SqliteDecimalHandler());
        SqlMapper.AddTypeHandler(new SqliteDateOnlyHandler());
    }

    /// <summary>
    /// Phiên bản cấu trúc bảng. Tăng số này mỗi khi sửa CinemaManageDB.sql.
    /// </summary>
    public const int SchemaVersion = 6;

    private static readonly string DatabaseDirectory = Path.Combine(AppContext.BaseDirectory, "Database");
    private static readonly string DatabasePath = Path.Combine(DatabaseDirectory, "cinema.db");

    public static string ConnectionString { get; } = $"Data Source={DatabasePath}";

    /// <summary>
    /// Tạo cơ sở dữ liệu từ hai tệp .sql nếu chưa có. Tệp cinema.db của phiên bản cũ được đổi tên để giữ lại, rồi tạo tệp mới.
    /// </summary>
    public static void EnsureCreated()
    {
        Directory.CreateDirectory(DatabaseDirectory);
        if (File.Exists(DatabasePath) && ReadSchemaVersion() != SchemaVersion)
        {
            SqliteConnection.ClearAllPools();
            File.Move(DatabasePath, Path.Combine(DatabaseDirectory, $"cinema_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db"));
        }

        if (File.Exists(DatabasePath))
        {
            return;
        }

        using SqliteConnection conn = OpenConnection();
        conn.Execute(File.ReadAllText(Path.Combine(DatabaseDirectory, "CinemaManageDB.sql")));
        conn.Execute(File.ReadAllText(Path.Combine(DatabaseDirectory, "SeedData.sql")));

        // Ghi phiên bản sau cùng: nếu bước nạp dữ liệu lỗi giữa chừng, lần mở app sau sẽ tạo lại từ đầu.
        conn.Execute($"PRAGMA user_version = {SchemaVersion};");
    }

    private static int ReadSchemaVersion()
    {
        using SqliteConnection conn = OpenConnection();
        return conn.ExecuteScalar<int>("PRAGMA user_version;");
    }

    /// <summary>
    /// Mở kết nối SQLite và bật kiểm tra khóa ngoại cho phiên làm việc.
    /// </summary>
    public static SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();

        using SqliteCommand pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON; PRAGMA busy_timeout = 5000;";
        pragma.ExecuteNonQuery();

        return conn;
    }

    private sealed class SqliteDecimalHandler : SqlMapper.TypeHandler<decimal>
    {
        public override decimal Parse(object value)
            => Convert.ToDecimal(value, CultureInfo.InvariantCulture);

        public override void SetValue(IDbDataParameter parameter, decimal value)
            => parameter.Value = value;
    }

    /// <summary>
    /// SQLite lưu ngày dưới dạng chữ yyyy-MM-dd, handler này đổi qua lại với DateOnly của C#.
    /// </summary>
    private sealed class SqliteDateOnlyHandler : SqlMapper.TypeHandler<DateOnly>
    {
        public override DateOnly Parse(object value)
            => DateOnly.Parse(Convert.ToString(value, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture);

        public override void SetValue(IDbDataParameter parameter, DateOnly value)
            => parameter.Value = value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
