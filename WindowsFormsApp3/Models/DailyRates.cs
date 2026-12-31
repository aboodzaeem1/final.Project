using System;
using System.Collections.Generic;

namespace WindowsFormsApp3.Models
{
    public class DailyRates
    {
        public DateTime Date { get; }
        public IReadOnlyDictionary<string, decimal> Rates { get; }

        public DailyRates(DateTime date, Dictionary<string, decimal> rates)
        {
            if (rates == null || !rates.ContainsKey("USD") || rates["USD"] != 1m)
                throw new ArgumentException("يجب توفر USD بسعر 1");
            foreach (var r in rates)
                if (r.Value <= 0)
                    throw new ArgumentException("السعر يجب أن يكون موجباً: " + r.Key);

            Date = date;
            Rates = new Dictionary<string, decimal>(rates);
        }
    }
}