// App.xaml.cs
using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PhoneBookWpf.Services;
using PhoneBookWpf.ViewModels;
using PhoneBookWpf.Views;

namespace PhoneBookWpf
{
    public partial class App : Application
    {
        /// <summary>
        /// Контейнер сервисов (IoC).
        /// </summary>
        public IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Настройка DI контейнера
            var services = new ServiceCollection();

            // Регистрация сервисов
            // IDialogService – синглтон (один экземпляр на всё приложение, так как сервис не хранит состояние)
            services.AddSingleton<IDialogService, DialogService>();

            // Регистрация ViewModel (каждый раз новый экземпляр, т.к. может потребоваться сброс состояния)
            services.AddTransient<MainViewModel>();

            // Регистрация главного окна (один экземпляр)
            services.AddSingleton<MainWindow>();

            ServiceProvider = services.BuildServiceProvider();

            // Ручное создание и отображение главного окна
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            // Установка DataContext из контейнера
            mainWindow.DataContext = ServiceProvider.GetRequiredService<MainViewModel>();
            mainWindow.Show();
        }
    }
}