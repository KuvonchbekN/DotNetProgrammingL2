namespace HungryMonsterCatering.Models;

public class CateringRecord
{
    private int _year;
    private string _clientName = "Unknown client";
    private int _mealsCount;

    public int Year
    {
        get => _year;
        set
        {
            if (value < 2015)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Year cannot be earlier than 2015.");
            }

            _year = value;
        }
    }

    public string ClientName
    {
        get => _clientName;
        set => _clientName = string.IsNullOrWhiteSpace(value)
            ? "Unknown client"
            : value.Trim();
    }

    public int MealsCount
    {
        get => _mealsCount;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Meals count cannot be negative.");
            }

            _mealsCount = value;
        }
    }

    public CateringRecord(int year, string clientName, int mealsCount)
    {
        Year = year;
        ClientName = clientName;
        MealsCount = mealsCount;
    }
}
