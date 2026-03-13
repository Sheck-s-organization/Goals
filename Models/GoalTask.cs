using SQLite;

namespace Goals.Models;

// Named GoalTask to avoid conflict with System.Threading.Tasks.Task
[Table("Tasks")]
public class GoalTask
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int MilestoneId { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    public int SortOrder { get; set; }
}
