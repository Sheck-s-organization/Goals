using Goals.Models;
using SQLite;

namespace Goals.Services;

public class DatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _db;
    private const string DbName = "goals.db3";

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_db is not null) return _db;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, DbName);
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTablesAsync<Goal, Milestone, GoalTask>();
        return _db;
    }

    // --- Goals ---

    public async Task<List<Goal>> GetGoalsAsync() =>
        await (await GetConnectionAsync()).Table<Goal>().ToListAsync();

    public async Task<Goal?> GetGoalAsync(int id) =>
        await (await GetConnectionAsync()).FindAsync<Goal>(id);

    public async Task SaveGoalAsync(Goal goal)
    {
        var db = await GetConnectionAsync();
        if (goal.Id == 0)
            await db.InsertAsync(goal);
        else
            await db.UpdateAsync(goal);
    }

    public async Task DeleteGoalAsync(Goal goal) =>
        await (await GetConnectionAsync()).DeleteAsync(goal);

    // --- Milestones ---

    public async Task<List<Milestone>> GetMilestonesAsync(int goalId) =>
        await (await GetConnectionAsync())
            .Table<Milestone>()
            .Where(m => m.GoalId == goalId)
            .OrderBy(m => m.SortOrder)
            .ToListAsync();

    public async Task SaveMilestoneAsync(Milestone milestone)
    {
        var db = await GetConnectionAsync();
        if (milestone.Id == 0)
            await db.InsertAsync(milestone);
        else
            await db.UpdateAsync(milestone);
    }

    public async Task DeleteMilestoneAsync(Milestone milestone) =>
        await (await GetConnectionAsync()).DeleteAsync(milestone);

    // --- Tasks ---

    public async Task<List<GoalTask>> GetTasksAsync(int milestoneId) =>
        await (await GetConnectionAsync())
            .Table<GoalTask>()
            .Where(t => t.MilestoneId == milestoneId)
            .OrderBy(t => t.SortOrder)
            .ToListAsync();

    public async Task SaveTaskAsync(GoalTask task)
    {
        var db = await GetConnectionAsync();
        if (task.Id == 0)
            await db.InsertAsync(task);
        else
            await db.UpdateAsync(task);
    }

    public async Task DeleteTaskAsync(GoalTask task) =>
        await (await GetConnectionAsync()).DeleteAsync(task);
}
