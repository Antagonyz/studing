using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using studing.Model;
using studing.Services;

namespace studing.ViewModels;

public partial class AdminViewModel : ObservableObject
{
    private readonly LocalDbService _dbService;

    // Список пользователей, который "видит" интерфейс
    public ObservableCollection<User> Users { get; } = new();

    public AdminViewModel(LocalDbService dbService)
    {
        _dbService = dbService;
        // Загружаем данные при создании
        _ = LoadUsers();
    }

    [RelayCommand]
    public async Task LoadUsers()
    {
        var allUsers = await _dbService.GetUsersAsync();
        Users.Clear();
        foreach (var user in allUsers)
        {
            Users.Add(user);
        }
    }
    [RelayCommand]
    async Task AddUser()
    {
        // 1. Запрашиваем логин
        string login = await Shell.Current.DisplayPromptAsync("Новый студент", "Введите логин:");
        if (string.IsNullOrWhiteSpace(login)) return; // Если нажали отмену или ничего не ввели

        // 2. Запрашиваем пароль
        string password = await Shell.Current.DisplayPromptAsync("Новый студент", "Введите пароль:");
        if (string.IsNullOrWhiteSpace(password)) return;

        // 3. Запрашиваем вариант
        string variantStr = await Shell.Current.DisplayPromptAsync("Новый студент", "Номер варианта:", initialValue: "1", keyboard: Keyboard.Numeric);
        int.TryParse(variantStr, out int variant);

        // 4. Запрашиваем доступные задания
        string tasks = await Shell.Current.DisplayPromptAsync("Новый студент", "Доступные задания (от 1 до 7, через запятую):", initialValue: "1,2,3");

        // Создаем пользователя
        var newUser = new User
        {
            Username = login,
            Password = password,
            Role = "Student", // По умолчанию создаем студента
            Variant = variant,
            AvailableTasks = tasks ?? ""
        };

        // Сохраняем в БД 
        await _dbService.AddUserAsync(newUser);

        // Перерисовываем таблицу, чтобы увидеть новичка
        await LoadUsers();
    }

    [RelayCommand]
    async Task EditUser(User user)
    {
        if (user == null) return;

        // Предлагаем админу выбор, что именно он хочет изменить
        string action = await Shell.Current.DisplayActionSheet($"Редактировать {user.Username}", "Отмена", null, "Изменить вариант", "Изменить задания", "Удалить пользователя");

        if (action == "Изменить вариант")
        {
            string result = await Shell.Current.DisplayPromptAsync("Вариант", "Введите новый вариант:", initialValue: user.Variant.ToString(), keyboard: Keyboard.Numeric);
            if (int.TryParse(result, out int newVariant))
            {
                user.Variant = newVariant;
                await _dbService.UpdateUserAsync(user);
                await LoadUsers();
            }
        }
        else if (action == "Изменить задания")
        {
            string result = await Shell.Current.DisplayPromptAsync("Задания", "Номера заданий через запятую (например: 1,4,7):", initialValue: user.AvailableTasks);
            if (result != null) // Если не нажали Отмену
            {
                user.AvailableTasks = result;
                await _dbService.UpdateUserAsync(user);
                await LoadUsers();
            }
        }
        else if (action == "Удалить пользователя")
        {
            bool confirm = await Shell.Current.DisplayAlert("Удаление", $"Точно удалить {user.Username}?", "Да", "Нет");
            if (confirm)
            {
                await _dbService.DeleteUserAsync(user);
                await LoadUsers();
            }
        }
    }
}