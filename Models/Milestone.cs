using SQLite;

namespace Goals.Models;

[Table("Milestones")]
public class Milestone
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int GoalId { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    public DateTime? DueDate { get; set; }

    public int SortOrder { get; set; }
}
