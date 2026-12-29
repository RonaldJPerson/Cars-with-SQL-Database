using System;
using System.Globalization;
using Assignment_10._3;

internal static class Program
{
    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
    }

    private static bool Valid(string vin, string make, string model, string year, string price)
    {
        Car car;
        string error;
        bool result = CarInput.TryCreate(vin, make, model, year, price, out car, out error);
        Check(result ? car != null && error == null : car == null && !string.IsNullOrEmpty(error),
            "Validation must return either a car or an error.");
        return result;
    }

    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        Car car;
        string error;
        Check(CarInput.TryCreate(" 001ABC ", " Ford ", " Focus ", "2020", "1234.50", out car, out error)
            && car.VIN == "001ABC" && car.Make == "Ford" && car.Model == "Focus"
            && car.Year == 2020 && car.Price == 1234.50m, "Valid input should be trimmed and parsed.");
        Check(Valid("1234567890", "1234567890", "1234567890", "1", "9999999999999999.99"), "Schema boundaries.");
        Check(Valid("x", "x", "x", "9999", "0.00"), "Zero price and maximum year.");
        Check(!Valid(null, "x", "x", "2020", "1"), "VIN is required.");
        Check(!Valid("12345678901", "x", "x", "2020", "1"), "VIN length.");
        Check(!Valid("x", " ", "x", "2020", "1"), "Make is required.");
        Check(!Valid("x", "x", "12345678901", "2020", "1"), "Model length.");
        Check(!Valid("x", "x", "x", "abc", "1"), "Invalid year.");
        Check(!Valid("x", "x", "x", "0", "1"), "Nonpositive year.");
        Check(!Valid("x", "x", "x", "10000", "1"), "Year out of range.");
        Check(!Valid("x", "x", "x", "2020", "-1"), "Negative price.");
        Check(!Valid("x", "x", "x", "2020", "1.001"), "Price scale.");
        Check(!Valid("x", "x", "x", "2020", "10000000000000000"), "Price precision.");
        Check(!Valid("x", "x", "x", "2020", "9999999999999999999999999999999999"), "Price overflow.");
        Check(!Valid("x", "x", "x", "2020", "not a price"), "Invalid price.");
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
        Check(Valid("x", "x", "x", "2020", "1,50"), "Current-culture decimal separator.");
        Console.WriteLine("Car input checks passed.");
    }
}
