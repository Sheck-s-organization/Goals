using System.Collections.ObjectModel;
using Goals.Models;
using Goals.Services;

namespace Goals.ViewModels;

public class GoalListViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;

    public ObservableCollection<Goal> Goals { get; } = new();

    public GoalListViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "My Goals";
    }

    public async Task LoadGoalsAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            Goals.Clear();
            var goals = await _db.GetGoalsAsync();
            foreach (var goal in goals)
                Goals.Add(goal);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task AddGoalAsync(Goal goal)
    {
        await _db.SaveGoalAsync(goal);
        Goals.Add(goal);
    }

    public async Task DeleteGoalAsync(Goal goal)
    {
        await _db.DeleteGoalAsync(goal);
        Goals.Remove(goal);
    }

    public async Task ToggleGoalCompletedAsync(Goal goal)
    {
        goal.IsCompleted = !goal.IsCompleted;
        goal.CompletedAt = goal.IsCompleted ? DateTime.UtcNow : null;
        await _db.SaveGoalAsync(goal);
    }
}
