using System.Globalization;

namespace BikesProject.App;

public static class Configurer
{
    public static ConfigurerData GetConfiguration()
    {
        var configurerData = new ConfigurerData();
        Console.WriteLine("Which bikes do you want to analyze?");
        Console.WriteLine("1. Classic bikes\n2. Electrical bikes\n3. Both");
        string? bikeTypeText;
        int bikeType;
        do
        {
            bikeTypeText = Console.ReadLine();
        } while (!int.TryParse(bikeTypeText, out bikeType) || bikeType < 1 || bikeType > 3);
        switch (bikeType)
        {
            case 1:
                configurerData.ClassicBikes = true;
                configurerData.ElectricalBikes = false;
                break;
            case 2:
                configurerData.ClassicBikes = false;
                configurerData.ElectricalBikes = true;
                break;
            default:
                configurerData.ClassicBikes = true;
                configurerData.ElectricalBikes = true;
                break;
        }
        Console.WriteLine("Which type of the subscription do you want to analyze?");
        Console.WriteLine("1. Members\n2. Casual\n3. Both");
        string? subscriptionTypeText;
        int subscriptionType;
        do
        {
            subscriptionTypeText = Console.ReadLine();
        } while (!int.TryParse(subscriptionTypeText, out subscriptionType) || subscriptionType < 1 ||
                 subscriptionType > 3);
        switch (subscriptionType)
        {
            case 1:
                configurerData.IsMember = true;
                configurerData.IsCasual = false;
                break;
            case 2:
                configurerData.IsMember = false;
                configurerData.IsCasual = true;
                break;
            default:
                configurerData.IsMember = true;
                configurerData.IsCasual = true;
                break;
        }

        DateOnly startDate;
        DateOnly endDate;
        do
        {
            Console.WriteLine("Choose start date (YYYY-MM-DD)");
            string? startDateText;
            do
            {
                startDateText = Console.ReadLine();
            } while (!DateOnly.TryParse(startDateText, CultureInfo.InvariantCulture, out startDate));
            Console.WriteLine("Choose end date (YYYY-MM-DD)");
            string? endDateText;

            do
            {
                endDateText = Console.ReadLine();
            } while (!DateOnly.TryParse(endDateText, CultureInfo.InvariantCulture, out endDate));
        } while (endDate <= startDate);
        configurerData.StartDate = startDate;
        configurerData.EndDate = endDate;

        return configurerData;
    }
}

public class ConfigurerData
{
    public bool ClassicBikes { get; set; }
    public bool ElectricalBikes { get; set; }
    public bool IsCasual { get; set; }
    public bool IsMember { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public bool CheckBike(BikeType bike)
    {
        if (bike == BikeType.ClassicBike && ClassicBikes)
        {
            return true;
        }
        if (bike == BikeType.ElectricBike && ElectricalBikes)
        {
            return true;
        }
        return false;
    }

    public bool CheckSubscription(SubscriptionType subscription)
    {
        if (subscription == SubscriptionType.Casual && IsCasual)
        {
            return true;
        }
        if (subscription == SubscriptionType.Member && IsMember)
        {
            return true;
        }
        return false;
    }

    public bool CheckData(DateOnly date)
    {
        if (date < StartDate || date > EndDate)
        {
            return false;
        }
        return true;
    }
}