namespace Project.Entities;

public class JobLineItemEntity
{
    public int Id {get; set;}

    public int JobId {get; set;}
    public JobEntity Job {get; set;} = null!;

    public int ServiceItemId {get; set;}
    public ServiceItemEntity ServiceItem {get; set;} = null!;

    public decimal TotalInvoice {get; set;}
    public string CustomerNotes {get; set;} = string.Empty;
    public string BusinessNotes {get; set;} = string.Empty;

    // public ICollection<JobEntity> Jobs {get; set;} = new List<JobEntity>();
}