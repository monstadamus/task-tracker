using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entities;
using TaskTracker.Core.Repositories;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories;

public class ProjectMemberRepository : IProjectMemberRepository
{
    private readonly TaskTrackerDbContext _context;

    public ProjectMemberRepository(TaskTrackerDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectMember?> GetByIdAsync(Guid memberId)
    {
        return await _context.ProjectMembers
            .Include(pm => pm.User)
            .Include(pm => pm.Project)
            .FirstOrDefaultAsync(pm => pm.Id == memberId);
    }

    public async Task<ProjectMember?> GetByUserIdAsync(Guid projectId, Guid userId)
    {
        return await _context.ProjectMembers
            .Include(pm => pm.User)
            .Include(pm => pm.Project)
            .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
    }

    public async Task<List<ProjectMember>> GetByProjectIdAsync(Guid projectId)
    {
        return await _context.ProjectMembers
            .Include(pm => pm.User)
            .Where(pm => pm.ProjectId == projectId)
            .OrderByDescending(pm => pm.Role) 
            .ThenBy(pm => pm.User.Name)
            .ToListAsync();
    }

    public async Task<ProjectMember> AddAsync(ProjectMember projectMember)
    {
        await _context.ProjectMembers.AddAsync(projectMember);
        await _context.SaveChangesAsync();
        return projectMember;
    }

    public async Task UpdateAsync(ProjectMember projectMember)
    {
        _context.ProjectMembers.Update(projectMember);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(ProjectMember projectMember)
    {
        _context.ProjectMembers.Remove(projectMember);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsUserInProjectAsync(Guid projectId, Guid userId)
    {
        return await _context.ProjectMembers
            .AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
    }
}