using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;
        
    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {        
        return await _context.Tasks
                             .AsNoTracking()
                             .ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {        
        return await _context.Tasks.FindAsync(id);
    }

    public async Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskStatusEnum status)
    {        
        return await _context.Tasks
                             .AsNoTracking()
                             .Where(t => t.Status == status)
                             .ToListAsync();
    }

    public async Task<TaskItem> AddAsync(TaskItem task)
    {        
        await _context.Tasks.AddAsync(task);        
        
        await _context.SaveChangesAsync();
        
        return task;
    }

    public async Task UpdateAsync(TaskItem task)
    {        
        _context.Tasks.Update(task);        
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)    {
        
        var task = await _context.Tasks.FindAsync(id);
        
        if (task != null)
        {            
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}