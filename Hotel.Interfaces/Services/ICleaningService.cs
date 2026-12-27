using Hotel.DomainModel.Entities;

namespace Hotel.Interfaces.Services;

public interface ICleaningService
{
    Task<List<CleaningTask>> GetPendingTasksAsync();
    Task CompleteTaskAsync(int taskId);
}