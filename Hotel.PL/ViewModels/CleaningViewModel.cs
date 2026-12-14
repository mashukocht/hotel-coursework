using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Hotel.DomainModel.Enums;

namespace Hotel.PL.ViewModels;

public partial class CleaningViewModel : ObservableObject
{
    private readonly HotelContext _context;

    // Список ВСЕХ задач (и промежуточных, и выездных)
    public ObservableCollection<CleaningTask> Tasks { get; } = new();

    public CleaningViewModel(HotelContext context)
    {
        _context = context;
    }

    [RelayCommand]
    public async Task LoadTasksAsync()
    {
        Tasks.Clear();
        
        var today = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Utc);
        
        // Загружаем задачи, которые нужно сделать сегодня или они просрочены
        var tasksFromDb = await _context.CleaningTasks
            .Include(t => t.Room)
            .Where(t => t.Status == CleaningTaskStatus.pending && t.ScheduledDate <= today)
            .OrderBy(t => t.ScheduledDate)
            .ToListAsync();

        foreach (var task in tasksFromDb)
        {
            Tasks.Add(task);
        }
    }

    [RelayCommand]
    private async Task CompleteTaskAsync(CleaningTask? task)
    {
        if (task == null) return;

        task.Status = CleaningTaskStatus.done;
        task.CompletedAt = DateTime.UtcNow;

        if (task.Type == CleaningTaskType.checkout && task.Room != null)
        {
            task.Room.CleanStatus = CleanStatus.Clean;
            task.Room.LastCleanDate = DateTime.UtcNow.Date;
        }

        await _context.SaveChangesAsync();
        await LoadTasksAsync(); // Обновляем список
    }
}