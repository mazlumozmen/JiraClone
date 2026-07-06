namespace JiraClone.Web.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;

    public List<Issue> Issues { get; set; } = new();
}