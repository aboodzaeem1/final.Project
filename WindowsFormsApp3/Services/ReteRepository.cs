using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;
using WindowsFormsApp3.Models;

namespace WindowsFormsApp3.Services
{
    public class RateRepository
    {
        private readonly SortedList<DateTime, DailyRates> _archive
            = new SortedList<DateTime, DailyRates>();

        public IList<DateTime> Dates => _archive.Keys;

        public DailyRates Latest =>
            _archive.Count == 0 ? null : _archive.Values[_archive.Count - 1];

        public DailyRates GetByDate(DateTime date)
        {
            DailyRates result;
            return _archive.TryGetValue(date.Date, out result) ? result : null;
        }

        public IEnumerable<DailyRates> GetRange(DateTime from, DateTime to)
        {
            foreach (var item in _archive)
                if (item.Key >= from.Date && item.Key <= to.Date)
                    yield return item.Value;
        }

        public void LoadFile(string path)
        {
            try
            {
                JObject json = JObject.Parse(File.ReadAllText(path));

                DateTime date;
                if (!DateTime.TryParseExact((string)json["date"], "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    throw new FormatException("تاريخ غير صالح");

                if ((string)json["base"] != "USD")
                    throw new FormatException("العملة المرجعية يجب أن تكون USD");

                var rates = new Dictionary<string, decimal>();
                foreach (JProperty p in ((JObject)json["rates"]).Properties())
                    rates[p.Name] = (decimal)p.Value;

                _archive[date] = new DailyRates(date, rates);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException(
                    "تعذر قراءة الملف " + Path.GetFileName(path) + ": " + ex.Message, ex);
            }
        }

        internal IEnumerable<DailyRates> GetRange(object value1, DateTime value2)
        {
            throw new NotImplementedException();
        }

        public int LoadFolder(string folder, List<string> errors)
        {
            int count = 0;
            if (!Directory.Exists(folder)) return 0;
            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                try { LoadFile(file); count++; }
                catch (Exception ex) { errors.Add(ex.Message); }
            }
            return count;
        }
    }
}