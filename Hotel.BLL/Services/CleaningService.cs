using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Microsoft.EntityFrameworkCore;
using Hotel.Interfaces.Services;

namespace Hotel.BLL.Services;

public class CleaningService : ICleaningService
{
    private readonly HotelContext _context; //контекст бд, через него работаем с бд

    public CleaningService(HotelContext context)//конструктор получает HotelContext через DI
    {
        _context = context;
    }
    // Получение списка задач уборки (на сегодня и просроченные)
    public async Task<List<CleaningTask>> GetPendingTasksAsync()
    {
        var today = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Utc);
        return await _context.CleaningTasks
            .Include(t => t.Room)
            .Where(t => t.Status == CleaningTaskStatus.pending && t.ScheduledDate <= today)
            .OrderBy(t => t.ScheduledDate)
            .ToListAsync();
    }
    // Завершение задачи уборки (нажатие «Убрано»)
    public async Task CompleteTaskAsync(int taskId)
    {
        var task = await _context.CleaningTasks
            .Include(t => t.Room)
            .FirstOrDefaultAsync(t => t.TaskId == taskId);

        if (task == null) return;

        task.Status = CleaningTaskStatus.done;
        task.CompletedAt = DateTime.UtcNow;

        if (task.Type == CleaningTaskType.checkout && task.Room != null)
        {
            task.Room.CleanStatus = CleanStatus.Clean;
            task.Room.LastCleanDate = DateTime.UtcNow.Date;
        }

        await _context.SaveChangesAsync();
    }
}