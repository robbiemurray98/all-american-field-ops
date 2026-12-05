using Project.Models;

namespace Project.Services;

public class GetQuote(ServiceRequest calculator)
{
    public string GetQuoteMessage(string? input, CreateService service)
    {
        if (!int.TryParse(input, out int squareFootage))
        {
            return "Please enter a whole number.";
        } 
        
            var request = new Quote
            {
                Service = service,
                SquareFootage = squareFootage

            };

            try
            {
                decimal total = calculator.TryCalculateQuote(request);
                return $"Your quote is: {total:C}";
            }
                catch(ArgumentOutOfRangeException ex)
            {
                return ex.Message;
            }
        
    }
}