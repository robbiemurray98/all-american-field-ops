using System;
using Project.DTOs;

namespace Project.Services;

public class GetQuote(ServiceRequest calculator)
{
    public string GetQuoteMessage(string? input, CreateService service)
    {
        if (!int.TryParse(input, out int squareFootage))
        {
            throw new FormatException($"'{input}' is not a valid square footage. Please enter a whole number." );
            
        } 
        
            var request = new QuoteDto
            {
                Service = service,
                SquareFootage = squareFootage

            };

            try
            {
                decimal total = calculator.TryCalculateQuote(request);
                return $"{total:C}";
            }
                catch(ArgumentOutOfRangeException ex)
            {
                return ex.Message;
            }
        
    }
}