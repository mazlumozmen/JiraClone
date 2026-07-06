namespace JiraClone.Web.Models;

public class Issue
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IssueStatus Status { get; set; } = IssueStatus.Todo;

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    public string? AssigneeId { get; set; }
}