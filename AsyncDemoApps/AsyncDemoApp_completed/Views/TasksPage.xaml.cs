using Microsoft.Extensions.DependencyInjection;
using ViewModels;

namespace Views
{
    public partial class TasksPage : ContentPage
    {
        public TasksPage()
            : this(Application.Current?.Handler?.MauiContext?.Services.GetService<TasksViewModel>()
                   ?? new TasksViewModel())
        {
        }

        public TasksPage(TasksViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
