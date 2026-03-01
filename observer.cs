namespace module6cw;

public class BrockarageExchange
{
    public Dictionary<string, int> CompanyShares { get; private set; } = [];
    public event Action<string, int>? CompanySharesLinstener;

    public void ChangeCompanyShares(string name, int newValue)
    {
        CompanyShares[name] = newValue;
        CompanySharesLinstener?.Invoke(name, newValue);
    }
}

public interface ICompanyShareProcessor
{
    public void ProcessCompanySharesChanges(string name, int newValue);
}

public class Robot : ICompanyShareProcessor
{
    public Dictionary<string, int> PurchasedShares { get; private set; } = [];
    public void ProcessCompanySharesChanges(string name, int newValue)
    {
        if (PurchasedShares.TryGetValue(name, out int thisShares))
        {
            if (thisShares < newValue)
            {
                Console.WriteLine($"i'm selling shares of company {name}");
            }
        }
        else
        {
            Console.WriteLine($"I'm purchasing shares of company {name}");
        }
    }
}

public class Trader : ICompanyShareProcessor
{
    public void ProcessCompanySharesChanges(string name, int newValue)
    {
        Console.WriteLine($"Share of {name} is changing: {newValue}");
    }
}
