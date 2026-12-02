using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ViewModels
{
    public class TasksViewModel : BaseViewModel
    {
        private readonly List<TaskItemViewModel> _activeTasks = new List<TaskItemViewModel>();
        private int _nextTaskId;
        private int _completedTasksCount;

        public ObservableCollection<TaskItemViewModel> Tasks { get; } =
            new ObservableCollection<TaskItemViewModel>();

        public int CompletedTasksCount
        {
            get => _completedTasksCount;
            private set
            {
                if (_completedTasksCount != value)
                {
                    _completedTasksCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand StartTaskCommand { get; }
        public ICommand ClearAllCommand { get; }
        public ICommand CancelAllCommand { get; }

        public TasksViewModel()
        {
            Title = "ניהול משימות אסינכרוניות";
            StartTaskCommand = new Command(async () => await StartNewTaskAsync());
            ClearAllCommand = new Command(async () => await ClearAllAsync());
            CancelAllCommand = new Command(CancelAll);
        }

        private async Task StartNewTaskAsync()
        {
            int activeTasksCount = _activeTasks.Count;

            if (activeTasksCount >= 4)
            {
                await ShowAlertAsync(
                    "מגבלת משימות",
                    "לא ניתן להפעיל יותר מ-4 משימות במקביל.",
                    "אישור");
                return;
            }

            _nextTaskId++;
            TaskItemViewModel newTask = new TaskItemViewModel(_nextTaskId);
            Tasks.Add(newTask);
            _activeTasks.Add(newTask);

            bool completedSuccessfully = false;

            try
            {
                completedSuccessfully = await newTask.RunAsync();
            }
            finally
            {
                _activeTasks.Remove(newTask);
            }

            if (completedSuccessfully)
            {
                CompletedTasksCount++;
            }
        }

        private async Task ClearAllAsync()
        {
            bool shouldClear = await ShowConfirmAsync(
                "ניקוי רשימה",
                "האם אתה בטוח שברצונך לנקות את רשימת המשימות?",
                "כן",
                "לא");

            if (shouldClear)
            {
                Tasks.Clear();
            }
        }

        private void CancelAll()
        {
            foreach (TaskItemViewModel task in _activeTasks.ToList())
            {
                if (task.IsRunning)
                {
                    task.CancelCommand.Execute(null);
                }
            }
        }
    }
}
