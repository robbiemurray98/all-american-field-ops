using Xunit;
using Project.Services;
using Project.DTOs;

namespace FieldOps.Tests.Services;


public class ServiceRequestTests
{

    private readonly CreateService _mowingService = new()
    {
            Name = "mowing",
            BaseFee = 35m,
            RatePerSquareFoot = 0.003m,
            MinimumCharge = 65m
    };

    // lower guard clauses
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-500)]
    public void TryCalculateQuote_ZeroOrNegativeSquareFootage_ThrowsOutOfRangeException(decimal invalidSqft)
    {

        var quote = new QuoteDto
        {
            Service = _mowingService,
            SquareFootage = invalidSqft
        };

        var request = new ServiceRequest();
        
        
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => request.TryCalculateQuote(quote));

        Assert.Equal("SquareFootage", exception.ParamName);
        Assert.Contains("greater than 0", exception.Message);
    }

    // upper guard clauses
    [Theory]
    [InlineData(87001)]
    [InlineData(1000000)]
    public void TryCalculateQuote_AboveMaxSquareFootage_ArgumentOutOfRangeException(decimal invalidSqFt)
    {

        var quote = new QuoteDto
        {
            Service = _mowingService,
            SquareFootage = invalidSqFt
        };

        var request = new ServiceRequest();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => request.TryCalculateQuote(quote));

        Assert.Equal("SquareFootage", exception.ParamName);
        Assert.Contains("less than 87000", exception.Message);
    }



}