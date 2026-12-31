using System;
using System.Collections.Generic;

namespace WindowsFormsApp3.Services
{
    public class FavoritesService
    {
        private readonly List<Tuple<string, string>> _pairs
            = new List<Tuple<string, string>>();

        public IReadOnlyList<Tuple<string, string>> Pairs => _pairs;

        // يرجع false إن كان الزوج مكرراً
        public bool Add(string from, string to)
        {
            foreach (var p in _pairs)
                if (p.Item1 == from && p.Item2 == to) return false;
            _pairs.Add(Tuple.Create(from, to));
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index >= 0 && index < _pairs.Count) _pairs.RemoveAt(index);
        }
    }
}