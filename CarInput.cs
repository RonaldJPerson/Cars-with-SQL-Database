using System;
using System.Globalization;

namespace Assignment_10._3
{
    static class CarInput
    {
        public static bool TryCreate(string vin, string make, string model, string yearText,
            string priceText, out Car car, out string error)
        {
            car = null;
            vin = (vin ?? "").Trim();
            make = (make ?? "").Trim();
            model = (model ?? "").Trim();

            if (vin.Length == 0 || vin.Length > 10 ||
                make.Length == 0 || make.Length > 10 ||
                model.Length == 0 || model.Length > 10)
            {
                error = "VIN, make, and model are required and must be at most 10 characters.";
                return false;
            }

            int year;
            if (!int.TryParse(yearText, NumberStyles.Integer, CultureInfo.CurrentCulture, out year) ||
                year < 1 || year > 9999)
            {
                error = "Enter a year between 1 and 9999.";
                return false;
            }

            decimal price;
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.CurrentCulture, out price) ||
                price < 0 || price > 9999999999999999.99m || decimal.Round(price, 2) != price)
            {
                error = "Enter a non-negative price with at most 16 digits before and 2 digits after the decimal separator.";
                return false;
            }

            car = new Car { VIN = vin, Make = make, Model = model, Year = year, Price = price };
            error = null;
            return true;
        }
    }
}
