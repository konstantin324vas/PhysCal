using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace PhysLib
{
    public sealed class UnitSystem
    {
        public string Name { get; }

        public IReadOnlyDictionary<string,
            (double coef, Dimension dimen, Kind ki)>
            Units { get; }

        public IReadOnlyDictionary<string, double>
            Prefixes { get; }

        public UnitSystem(
            string name,
            Dictionary<string,
                (double coef, Dimension dimen, Kind ki)> units,
            Dictionary<string, double> prefixes)
        {
            Name = name;

            Units = new ReadOnlyDictionary<string,
                (double coef, Dimension dimen, Kind ki)>(
                    new Dictionary<string,
                        (double coef, Dimension dimen, Kind ki)>(
                            units, StringComparer.Ordinal));

            Prefixes = new ReadOnlyDictionary<string, double>(
                new Dictionary<string, double>(
                    prefixes, StringComparer.Ordinal));
        }
    }
}
