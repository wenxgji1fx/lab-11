using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using lab_11.Services;
using lab_11.ViewModels;

namespace lab_11
{
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // Singleton lifetime: one repository instance is used for the whole app.
            // This keeps contacts in memory while the user navigates between screens.
            services.AddSingleton<IContactRepository, ContactRepository>();

            // Singleton lifetime: one navigation service instance is shared by Shell and ViewModels.
            // It stores CurrentViewModel, so all parts of the app must use the same instance.
            services.AddSingleton<INavigationService, NavigationService>();

            // Transient lifetime: screen ViewModels are created again on every navigation.
            // The data is not lost because contacts are stored in the singleton repository.
            services.AddTransient<ContactsListViewModel>();

            // Transient lifetime: the edit screen is created for each edit operation.
            services.AddTransient<ContactEditViewModel>();

            // Transient lifetime: the about screen has no mutable state.
            services.AddTransient<AboutViewModel>();

            // Singleton lifetime: Shell ViewModel controls the main menu and app navigation.
            services.AddSingleton<MainWindowViewModel>();

            // Singleton lifetime: the main Shell window is created once at application startup.
            services.AddSingleton<MainWindow>(serviceProvider =>
            {
                var window = new MainWindow
                {
                    DataContext = serviceProvider.GetRequiredService<MainWindowViewModel>()
                };

                return window;
            });

            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
