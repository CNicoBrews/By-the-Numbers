namespace ByTheNumbers.Domain.Models;

public class Market
{
    public string Key { get; set; } = string.Empty;
    public List<Outcome> Outcomes { get; set; } = new();
}
