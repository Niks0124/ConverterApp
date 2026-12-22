using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConverterApp
{
    public static class Logic
    {
        public static Dictionary<string, double> GetDefaultRates()
        {
            return new Dictionary<string, double>
            {
                { "RUB", 1.0 },
                { "USD", 82.6705 },
                { "EUR", 89.07 }
            };
        }
        public static string CheckLogin(string login, string password)
        {
            if (login == "admin" && password == "123") return "admin";
            if (login == "user" && password == "123") return "user";
            return null;
        }
        public static double Convert(double amount, string from, string to, Dictionary<string, double> rates)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма должна быть больше нуля");

            if (!rates.ContainsKey(from) || !rates.ContainsKey(to))
                throw new ArgumentException("Неизвестная валюта");

            double inRub = amount * rates[from];
            return inRub / rates[to];
        }
        
    }
}
