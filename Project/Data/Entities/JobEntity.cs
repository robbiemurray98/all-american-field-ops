namespace Project.Entities;
using Project.Enums;

public class JobEntity
{
    public int Id {get; set;}

    public int CustomerId {get; set;}
    public CustomerEntity Customer {get; set;} = null!;

    public int ServiceLocationId {get; set;}
    public ServiceLocationEntity Location {get; set;} = null!;

    public int? QuoteId {get; set;}
    public QuoteEntity? Quote {get; set;}

    public DateTime CreatedAtUtc {get; set;}
    public DateTime ScheduledDate {get; set;}
    public DateTime UpdatedAtUtc {get; set;}
    public string JobNotes {get; set;} = string.Empty;


    public JobStatus Status {get; private set;} = JobStatus.Unscheduled;

    public void MarkAsScheduled()
    {
        if(Status != JobStatus.Unscheduled)
            throw new InvalidOperationException($"Cannot schedule a quote in {Status} status.");
        
        Status = JobStatus.Scheduled;
    }

    public void InProgress()
    {
        if(Status != JobStatus.Scheduled)
            throw new InvalidOperationException($"Cannot mark as in progress in {Status} status.");

        Status = JobStatus.InProgress;
    }

    public void Completed()
    {
        if(Status != JobStatus.InProgress)
            throw new InvalidOperationException($"Cannot mark a job as complete in {Status} status.");
            
        Status = JobStatus.Completed;
    }

    public void Cancelled()
    {
        Status = JobStatus.Cancelled;
    }


    // join entity may assign to multiple crew members
    public ICollection<JobAssignmentEntity> Assignments {get; set;} = new List<JobAssignmentEntity>();

    // line item entity connects to service item
    public ICollection<JobLineItemEntity> JobLineItems {get; set;} = new List<JobLineItemEntity>();

    // add status enum
}