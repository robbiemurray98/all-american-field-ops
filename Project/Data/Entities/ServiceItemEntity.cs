namespace Project.Entities;

public class ServiceItemEntity
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public decimal BaseFee {get; set;}
    public decimal RatePerSqFt {get; set;}
    public decimal MinimumCharge {get; set;}
}