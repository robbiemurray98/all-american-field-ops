namespace Project.Entities;

public class JobAssignmentEntity
{
    public int Id {get; set;}
    
    public int JobId {get; set;}
    public JobEntity Job {get; set;} = null!;

    public int CrewMemberId {get; set;}
    public CrewMemberEntity CrewMember {get; set;} = null!;
}