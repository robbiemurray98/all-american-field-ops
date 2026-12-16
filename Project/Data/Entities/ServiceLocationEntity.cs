namespace Project.Entities;

public class ServiceLocationEntity
{
    public int Id {get; set;}
    public string StreetAddress {get; set;} = string.Empty;
    public string UnitOrSuite {get; set;} = string.Empty;
    public string City {get; set;} = string.Empty;
    public string State {get; set;} = string.Empty;
    public string PostalCode {get; set;} = string.Empty;

    public int CustomerId {get; set;}
    public CustomerEntity Customer {get; set;} = null!;


}