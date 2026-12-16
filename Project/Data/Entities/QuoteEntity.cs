using Project.Enums;

namespace Project.Entities;

public class QuoteEntity
{
    public int Id {get; set;}
    // public string CustomerName {get; set;} = string.Empty;
    public int CustomerId {get; set;}
    public CustomerEntity Customer {get; set;} = null!;

    public int ServiceLocationId {get; set;}
    public ServiceLocationEntity Location {get; set;} = null!;


    public decimal SquareFootage {get; set;}
    // use ServiceRequest to return decimal rather than string
    public decimal CalculatedTotal {get; set;}
    public DateTime CreatedAtUtc {get; set;} 
    public DateTime UpdatedAtUtc {get; set;} 

    public QuoteStatus Status {get; private set;} = QuoteStatus.Draft;

    public void MarkAsSent()
    {
        if(Status != QuoteStatus.Draft)
            throw new InvalidOperationException($"Cannot send a quote in {Status} status.");

        Status = QuoteStatus.Sent;
        
    }

    public void Accepted()
    {
        if(Status != QuoteStatus.Sent)
            throw new InvalidOperationException($"Cannot accept a quote in {Status} status.");
        
        Status = QuoteStatus.Accepted;
    }

    public void Declined()
    {
        if(Status != QuoteStatus.Sent)
            throw new InvalidOperationException($"Cannot decline a quote in {Status} status.");

        Status = QuoteStatus.Declined;
    }

    public void Expired()
    {
        if(Status != QuoteStatus.Sent)
            throw new InvalidOperationException($"Cannot expire a quote in {Status} status");

        Status = QuoteStatus.Expired;
    }
    // connects to service item(s)
    public ICollection<QuoteLineItemEntity> LineItems {get; set;} = new List<QuoteLineItemEntity>();

    // add a status enum
}