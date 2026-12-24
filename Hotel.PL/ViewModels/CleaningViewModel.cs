using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class CleaningViewModel : ObservableObject
{
    private readonly HotelContext _context;
    private readonly ICleaningService _cleaningService;

    public ObservableCollection<CleaningTask> Tasks { get; } = new();

    public CleaningViewModel(HotelContext context, ICleaningService cleaningService)
    {
        _context = context;
        _cleaningService = cleaningService;
    }

    [RelayCommand]
    public async Task LoadTasksAsync()
    {
        Tasks.Clear();
        var tasks = await _cleaningService.GetPendingTasksAsync();
        foreach (var task in tasks) Tasks.Add(task);
    }

    [RelayCommand]
    private async Task CompleteTaskAsync(CleaningTask? task)
    {
        if (task == null) return;
        await _cleaningService.CompleteTaskAsync(task.TaskId);
        await LoadTasksAsync();
    }
}