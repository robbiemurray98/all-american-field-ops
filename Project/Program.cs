using System;
using Microsoft.Extensions.DependencyInjection;
using Project.Models;
using Project.Services;

var input = "40000";
var GetQuote = new GetQuote(new ServiceRequest());

string message = GetQuote.GetQuoteMessage(input, ServicesList.mowing);
Console.WriteLine(message);






