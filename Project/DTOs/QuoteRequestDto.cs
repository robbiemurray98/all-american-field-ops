using Microsoft.Extensions.DependencyInjection;
using Project.Services;
namespace Project.DTOs;

public class QuoteDto
{
    public required CreateService Service { get; init; }
    public decimal SquareFootage {get; init;}

}