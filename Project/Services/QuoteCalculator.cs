// using Project.Models;

using System;
using System.Threading;
using Project.Models;

namespace Project.Services;

public class ServicesList
{
    // using get but not set makes services readable but not editable
        public static CreateService mowing { get; } = new CreateService
    {
        Name = "mowing",
        BaseFee = 35m,
        RatePerSquareFoot = 0.003m,
        MinimumCharge = 65m
    };

    public static CreateService mulching { get; } = new CreateService
    {
        Name = "mulching",
        BaseFee = 75m,
        RatePerSquareFoot = 1.1m,
        MinimumCharge = 250m,
    };

    public static CreateService leafCleanUp { get; } = new CreateService
    {
        Name = "leaf clean up",
        BaseFee = 75m,
        RatePerSquareFoot = .04m,
        MinimumCharge = 100m
    };

    public static CreateService springCleanUp { get; } = new CreateService
    {
        Name = "spring clean up",
        BaseFee = 85m,
        RatePerSquareFoot = .05m,
        MinimumCharge = 100m
    };
}

public class ServiceRequest
{

    public decimal TryCalculateQuote(Quote request)
    {


        if(request.SquareFootage <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.SquareFootage),
                "Please enter a number greater than 0."
            );
        }

        if(request.SquareFootage > 87_000)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.SquareFootage),
                "Please enter a number less than 87000."
            );
        }

        // checks pass
        // calculate quote
        var price = request.SquareFootage * request.Service.RatePerSquareFoot + request.Service.BaseFee;
        price = Math.Max(price, request.Service.MinimumCharge);
        return price;
    }


}


