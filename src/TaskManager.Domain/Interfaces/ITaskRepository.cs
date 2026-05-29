using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Interfaces;

public interface ITaskRepository
{    
    Task<IEnumerable<TaskItem>> GetAllAsync();
    
    Task<TaskItem?> GetByIdAsync(int id);
 
    Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatusEnum status);
    
    Task<TaskItem> AddAsync(TaskItem task);
    
    Task UpdateAsync(TaskItem task);
    
    Task DeleteAsync(int id);
}