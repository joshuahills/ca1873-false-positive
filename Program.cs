using Microsoft.Extensions.Logging;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

public class SomeService(ILogger<SomeService> logger)
{
    private static readonly string something = "something";

    public void DoSomething()
    {
        // False positive?
        logger.LogInformation("Doing {Something}...", something);
    }
}
