using Goals.Models;

namespace Goals.Services;

public interface IDatabaseService
{
    // Goals
    Task<List<Goal>> GetGoalsAsync();
    Task<Goal?> GetGoalAsync(int id);
    Task SaveGoalAsync(Goal goal);
    Task DeleteGoalAsync(Goal goal);

    // Milestones
    Task<List<Milestone>> GetMilestonesAsync(int goalId);
    Task SaveMilestoneAsync(Milestone milestone);
    Task DeleteMilestoneAsync(Milestone milestone);

    // Tasks
    Task<List<GoalTask>> GetTasksAsync(int milestoneId);
    Task SaveTaskAsync(GoalTask task);
    Task DeleteTaskAsync(GoalTask task);
}
