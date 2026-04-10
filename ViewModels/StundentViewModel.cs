using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using studing.Model;
using studing.Services;

namespace studing.ViewModels;

[QueryProperty(nameof(UserId), "UserId")]
public partial class StudentViewModel : ObservableObject
{
    private readonly LocalDbService _dbService;

    [ObservableProperty]
    int userId;


    [ObservableProperty]
    User currentUser;

    public ObservableCollection<string> AvailableLabs { get; } = new();

    [ObservableProperty]
    string selectedLab;

    public StudentViewModel(LocalDbService dbService)
    {
        _dbService = dbService;
        //AvailableLabs.Add("Тестовая лаба №1");
    }


    partial void OnUserIdChanged(int value)
    {
        _ = LoadStudentData();
    }

    private async Task LoadStudentData()
    {
        // 1. Получаем пользователя из базы
        var user = await _dbService.GetUserByIdAsync(UserId);

        if (user != null)
        {
            CurrentUser = user;

            // 2. Выполняем обновление списка в основном потоке (UI-потоке)
            MainThread.BeginInvokeOnMainThread(() =>
            {
                AvailableLabs.Clear();

                if (!string.IsNullOrWhiteSpace(user.AvailableTasks))
                {
                    // Убираем лишние пробелы и делим строку
                    var labs = user.AvailableTasks.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var lab in labs)
                    {
                        AvailableLabs.Add($"Лабораторная работа №{lab.Trim()}");
                    }
                }
            });
        }
    }

    [RelayCommand]
    async Task StartLab()
    {
        if (string.IsNullOrEmpty(SelectedLab))
        {
            await Shell.Current.DisplayAlert("Внимание", "Сначала выберите работу из списка", "OK");
            return;
        }
        //await Shell.Current.DisplayAlert("Запуск", $"Вы выбрали: {SelectedLab}", "OK");
        switch (SelectedLab)
        {
            case "Лабораторная работа №1":
                await Shell.Current.GoToAsync($"///Lab1Page?UserId={UserId}");
                break;
            case "Лабораторная работа №2":
                await Shell.Current.GoToAsync($"///Lab2Page?UserId={UserId}");
                break;
            case "Лабораторная работа №3":
                await Shell.Current.GoToAsync($"///Lab3Page?UserId={UserId}");
                break;
            case "Лабораторная работа №4":
                await Shell.Current.GoToAsync($"///Lab4Page?UserId={UserId}");
                break;
            default:
                await Shell.Current.DisplayAlert("Ошибка", "Выбранная лабораторная работа не распознана", "OK");
                break;
        }
    }

}