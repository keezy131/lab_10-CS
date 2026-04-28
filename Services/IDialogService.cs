// Services/IDialogService.cs
namespace PhoneBookWpf.Services
{
    /// <summary>
    /// Сервис для отображения диалоговых окон.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Показать информационное сообщение.
        /// </summary>
        void ShowInfo(string message, string title = "Информация");

        /// <summary>
        /// Показать предупреждение.
        /// </summary>
        void ShowWarning(string message, string title = "Предупреждение");

        /// <summary>
        /// Показать сообщение об ошибке.
        /// </summary>
        void ShowError(string message, string title = "Ошибка");

        /// <summary>
        /// Показать диалог подтверждения (Да/Нет).
        /// </summary>
        /// <returns>true, если пользователь нажал Да, иначе false.</returns>
        bool ShowConfirmation(string message, string title = "Подтверждение");
    }
}