namespace Project.Entities;

public class CrewMemberEntity
{
    public int Id {get; set;}
    public string FirstName {get; set;} = string.Empty;
    public string LastName {get; set;} = string.Empty;
    public DateTime CreatedAtUtc {get; set;}
    public DateTime UpdatedAtUtc {get; set;}
    public bool IsActive {get; set;} = true;

    public ICollection<JobAssignmentEntity> Assignments {get; set;} = new List<JobAssignmentEntity>();
}