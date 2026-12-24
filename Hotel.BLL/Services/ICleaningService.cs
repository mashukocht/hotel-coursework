using Hotel.DomainModel.Entities;

namespace Hotel.BLL.Services;

public interface ICleaningService
{
    Task<List<CleaningTask>> GetPendingTasksAsync();
    Task CompleteTaskAsync(int taskId);
}