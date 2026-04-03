namespace DocFlow.Api.Models;

public class ProcessingSummary
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public int TotalDocuments { get; set; }
    public int Completed { get; set; }
    public int Failed { get; set; }
    public int InProgress { get; set; }
    public Dictionary<string, int> ByClassification { get; set; } = new();
}
