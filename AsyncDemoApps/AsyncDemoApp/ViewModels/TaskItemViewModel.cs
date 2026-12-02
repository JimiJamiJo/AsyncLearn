using System.Windows.Input;

namespace ViewModels
{
    public class TaskItemViewModel : BaseViewModel
    {
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
        private int _taskId;
        private double _progress;
        private string _statusText;
        private bool _isCancelEnabled = true;
        private bool _isRunning;

        public int TaskId
        {
            get => _taskId;
            private set
            {
                if (_taskId != value)
                {
                    _taskId = value;
                    OnPropertyChanged();
                }
            }
        }

        public double Progress
        {
            get => _progress;
            set
            {
                if (_progress != value)
                {
                    _progress = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StatusText
        {
            get => _statusText;
            set
            {
                if (_statusText != value)
                {
                    _statusText = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsCancelEnabled
        {
            get => _isCancelEnabled;
            set
            {
                if (_isCancelEnabled != value)
                {
                    _isCancelEnabled = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsRunning
        {
            get => _isRunning;
            private set
            {
                if (_isRunning != value)
                {
                    _isRunning = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand CancelCommand { get; }

        public TaskItemViewModel(int taskId)
        {
            TaskId = taskId;
            _statusText = $"משימה {TaskId} ממתינה...";
            CancelCommand = new Command(CancelTask);
        }

        private void CancelTask()
        {
            if (IsCancelEnabled && IsRunning)
            {
                _cts.Cancel();
                IsCancelEnabled = false;
            }
        }

        public async Task<bool> RunAsync()
        {
            IsRunning = true;
            StatusText = $"משימה {TaskId} פועלת...";

            try
            {
                for (int i = 1; i <= 100; i++)
                {
                    if (_cts.Token.IsCancellationRequested)
                    {
                        StatusText = $"משימה {TaskId} בוטלה";
                        return false;
                    }

                    Progress = i / 100.0;
                    await Task.Delay(Random.Shared.Next(20, 101), _cts.Token);
                }

                StatusText = $"משימה {TaskId} הסתיימה בהצלחה";
                return true;
            }
            catch (OperationCanceledException)
            {
                StatusText = $"משימה {TaskId} בוטלה";
                return false;
            }
            finally
            {
                IsRunning = false;
                IsCancelEnabled = false;
                _cts.Dispose();
            }
        }
    }
}
