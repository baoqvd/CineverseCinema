using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CinemaManageProject.ViewModels;

/// <summary>
/// Mục chọn giá trị/nhãn dùng chung cho các ComboBox lọc và form trong ViewModel.
/// </summary>
public sealed record SelectOption<T>(T Value, string Label)
{
    public override string ToString() => Label;
}

/// <summary>
/// Lớp nền MVVM kế thừa ObservableObject của CommunityToolkit.Mvvm, giữ trạng thái thông báo và cổng LoadData dùng chung.
/// </summary>
public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSuccess))]
    private string? _successMessage;

    /// <summary>Poster làm nền mờ cho cả cửa sổ khi màn hình này đang mở.</summary>
    [ObservableProperty]
    private ImageSource? _backdrop;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool HasSuccess => !string.IsNullOrWhiteSpace(SuccessMessage);

    /// <summary>Nút đóng trên khung thông báo cũng gọi hàm này.</summary>
    [RelayCommand]
    protected void ClearMessages()
    {
        ErrorMessage = null;
        SuccessMessage = null;
    }

    public virtual void LoadData() { }

    /// <summary>
    /// Câu hỏi trước khi rời màn hình lúc đang làm dở. Null là rời được ngay.
    /// </summary>
    public virtual string? LeaveQuestion => null;

    /// <summary>
    /// Gọi khi người dùng bấm lại đúng mục menu đang mở. Màn hình có nhiều bước thì quay về bước đầu.
    /// </summary>
    public virtual void OnMenuReopened() => LoadData();

    /// <summary>
    /// Gọi khi người dùng rời màn hình, để dừng đồng hồ hoặc nhả tài nguyên đang giữ.
    /// </summary>
    public virtual void OnLeaving() { }
}
