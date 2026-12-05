namespace Project.Models;
public class CreateService
{
    public required string Name {get; init;}

    public decimal BaseFee {get; init;}
    public decimal RatePerSquareFoot {get; init;}

    public decimal MinimumCharge {get; init;}
}