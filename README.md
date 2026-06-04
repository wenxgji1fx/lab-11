# lab 11 - Phone Book Shell MVVM

This is a complete WPF MVVM sample project for lab 11.

## Requirements

- Visual Studio 2022
- .NET 8 SDK
- NuGet package: Microsoft.Extensions.DependencyInjection

## Architecture

- Shell window: MainWindow
- Navigation area: ContentControl
- Navigation method: ViewModel-First
- View selection: App.xaml DataTemplate
- DI container: Microsoft.Extensions.DependencyInjection
- Navigation service: INavigationService
- Extra screen: AboutView / AboutViewModel
