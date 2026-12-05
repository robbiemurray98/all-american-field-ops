using Microsoft.Extensions.DependencyInjection;
using Project.Services;
namespace Project.Models;

public class Quote
{
    public required CreateService Service { get; init; }
    public decimal SquareFootage {get; init;}

}