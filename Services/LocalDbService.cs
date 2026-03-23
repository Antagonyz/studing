using SQLite;
using studing.Model;

namespace studing.Services
{
    public class LocalDbService
    {
        private SQLiteAsyncConnection _db;

        // Инициализация и шифрование
        private async Task InitAsync()
        {
            if (_db is not null) return;

            var encryptionKey = "MySuperSecretKey_123!";
            var options = new SQLiteConnectionString(DbConstants.DatabasePath, true, key: encryptionKey);
            _db = new SQLiteAsyncConnection(options);

            await _db.CreateTableAsync<User>();
            await _db.CreateTableAsync<TaskData>();

            // ПРОВЕРКА: Если в базе 0 пользователей, создаем первого админа
            var count = await _db.Table<User>().CountAsync();
            if (count == 0)
            {
                var admin = new User
                {
                    Username = "admin",
                    Password = "123",
                    Role = "Admin",
                    Variant = 0,
                    AvailableTasks = "1,2,3,4,5,6,7"
                };
                await _db.InsertAsync(admin);

                await _db.InsertAsync(new TaskData
                {
                    VariantNumber = 1,
                    TaskNumber = 1,
                    InputParameters = "R=10; U=220"
                });
            }
        }

        // ==========================================
        // РАБОТА С ПОЛЬЗОВАТЕЛЯМИ (Users)
        // ==========================================

        // Регистрация нового студента/преподавателя
        public async Task<bool> RegisterUserAsync(User newUser)
        {
            await InitAsync();
            try
            {
                await _db.InsertAsync(newUser);
                return true;
            }
            catch (SQLiteException)
            {
                return false;
            }
        }

        // Авторизация (возвращает юзера, если логин/пароль верны)
        public async Task<User> LoginAsync(string username, string password)
        {
            await InitAsync();
            return await _db.Table<User>()
                            .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

        }
        // Получить всех пользователей для админки
        public async Task<List<User>> GetUsersAsync()
        {
            await InitAsync();
            return await _db.Table<User>().ToListAsync();
        }

        // Обновить данные пользователя (например, сменили вариант)
        public async Task UpdateUserAsync(User user)
        {
            await InitAsync();
            await _db.UpdateAsync(user);
        }

        // Удалить пользователя
        public async Task DeleteUserAsync(User user)
        {
            await InitAsync();
            await _db.DeleteAsync(user);
        }

        // ==========================================
        // РАБОТА С ЗАДАНИЯМИ (TaskData)
        // ==========================================

        // Добавить входные данные для конкретного задания
        public async Task AddTaskDataAsync(TaskData data)
        {
            await InitAsync();
            await _db.InsertAsync(data);
        }

        // Получить все данные заданий для конкретного варианта
        public async Task<List<TaskData>> GetTasksForVariantAsync(int variantNumber)
        {
            await InitAsync();
            // Ищем в БД все строки, где номер варианта совпадает с запрошенным
            return await _db.Table<TaskData>()
                            .Where(t => t.VariantNumber == variantNumber)
                            .ToListAsync();
        }

        // Получить данные конкретного задания  для конкретного варианта
        public async Task<TaskData> GetSpecificTaskAsync(int variantNumber, int taskNumber)
        {
            await InitAsync();
            return await _db.Table<TaskData>()
                            .FirstOrDefaultAsync(t => t.VariantNumber == variantNumber && t.TaskNumber == taskNumber);
        }
        public async Task AddUserAsync(User user)
        {
            await InitAsync();
            await _db.InsertAsync(user);
        }
        public async Task<User> GetUserByIdAsync(int id)
        {
            await InitAsync();
            return await _db.Table<User>().Where(u => u.Id == id).FirstOrDefaultAsync();
        }
    }
}