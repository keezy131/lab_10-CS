// ViewModels/MainViewModel.cs
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Input;
using PhoneBookWpf.Models;
using PhoneBookWpf.Services;

namespace PhoneBookWpf.ViewModels
{
    /// <summary>
    /// ViewModel главного окна. Использует IDialogService для взаимодействия с пользователем.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogService;

        public ObservableCollection<Contact> Contacts { get; set; }

        private string _newName;
        public string NewName
        {
            get => _newName;
            set { _newName = value; OnPropertyChanged(); }
        }

        private string _newPhone;
        public string NewPhone
        {
            get => _newPhone;
            set { _newPhone = value; OnPropertyChanged(); }
        }

        private Contact _selectedContact;
        public Contact SelectedContact
        {
            get => _selectedContact;
            set { _selectedContact = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        /// <summary>
        /// Конструктор с внедрением зависимости IDialogService.
        /// </summary>
        public MainViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            Contacts = new ObservableCollection<Contact>();
            // Демо-данные
            Contacts.Add(new Contact("Иван Петров", "+79001234567"));
            Contacts.Add(new Contact("Мария Сидорова", "84951234567"));

            AddCommand = new RelayCommand(_ => AddContact(), _ => CanAddContact());
            DeleteCommand = new RelayCommand(parameter => DeleteContact(parameter), parameter => CanDeleteContact(parameter));
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(NewName) && IsPhoneValid(NewPhone);
        }

        private void AddContact()
        {
            if (!CanAddContact())
            {
                _dialogService.ShowWarning("Имя не может быть пустым, а номер телефона должен соответствовать формату (+7XXXXXXXXXX или XXXXXXXXXX).");
                return;
            }

            string phone = NewPhone.Trim();

            // Проверка на дубликат по номеру телефона
            if (Contacts.Any(c => c.Phone == phone))
            {
                _dialogService.ShowWarning("Контакт с таким номером телефона уже существует. Добавление отменено.");
                return;
            }

            var newContact = new Contact(NewName.Trim(), phone);
            Contacts.Add(newContact);

            _dialogService.ShowInfo("Контакт успешно добавлен.");

            NewName = string.Empty;
            NewPhone = string.Empty;
        }

        private bool CanDeleteContact(object parameter)
        {
            return parameter is Contact contact && Contacts.Contains(contact);
        }

        private void DeleteContact(object parameter)
        {
            if (!(parameter is Contact contact)) return;

            // Запрос подтверждения
            bool confirmed = _dialogService.ShowConfirmation($"Вы действительно хотите удалить контакт \"{contact.Name}\"?");
            if (!confirmed) return;

            Contacts.Remove(contact);
            if (SelectedContact == contact)
                SelectedContact = null;
        }

        private bool IsPhoneValid(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            phone = phone.Trim();
            return Regex.IsMatch(phone, @"^\+7\d{10}$") || Regex.IsMatch(phone, @"^\d{10}$");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}