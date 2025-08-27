using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Enums.Project;
using TaskTracker.Core.Repositories;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly TaskTrackerDbContext _context;

    public ProjectRepository(TaskTrackerDbContext context)
    {
        _context = context;
    }

    public async Task<Project?> GetByIdAsync(Guid id)
    {
        return await _context.Projects
            .Include(p => p.Members)
                .ThenInclude(m => m.User)
            .Include(p => p.Objectives)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Project>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Projects
            .Include(p => p.Members)
            .Include(p => p.Objectives)
            .Where(p => p.Members.Any(m => m.UserId == userId))
            .ToListAsync();
    }

    public async Task<List<Project>> GetAllAsync(string? search, ProjectStatus? status)
    {
        var query = _context.Projects
            .Include(p => p.Members)
            .Include(p => p.Objectives)
            .AsQueryable();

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
        return await _context.Objectives
            .Where(o => o.ProjectId == projectId)
            .CountAsync();
    }
}