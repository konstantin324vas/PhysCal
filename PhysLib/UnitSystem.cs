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
            
        public IReadOnlyList<string?> BaseUnits { get; }
        
        private readonly HashSet<string> prefixableUnits;
        
        public IReadOnlyDictionary<
			(Dimension dimension, Kind kind),
			IReadOnlyList<string>> MixedUnitGroups { get; }

		public bool AllowsPrefix(string symbol)
		{
			return prefixableUnits.Contains(symbol);
		}

        public UnitSystem(
		    string name,
		    Dictionary<string,
		        (double coef, Dimension dimen, Kind ki)> units,
		    Dictionary<string, double> prefixes,
		    string?[]? baseUnits = null,
		    IEnumerable<string>? prefixableUnits = null,
		    Dictionary<(Dimension, Kind), string[]>?
				mixedUnitGroups = null)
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
                    
            baseUnits ??= new string?[7];

			if (baseUnits.Length != 7)
			{
			    throw new ArgumentException(
			        "Exactly seven base unit slots are required.");
			}
			
			foreach (string? symbol in baseUnits)
			{
			    if (symbol == null)
			        continue;
			
			    if (!Units.ContainsKey(symbol))
			    {
			        throw new ArgumentException(
			            $"Unknown base unit: {symbol}");
			    }
			}
			
			BaseUnits = Array.AsReadOnly(
			    (string?[])baseUnits.Clone());
			    
			this.prefixableUnits = new HashSet<string>(
			    prefixableUnits ?? Units.Keys,
			    StringComparer.Ordinal);
			
			foreach (string symbol in this.prefixableUnits)
			{
			    if (!Units.ContainsKey(symbol))
			    {
			        throw new ArgumentException(
			            $"Unknown prefixable unit: {symbol}");
			    }
			}
			
			var groups = new Dictionary<
			    (Dimension, Kind),
			    IReadOnlyList<string>>();
			
			if (mixedUnitGroups != null)
			{
			    foreach (var group in mixedUnitGroups)
			    {
			        if (group.Value.Length == 0)
			            throw new ArgumentException(
			                "Mixed unit group cannot be empty.");
			
			        groups.Add(
			            group.Key,
			            Array.AsReadOnly(
			                (string[])group.Value.Clone()));
			    }
			}
			
			MixedUnitGroups = new ReadOnlyDictionary<
			    (Dimension, Kind),
			    IReadOnlyList<string>>(groups);
        }
        
        public bool TryGetMixedUnits(
		    Dimension dimension,
		    Kind kind,
		    out IReadOnlyList<string> units)
		{
		    if (MixedUnitGroups.TryGetValue(
		        (dimension, kind), out var found))
		    {
		        units = found;
		        return true;
		    }
		
		    units = Array.Empty<string>();
		    return false;
		}
    }
}
