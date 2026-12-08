using Xunit;
using Project.Services;
using Project.Models;
using System.Net.Cache;

namespace FieldOps.Tests.Services;

public class GetQuoteTests
{

    private readonly CreateService _mowingService = new()
    {
        Name = "mowing",
        BaseFee = 35m,
        RatePerSquareFoot = 0.003m,
        MinimumCharge = 65m
    };

    [Fact]
    public void GetQuoteMessage_StandardSquareFootage_ReturnsCalculatedTotal()
    {
        // Arrange
        var request = new GetQuote(new ServiceRequest());
        string input = "50000";
        string expectedQuote = $"{185.00m:C}";

        // Act

        string actualQuote = request.GetQuoteMessage(input, _mowingService);

        // Assert
        Assert.Equal(expectedQuote, actualQuote);


    }

// lower guard clause


    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("-500")]
    public void GetQuoteMessage_ZeroOrNegativeInput_ReturnsValidationErrorMessage(string invalidSqFt)
    {
        var request = new GetQuote(new ServiceRequest());

        string result = request.GetQuoteMessage(invalidSqFt, _mowingService);

        Assert.Contains("greater than 0", result);
    }

// upper guard clause

    [Theory]
    [InlineData("87001")]
    [InlineData("1000000")]
    public void GetQuoteMessage_AboveMaxSquareFootage_ArgumentOutOfRangeException(string invalidSqFt)
    {

        var request = new GetQuote(new ServiceRequest());

        var result = request.GetQuoteMessage(invalidSqFt, _mowingService);

        Assert.Contains("less than 87000", result);
    }

    // within boundaries
    [Theory]
    [InlineData("1", "$65.00")]
    [InlineData("87000", "$296.00")]
    public void GetQuoteMessage_ValidBoundariesInput_ReturnsExpectedQuote(string validSqFt, string expectedResult)
    {

        var request = new GetQuote(new ServiceRequest());

        var result = request.GetQuoteMessage(validSqFt, _mowingService);

        // Assert.equal(expected, actual)
        Assert.Equal(expectedResult, result);
    }

    // non integer strings
    [Theory]
    [InlineData("1o")]
    [InlineData("one")]
    public void GetQuoteMessage_NonIntegerInput_FormatException(string invalidSqFt)
    {
        var request = new GetQuote(new ServiceRequest());

        var exception = Assert.Throws<FormatException>(() => request.GetQuoteMessage(invalidSqFt, _mowingService));

        Assert.Contains("not a valid square footage.", exception.Message);

    }
}