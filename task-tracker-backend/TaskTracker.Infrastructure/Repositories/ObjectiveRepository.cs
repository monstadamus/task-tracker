using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Repositories;
using TaskTracker.Infrastructure.Data;
using TaskTracker.Core.Enums;
using TaskTracker.Core.Enums.Objective;

namespace TaskTracker.Infrastructure.Repositories;

public class ObjectiveRepository : IObjectiveRepository
{
    private readonly TaskTrackerDbContext _context;

    public ObjectiveRepository(TaskTrackerDbContext context)
    {
        _context = context;
    }

    public async Task<Objective?> GetByIdAsync(Guid id)
    {
        return await _context.Objectives
            .Include(o => o.Assignee)
            .Include(o => o.Reporter)
            .Include(o => o.Project)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<List<Objective>> GetByProjectAsync(Guid projectId, ObjectiveStatus? status)
    {
        var query = _context.Objectives
            .Include(o => o.Assignee)
            .Include(o => o.Reporter)
            .Where(o => o.ProjectId == projectId);

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        return await query
            .OrderBy(o => o.CreatedDate)
            .ToListAsync();
    }

    public async Task<Objective> AddAsync(Objective objective)
    {
        await _context.Objectives.AddAsync(objective);
        await _context.SaveChangesAsync();
        return objective;
    }

    public async Task UpdateAsync(Objective objective)
    {
        _context.Objectives.Update(objective);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Objective objective)
    {
        _context.Objectives.Remove(objective);
        await _context.SaveChangesAsync();
    }
    
    public async Task<int> GetCountByProjectAsync(Guid projectId)
    {
        return await _context.Objectives
            .Where(o => o.ProjectId == projectId)
            .CountAsync();
    }
}