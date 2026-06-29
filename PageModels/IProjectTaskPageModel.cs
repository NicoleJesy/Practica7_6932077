using CommunityToolkit.Mvvm.Input;
using EJERCICIOAnh6932077.Models;

namespace EJERCICIOAnh6932077.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}