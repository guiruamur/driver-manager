namespace DriverManager.App.Services;

public interface IDialogService
{
    string? PickInfFile();
    string? PickZipFile();
    string? PickFolder();
    bool Confirm(string title, string message);
    void ShowInfo(string title, string message);
    void ShowError(string title, string message);
}
