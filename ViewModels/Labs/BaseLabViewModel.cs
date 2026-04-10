using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using studing.Model;
using studing.Model.Labs;
using studing.Services;

namespace studing.ViewModels.Labs
{
    public abstract partial class BaseLabViewModel<TSourceData> : ObservableObject
    {
        protected readonly LocalDbService DbService;
        protected readonly ILabSessionService SessionService;

        protected abstract int LabNumber { get; }

        [ObservableProperty]
        private int userId;

        [ObservableProperty]
        private int variant;

        [ObservableProperty]
        private int currentStepIndex;

        [ObservableProperty]
        private string pageTitle = "";

        [ObservableProperty]
        private string stepTitle = "";

        [ObservableProperty]
        private string statusText = "";

        [ObservableProperty]
        private bool canGoNext;

        [ObservableProperty]
        private bool canGoBack;

        [ObservableProperty]
        private bool canFinish;

        protected BaseLabViewModel(LocalDbService dbService, ILabSessionService sessionService)
        {
            DbService = dbService;
            SessionService = sessionService;
        }

        partial void OnUserIdChanged(int value)
        {
            _ = InitializeAsync();
        }

        protected async Task InitializeAsync()
        {
            var user = await DbService.GetUserByIdAsync(UserId);
            if (user == null)
            {
                StatusText = "Пользователь не найден";
                return;
            }

            Variant = user.Variant;

            var session = SessionService.Get<TSourceData>(UserId, LabNumber);
            if (session == null)
            {
                session = CreateSession(UserId, Variant);
                SessionService.Save(session);
            }

            await LoadStepAsync();
        }

        protected abstract LabSession<TSourceData> CreateSession(int userId, int variant);
        protected abstract Task LoadStepAsync();

        [RelayCommand]
        protected async Task NextStep()
        {
            var session = SessionService.Get<TSourceData>(UserId, LabNumber);
            if (session == null) return;

            if (CurrentStepIndex < session.Steps.Count - 1)
            {
                CurrentStepIndex++;
                await LoadStepAsync();
            }
        }

        [RelayCommand]
        protected async Task PreviousStep()
        {
            if (CurrentStepIndex > 0)
            {
                CurrentStepIndex--;
                await LoadStepAsync();
            }
        }

        [RelayCommand]
        protected virtual async Task FinishLab()
        {
            var session = SessionService.Get<TSourceData>(UserId, LabNumber);
            if (session == null) return;

            session.IsCompleted = true;
            SessionService.Save(session);

            await Shell.Current.DisplayAlert("Завершено", "Лабораторная работа завершена", "OK");
        }

        protected void UpdateNavigationState(int stepsCount)
        {
            CanGoBack = CurrentStepIndex > 0;
            CanGoNext = CurrentStepIndex < stepsCount - 1;
            CanFinish = CurrentStepIndex == stepsCount - 1;
        }
    }
}