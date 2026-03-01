namespace module6cw;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- part 1 ---");

        Console.Write("Enter amount of people: ");
        string? rawPeopleAmount = Console.ReadLine();

        Console.Write("Enter trip class(econom, standard, bussines): ");
        string? rawTripClass = Console.ReadLine();

        Console.Write("Enter trip method(bus, trane, plane): ");
        string? tripMethod = Console.ReadLine();

        _ = int.TryParse(rawPeopleAmount, out int peopleAmount);
        TripClass tripClass = rawTripClass switch
        {
            "econom" => TripClass.Econom,
            "standard" => TripClass.Standard,
            "bussines" => TripClass.Bussines,
            _ => throw new InvalidDataException("Invalid trip class"),
        };

        ICostCalculationStrategy calculationStrategy = tripMethod switch
        {
            "bus" => new BusTripCalculation(),
            "trane" => new TraneTripCalculation(),
            "plane" => new PlanTripCalculation(),
            _ => throw new InvalidDataException("Invalid tripMethod")
        };

        TravelBookingContext travelBookingContext = new();
        travelBookingContext.CurrentCalculationStrategy = calculationStrategy;
        travelBookingContext.UseCalculationStrategy(peopleAmount, tripClass);

        Console.WriteLine("--- part 2 ---");

        BrockarageExchange brockarageExchange = new();
        Robot robot = new();
        Trader trader = new();

        brockarageExchange.CompanySharesLinstener += robot.ProcessCompanySharesChanges;
        brockarageExchange.CompanySharesLinstener += trader.ProcessCompanySharesChanges;

        brockarageExchange.ChangeCompanyShares("Apple", 1000);
        brockarageExchange.ChangeCompanyShares("Asus", 1000);
        brockarageExchange.ChangeCompanyShares("Dell", 1000);

        brockarageExchange.ChangeCompanyShares("Apple", 1200);

        brockarageExchange.CompanySharesLinstener -= robot.ProcessCompanySharesChanges;
        brockarageExchange.CompanySharesLinstener -= trader.ProcessCompanySharesChanges;
    }
}
