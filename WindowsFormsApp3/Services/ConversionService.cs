using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFormsApp3.Models;

namespace WindowsFormsApp3.Services
{
    public class ConversionService
    {
        private readonly RateRepository _repo;

        public ConversionService(RateRepository repo)
        {
            _repo = repo;
        }

        // رموز العملات المتاحة في أحدث يوم
        public List<string> GetAvailableCurrencies()
        {
            DailyRates latest = _repo.Latest;
            if (latest == null) return new List<string>();
            return latest.Rates.Keys.ToList();
        }

        // الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر)
        public decimal Convert(decimal amount, string from, string to)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ يجب ألا يكون سالباً");

            DailyRates latest = _repo.Latest;
            if (latest == null)
                throw new InvalidOperationException("لا توجد أسعار محملة");

            if (!latest.Rates.ContainsKey(from) || !latest.Rates.ContainsKey(to))
                throw new ArgumentException("عملة غير متوفرة");

            return amount * (latest.Rates[to] / latest.Rates[from]);
        }

        // سعر وحدة واحدة من العملة المصدر
        public decimal GetUnitRate(string from, string to)
        {
            return Convert(1m, from, to);
        }
    }
}