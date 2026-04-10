using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using studing.Services;

namespace studing.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly LocalDbService _dbService;

    // Свойства для привязки к Entry
    [ObservableProperty] string username;
    [ObservableProperty] string password;

    // Тексты для интерфейса
    public string MessageOne => "Введите логин:";
    public string MessageTwo => "Логин...";
    public string Message3 => "Введите пароль:";
    public string Message4 => "Пароль...";
    public string TextButton => "Войти";

    public MainViewModel(LocalDbService dbService)
    {
        _dbService = dbService;
    }

    [RelayCommand]
    async Task Click()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Заполните все поля", "OK");
            return;
        }

        // Проверка в базе
        var user = await _dbService.LoginAsync(Username, Password);

        if (user != null)
        {
            // Логика перехода в зависимости от роли
            if (user.Role == "Admin")
            {
                 string action = await Shell.Current.DisplayActionSheet("Выберите действие", "Отмена", null, "К списку лабораторных работ", "Admin panel");
                if (action == "Admin panel")
                {
                    await Shell.Current.GoToAsync("///AdminPage");
                }
                else if (action == "К списку лабораторных работ")
                {
                    await Shell.Current.GoToAsync($"///MenuPage?UserId={user.Id}");
                }
            }
            else
            {
                // Передаем ID пользователя на страницу студента
                await Shell.Current.GoToAsync($"///MenuPage?UserId={user.Id}"); 
            }
        }
        else
        {
            await Shell.Current.DisplayAlert("Упс!", "Неверный логин или пароль", "OK");
        }
    }
}