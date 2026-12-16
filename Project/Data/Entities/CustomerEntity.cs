using System.Data.Common;

namespace Project.Entities;

public class CustomerEntity
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public string Email {get; set;} = string.Empty;
    public string PhoneNumber {get; set;} = string.Empty;
    public DateTime CreatedAtUtc {get; set;}
    public DateTime UpdatedAtUtc {get; set;}
    public bool IsActive {get; set;} = true;

    public ICollection<ServiceLocationEntity> ServiceLocations {get; set;} = new List<ServiceLocationEntity>();
    public ICollection<QuoteEntity> Quotes {get; set;} = new List<QuoteEntity>();
    public ICollection<JobEntity> Jobs {get; set;} = new List<JobEntity>();
}