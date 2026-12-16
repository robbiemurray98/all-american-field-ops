namespace Project.Entities;

public class QuoteLineItemEntity
{
    public int Id {get; set;}

    public int QuoteId {get; set;}
    public QuoteEntity Quote {get; set;} = null!;

    public int ServiceItemId {get; set;}
    public ServiceItemEntity ServiceItem {get; set;} = null!;

    public decimal Quantity {get; set;}
    public decimal UnitPriceSnapshot {get; set;}
    public decimal UnitTotal {get; set;}


}