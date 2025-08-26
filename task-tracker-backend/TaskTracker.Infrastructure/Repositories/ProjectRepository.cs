using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Project;
using TaskTracker.Core.Repositories;
using TaskTracker.Infrastructure.Data;
using Task = System.Threading.Tasks.Task;

namespace TaskTracker.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    public readonly TaskTrackerDbContext _context;

    public ProjectRepository(TaskTrackerDbContext context)
    {
        _context = context;
    }

    public async Task<Project?> GetByIdAsync(Guid id, Guid ownerId)
    {
        return await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);
    }

    public async Task<List<Project>> GetAllAsync(Guid ownerId, string? search, ProjectStatus? status)
    {
        var query = _context.Projects
            .Where(p => p.OwnerId == ownerId);

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(p => p.Name
                .ToLower().Contains(search.ToLower()));
        }

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }
    
        return await query.ToListAsync();
    }

    public async Task<Project> AddAsync(Project project)
    {
        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task UpdateAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Project project)
    {
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }
    
    public async Task<int> GetObjectivesCountAsync(Guid projectId)
    {
        return await _context.Projects
            .Where(p => p.Id == projectId)
            .SelectMany(p => p.Objectives)
            .CountAsync();
    }
}