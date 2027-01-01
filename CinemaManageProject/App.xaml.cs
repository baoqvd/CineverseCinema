using System.Windows;
using CinemaManageProject.Helpers;
using CinemaManageProject.Models;
using Microsoft.Data.Sqlite;

namespace CinemaManageProject;

/// <summary>
/// Bản đầu của dự án: chưa có màn hình, chỉ tạo cơ sở dữ liệu rồi báo số bảng và số phim đã nạp.
/// </summary>
public partial class App : Application
{
    public static User? CurrentUser { get; set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            DatabaseHelper.EnsureCreated();
            using SqliteConnection conn = DatabaseHelper.OpenConnection();
            long tables = Count(conn, "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%'");
            long movies = Count(conn, "SELECT COUNT(*) FROM Movies");
            MessageBox.Show($"Đã tạo cơ sở dữ liệu: {tables} bảng, {movies} phim.", "Cineverse");
        }
        catch (Exception ex)
        {
            LogHelper.Write(ex);
            MessageBox.Show($"Không mở được cơ sở dữ liệu.\n{ex.Message}", "Cineverse", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        Shutdown();
    }

    private static long Count(SqliteConnection conn, string sql)
    {
        using SqliteCommand command = conn.CreateCommand();
        command.CommandText = sql;
        return (long)command.ExecuteScalar()!;
    }
}
