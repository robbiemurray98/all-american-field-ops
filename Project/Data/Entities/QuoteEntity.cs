namespace Project.Entities;

public class QuoteEntity
{
    public int Id {get; set;}
    public string CustomerName {get; set;} = string.Empty;
    // string.empty initializes string to ""
    public string ServiceName {get; set;} = string.Empty;
    public decimal SquareFootage {get; set;}
    // use ServiceRequest to return decimal rather than string
    public decimal CalculatedTotal {get; set;}
    public DateTime CreatedAtUtc {get; set;} = DateTime.UtcNow;
}