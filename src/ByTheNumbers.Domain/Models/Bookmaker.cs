namespace ByTheNumbers.Domain.Models;

public class Bookmaker
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public List<Market> Markets { get; set; } = new();
}
