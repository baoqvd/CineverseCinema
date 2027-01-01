using System.Windows;
using System.Windows.Controls;

namespace CinemaManageProject.Helpers;

/// <summary>
/// Cho phép binding hai chiều với PasswordBox, vì WPF không hỗ trợ sẵn.
/// </summary>
public static class PasswordBoxHelper
{
    // Mặc định null để lần gán "" đầu tiên từ ViewModel vẫn kích hoạt callback và gắn sự kiện.
    public static readonly DependencyProperty BoundPasswordProperty = DependencyProperty.RegisterAttached(
        "BoundPassword",
        typeof(string),
        typeof(PasswordBoxHelper),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnBoundPasswordChanged));

    public static string? GetBoundPassword(DependencyObject d) => (string?)d.GetValue(BoundPasswordProperty);

    public static void SetBoundPassword(DependencyObject d, string? value) => d.SetValue(BoundPasswordProperty, value);

    private static void OnBoundPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox box)
        {
            return;
        }

        box.PasswordChanged -= OnPasswordChanged;
        string next = (string?)e.NewValue ?? string.Empty;
        if (box.Password != next)
        {
            box.Password = next;
        }

        box.PasswordChanged += OnPasswordChanged;
    }

    private static void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        var box = (PasswordBox)sender;
        SetBoundPassword(box, box.Password);
    }
}
