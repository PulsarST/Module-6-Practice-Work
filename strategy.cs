namespace module6cw;

public enum TripClass
{
    Econom = 100, Standard = 200, Bussines = 300
}

public interface ICostCalculationStrategy
{
    void Calculate(int peopleAmount, TripClass tripClass);
}

public class TraneTripCalculation : ICostCalculationStrategy
{
    public void Calculate(int peopleAmount, TripClass tripClass)
    {
        int tripClassCost = (int)tripClass;
        Console.WriteLine($"cost: {peopleAmount * tripClassCost * 2}");
    }
}

public class PlanTripCalculation : ICostCalculationStrategy
{
    public void Calculate(int peopleAmount, TripClass tripClass)
    {
        int tripClassCost = (int)tripClass;
        Console.WriteLine($"cost: {peopleAmount * tripClassCost * 3}");
    }
}

public class BusTripCalculation : ICostCalculationStrategy
{
    public void Calculate(int peopleAmount, TripClass tripClass)
    {
        int tripClassCost = (int)tripClass;
        Console.WriteLine($"cost: {peopleAmount * tripClassCost}");
    }
}

public class TravelBookingContext
{
    public ICostCalculationStrategy? CurrentCalculationStrategy { get; set; }

    public void UseCalculationStrategy(int peopleAmount, TripClass tripClass)
    {
        CurrentCalculationStrategy?.Calculate(peopleAmount, tripClass);
    }
}
