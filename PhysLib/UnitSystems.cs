using System;
using System.Collections.Generic;

namespace PhysLib
{
    public static class UnitSystems
    {
        private static double GameCoherentCoefficient(Dimension d)
		{
		    return Math.Pow(2.0, d.L)
		         * Math.Pow(0.5, d.M)
		         * Math.Pow(1.0, d.T)
		         * Math.Pow(1.0, d.I)
		         * Math.Pow(1.0, d.K)
		         * Math.Pow(1.953125, d.N)
		         * Math.Pow(1.0, d.J);
		}
		
		private static (double coef, Dimension dimen, Kind ki)
			GameCoherentUnit(
				Dimension dimension,
				Kind kind = Kind.None_kind)
		{
			return (
				GameCoherentCoefficient(dimension),
				dimension,
				kind
			);
		}
		
		private static Dictionary<string, double>
		    CreateGamePrefixes()
		{
		    var prefixes =
		        new Dictionary<string, double>(
		            StringComparer.Ordinal);
		
		    double lengthCoef = gameUnits["toise"].coef;
		    double massCoef = gameUnits["livre"].coef;
		
		    foreach (var unit in gameUnits)
		    {
		        string symbol = unit.Key;
		        var info = unit.Value;
		
		        if (info.ki != Kind.None_kind)
		            continue;
		
		        if (info.dimen == Quantity.M &&
		            symbol != "toise")
		        {
		            prefixes.Add(
		                symbol,
		                info.coef / lengthCoef);
		        }
		
		        else if (info.dimen == Quantity.Mass &&
		                 symbol != "livre")
		        {
		            prefixes.Add(
		                symbol,
		                info.coef / massCoef);
		        }
		    }
		
		    return prefixes;
		}
        
        private static readonly Dictionary<string, double> prefixes =
			new Dictionary<string, double>
		{
			{"Q", 1e30},
			{"R", 1e27},
			{"Y", 1e24},
			{"Z", 1e21},
			{"E", 1e18},
			{"P", 1e15},
			{"T", 1e12},
			{"G", 1e9},
			{"M", 1e6},
			{"k", 1e3},
			{"h", 1e2},
			{"da", 1e1},
			{"d", 1e-1},
			{"c", 1e-2},
			{"m", 1e-3},
			{"μ", 1e-6},
			{"µ", 1e-6},
			{"u", 1e-6},
			{"n", 1e-9},
			{"p", 1e-12},
			{"f", 1e-15},
			{"a", 1e-18},
			{"z", 1e-21},
			{"y", 1e-24},
			{"r", 1e-27},
			{"q", 1e-30}
		};
        
        // Словарь единиц. Ссылаемся на статические поля Quantity, чтобы размерность
        // в точности совпадала с той, которую ожидает ToString().
        
        private static readonly Dictionary<string, (double coef, Dimension dimen, Kind ki)> unit = 
            new Dictionary<string, (double, Dimension, Kind)>
        {
            // Электричество и магнетизм
            {"A/m", (1, Quantity.Magnetization, Kind.None_kind)},
            {"H/m", (1, Quantity.MagneticConst, Kind.None_kind)},
            {"H", (1, Quantity.Inductance, Kind.None_kind)},
            {"Wb", (1, Quantity.MagneticFlux, Kind.None_kind)},
            {"T", (1, Quantity.Induction, Kind.None_kind)},
            {"q/m^2", (1, Quantity.KlnaM2, Kind.None_kind)},
            {"F/m", (1, Quantity.ElectricConst, Kind.None_kind)},
            {"F", (1, Quantity.Capacity, Kind.None_kind)},
            {"V/m", (1, Quantity.Strength, Kind.None_kind)},
            {"Ω*m", (1, Quantity.Resistivity, Kind.None_kind)},
            {"S", (1, Quantity.Conductivity, Kind.None_kind)},
            {"Ω", (1, Quantity.Resistanse, Kind.None_kind)},
            {"V", (1, Quantity.Voltage, Kind.None_kind)},
            {"C", (1, Quantity.Charge, Kind.None_kind)},
            {"A", (1, Quantity.ElectricCurrent, Kind.None_kind)},
            
            // Термодинамика
            {"J/kg", (1, Quantity.J_kg, Kind.None_kind)},
            {"J/K*mol", (1, Quantity.Molar_hc, Kind.None_kind)},
            {"J/kg*K", (1, Quantity.HC_KG, Kind.None_kind)},
            {"J/K", (1, Quantity.JK, Kind.Unknown)},
            {"K", (1, Quantity.Temperature, Kind.None_kind)},
            
            // Механика
            {"Pa", (1, Quantity.Pressure, Kind.None_kind)},
            {"W", (1, Quantity.Power, Kind.None_kind)},
            {"N/m", (1, Quantity.Stiffness, Kind.None_kind)},
            {"N*m", (1, Quantity.NM, Kind.N_m)},
            {"J", (1, Quantity.NM, Kind.Work)},
            {"N", (1, Quantity.Worse, Kind.None_kind)},
            {"m*kg/s", (1, Quantity.Impulse, Kind.None_kind)},
            {"kg/mol", (1, Quantity.Molar_mass, Kind.None_kind)},
            {"g/mol", (0.001, Quantity.Molar_mass, Kind.None_kind)},
            
            // Количество вещества и масса
            {"mol", (1, new Dimension(0,0,0,0,0,1,0), Kind.None_kind)},
            {"kg", (1, Quantity.Mass, Kind.None_kind)},
            {"tn", (1000, Quantity.Mass, Kind.None_kind)},
            {"g", (0.001, Quantity.Mass, Kind.None_kind)},
            
            // Время
            {"h", (3600, Quantity.Sec, Kind.None_kind)},
            {"min", (60, Quantity.Sec, Kind.None_kind)},
            {"s", (1, Quantity.Sec, Kind.None_kind)},
            
            // Свет и радиоактивность
            {"Hz", (1, Quantity.naS, Kind.Gz)},
            {"Bq", (1, Quantity.naS, Kind.Bq)},
            {"cd/m^2", (1, Quantity.CDnaM2, Kind.Cd_m2)},
            {"lx", (1, Quantity.CDnaM2, Kind.Lx)},
            {"lm", (1, Quantity.CD, Kind.Lm)},
            {"cd", (1, Quantity.CD, Kind.Cd)},
            {"rad/s", (1, Quantity.naS, Kind.Rad_S)},
            
            // Геометрия и углы
            //{"m^3", (1, Quantity.M3, Kind.None_kind)},
            //{"m^2", (1, Quantity.M2, Kind.None_kind)},
            {"m", (1, Quantity.M, Kind.None_kind)},
            {"rad", (1, Quantity.NONEdim, Kind.Rad)},
            {"srad", (1, Quantity.NONEdim, Kind.Srad)},
            {"sr", (1.0, Quantity.NONEdim, Kind.Srad)},
            {"°", (Math.PI / 180, Quantity.NONEdim, Kind.Rad)},
            {"′", (Math.PI / 180 / 60, Quantity.NONEdim, Kind.Rad)},
            {"″", (Math.PI / 180 / 3600, Quantity.NONEdim, Kind.Rad)}
        };
        
        private static readonly Dictionary<
		    (Dimension, Kind), string[]> siMixedGroups =
		    new()
		    {
		        [(Quantity.M, Kind.None_kind)] =
		            new[] { "km", "m", "cm", "mm" },
		
		        [(Quantity.Mass, Kind.None_kind)] =
		            new[] { "tn", "kg", "g", "mg" },
		
		        [(Quantity.Sec, Kind.None_kind)] =
		            new[] { "h", "min", "s", "ms" },
		
		        [(Quantity.M2, Kind.None_kind)] =
		            new[] { "km^2", "m^2", "cm^2", "mm^2" },
		
		        [(Quantity.M3, Kind.None_kind)] =
		            new[] { "m^3", "dm^3", "cm^3", "mm^3" }
		    };
		    
		private static readonly Dictionary<
		    string, (double coef, Dimension dimen, Kind ki)>
		    gameUnits = new()
		{
		    // Length
		    ["toise"] = (2.0, Quantity.M, Kind.None_kind),
		
		    ["point"] = (1.0 / 2592, Quantity.M, Kind.None_kind),
		    ["ligne"] = (1.0 / 432, Quantity.M, Kind.None_kind),
		    ["pouce"] = (1.0 / 36, Quantity.M, Kind.None_kind),
		    ["hand"] = (1.0 / 9, Quantity.M, Kind.None_kind),
		    ["ling"] = (0.24, Quantity.M, Kind.None_kind),
		    ["pied"] = (1.0 / 3, Quantity.M, Kind.None_kind),
		    ["yard"] = (1.0, Quantity.M, Kind.None_kind),
		    ["aune"] = (1.25, Quantity.M, Kind.None_kind),
		
		    ["perche"] = (6.0, Quantity.M, Kind.None_kind),
		    ["chain"] = (24.0, Quantity.M, Kind.None_kind),
		    ["fur"] = (60.0, Quantity.M, Kind.None_kind),
		    ["cable"] = (221.0, Quantity.M, Kind.None_kind),
		    ["furlong"] = (240.0, Quantity.M, Kind.None_kind),
		    ["mile"] = (1920.0, Quantity.M, Kind.None_kind),
		    ["nautical_mile"] = (2210.0, Quantity.M, Kind.None_kind),
		    ["pectdec"] = (3000.0, Quantity.M, Kind.None_kind),
		    ["lieue"] = (5760.0, Quantity.M, Kind.None_kind),
		    
		    // Mass
			["livre"] = (0.5, Quantity.Mass, Kind.None_kind),

			["grain"] = (1.0 / 18432, Quantity.Mass, Kind.None_kind),
			["dram"] = (1.0 / 512, Quantity.Mass, Kind.None_kind),
			["gros"] = (1.0 / 256, Quantity.Mass, Kind.None_kind),
			["once"] = (1.0 / 32, Quantity.Mass, Kind.None_kind),
			["pecta"] = (0.1, Quantity.Mass, Kind.None_kind),

			["quartern"] = (2.0, Quantity.Mass, Kind.None_kind),
			["clove"] = (4.0, Quantity.Mass, Kind.None_kind),
			["stone"] = (8.0, Quantity.Mass, Kind.None_kind),
			["tod"] = (16.0, Quantity.Mass, Kind.None_kind),
			["cental"] = (50.0, Quantity.Mass, Kind.None_kind),
			["quintal"] = (64.0, Quantity.Mass, Kind.None_kind),
			["tonne"] = (1280.0, Quantity.Mass, Kind.None_kind),
			["chaldron"] = (2688.0, Quantity.Mass, Kind.None_kind),
			["keel"] = (21504.0, Quantity.Mass, Kind.None_kind),
			
			// Time
			["instant"] = (1.0 / 60, Quantity.Sec, Kind.None_kind),
			["goutte"] = (1.0, Quantity.Sec, Kind.None_kind),
			["coupe"] = (60.0, Quantity.Sec, Kind.None_kind),
			["cruche"] = (3600.0, Quantity.Sec, Kind.None_kind),
			["jour"] = (86400.0, Quantity.Sec, Kind.None_kind),
			
			// Volume
			["boisseau"] = (0.8, Quantity.M3, Kind.None_kind),
			["butt"] = (0.4, Quantity.M3, Kind.None_kind),
			["hogshead"] = (0.2, Quantity.M3, Kind.None_kind),
			["barrel"] = (0.128, Quantity.M3, Kind.None_kind),
			["firkin"] = (0.032, Quantity.M3, Kind.None_kind),
			["gallon"] = (0.004, Quantity.M3, Kind.None_kind),
			["quart"] = (0.001, Quantity.M3, Kind.None_kind),
			["pint"] = (0.0005, Quantity.M3, Kind.None_kind),
			["half"] = (0.00025, Quantity.M3, Kind.None_kind),
			["gill"] = (0.000125, Quantity.M3, Kind.None_kind),
			["huit"] = (0.0000625, Quantity.M3, Kind.None_kind),
			["fluid_once"] = (0.00003125, Quantity.M3, Kind.None_kind),
			// Small volume units
			["fluid_gros"] = (
			    0.00003125 / 8,
			    Quantity.M3,
			    Kind.None_kind),
			
			["fluid_dram"] = (
			    0.00003125 / 16,
			    Quantity.M3,
			    Kind.None_kind),
			
			["fluid_grain"] = (
			    0.00003125 / 576,
			    Quantity.M3,
			    Kind.None_kind),
			
			// Electricity

			["albert"] = GameCoherentUnit(Quantity.ElectricCurrent),
			["a"] = GameCoherentUnit(Quantity.ElectricCurrent),

			["kason"] = GameCoherentUnit(Quantity.Charge),
			["k"] = GameCoherentUnit(Quantity.Charge),

			["lard"] = GameCoherentUnit(Quantity.Voltage),
			["L"] = GameCoherentUnit(Quantity.Voltage),

			["morr"] = GameCoherentUnit(Quantity.Resistanse),
			["m"] = GameCoherentUnit(Quantity.Resistanse),

			["nimif"] = GameCoherentUnit(Quantity.Capacity),
			["n"] = GameCoherentUnit(Quantity.Capacity),

			["avenc"] = GameCoherentUnit(Quantity.Conductivity),
			["ab"] = GameCoherentUnit(Quantity.Conductivity),

			// Magnetism

			["odolo"] = GameCoherentUnit(Quantity.MagneticFlux),
			["o"] = GameCoherentUnit(Quantity.MagneticFlux),

			["ragna"] = GameCoherentUnit(Quantity.Induction),
			["r"] = GameCoherentUnit(Quantity.Induction),

			["lesti"] = GameCoherentUnit(Quantity.Inductance),
			["ls"] = GameCoherentUnit(Quantity.Inductance),
			
			// Thermodynamics

			// Temperature
			["brigitte"] = GameCoherentUnit(Quantity.Temperature),
			["b"] = GameCoherentUnit(Quantity.Temperature),
			
			// Amount of substance
			["cels"] = GameCoherentUnit(Quantity.Mol),
			["c"] = GameCoherentUnit(Quantity.Mol),
			
			// Mechanics

			// Frequency
			["gisl"] = GameCoherentUnit(Quantity.naS, Kind.Gz),
			["hl"] = GameCoherentUnit(Quantity.naS, Kind.Gz),
			
			// Force
			["darion"] = GameCoherentUnit(Quantity.Worse),
			["d"] = GameCoherentUnit(Quantity.Worse),
			
			// Energy
			["triel"] = GameCoherentUnit(Quantity.NM, Kind.Work),
			["tr"] = GameCoherentUnit(Quantity.NM, Kind.Work),
			
			// Power
			["zidd"] = GameCoherentUnit(Quantity.Power),
			["s"] = GameCoherentUnit(Quantity.Power),
			
			// Pressure
			["imal"] = GameCoherentUnit(Quantity.Pressure),
			["im"] = GameCoherentUnit(Quantity.Pressure),
			
			// Photometry

			// Luminous intensity
			["cera"] = GameCoherentUnit(Quantity.CD, Kind.Cd),
			["ce"] = GameCoherentUnit(Quantity.CD, Kind.Cd),

			// Luminous flux
			["luma"] = GameCoherentUnit(Quantity.CD, Kind.Lm),
			["lm"] = GameCoherentUnit(Quantity.CD, Kind.Lm),

			// Illuminance
			["luxar"] = GameCoherentUnit(Quantity.CDnaM2, Kind.Lx),
			["lx"] = GameCoherentUnit(Quantity.CDnaM2, Kind.Lx),

			// Luminance
			["nitor"] = GameCoherentUnit(Quantity.CDnaM2, Kind.Cd_m2),
			["nt"] = GameCoherentUnit(Quantity.CDnaM2, Kind.Cd_m2),
			
			// Angles
			["radian"] = GameCoherentUnit(Quantity.NONEdim, Kind.Rad),
			["rad"] = GameCoherentUnit(Quantity.NONEdim, Kind.Rad),

			["steradian"] = GameCoherentUnit(Quantity.NONEdim, Kind.Srad),
			["sr"] = GameCoherentUnit(Quantity.NONEdim, Kind.Srad),
			["rad/goutte"] = GameCoherentUnit(
				Quantity.naS, Kind.Rad_S),

			// Radioactivity
			["becquerel"] = GameCoherentUnit(Quantity.naS, Kind.Bq),
			["Bq"] = GameCoherentUnit(Quantity.naS, Kind.Bq),
					};
		
		private static readonly Dictionary<
			(Dimension, Kind), string[]> gameMixedGroups =
			new()
			{
				[(Quantity.M, Kind.None_kind)] =
					new[]
					{
						"lieue",
						"mile",
						"furlong",
						"chain",
						"perche",
						"toise",
						"pied",
						"pouce",
						"ligne",
						"point"
					},
				[(Quantity.Mass, Kind.None_kind)] =
					new[]
					{
						"tonne",
						"quintal",
						"tod",
						"stone",
						"clove",
						"quartern",
						"livre",
						"once",
						"gros",
						"dram",
						"grain"
					},
				[(Quantity.Sec, Kind.None_kind)] =
					new[]
					{
						"jour",
						"cruche",
						"coupe",
						"goutte",
						"instant"
					},
				[(Quantity.M2, Kind.None_kind)] =
					new[]
					{
						"lieue^2",
						"mile^2",
						"furlong^2",
						"chain^2",
						"perche^2",
						"toise^2",
						"pied^2",
						"pouce^2",
						"ligne^2",
						"point^2"
					},
					
				[(Quantity.M3, Kind.None_kind)] =
				    new[]
				    {
				        "toise^3",
				        "boisseau",
				        "butt",
				        "hogshead",
				        "gallon",
				        "quart",
				        "pint",
				        "half",
				        "gill",
				        "huit",
				        "fluid_once",
				        "fluid_gros",
				        "fluid_dram",
				        "fluid_grain"
				    },
			};
			
		private static readonly Dictionary<string, double>
			gamePrefixes = CreateGamePrefixes();
			
		private static readonly string[] gamePrefixableUnits =
		{
		    // Electricity
		    "albert", "a",
		    "kason", "k",
		    "lard", "L",
		    "morr", "m",
		    "nimif", "n",
		    "avenc", "ab",
		    "odolo", "o",
		    "ragna", "r",
		    "lesti", "ls",
		
		    // Thermodynamics
		    "brigitte", "b",
		    "cels", "c",
		
		    // Mechanics
		    "gisl", "hl",
		    "darion", "d",
		    "triel", "tr",
		    "zidd", "s",
		    "imal", "im",
		
		    // Photometry
		    "cera", "ce",
		    "luma", "lm",
		    "luxar", "lx",
		    "nitor", "nt",
		
		    // Special units
		    "becquerel", "Bq",
		    "radian", "rad",
		    "steradian", "sr",
		};
		
		private static readonly string[] gameMassMixedPrefixes =
		{
		    "tonne",
		    "quintal",
		    "tod",
		    "stone",
		    "clove",
		    "quartern",
		    "",
		    "once",
		    "gros",
		    "dram",
		    "grain"
		};
		
		private static readonly string[] gameLinearMixedPrefixes =
		{
		    "lieue",
		    "mile",
		    "furlong",
		    "chain",
		    "perche",
		    "",
		    "pied",
		    "pouce",
		    "ligne",
		    "point"
		};
		
		private static readonly HashSet<string> gameLinearUnits =
		    new(StringComparer.Ordinal)
		{
		    "gisl", "hl",
		    "ragna", "r",
		    "cera", "ce",
		    "luma", "lm",
		    "luxar", "lx",
		    "nitor", "nt",
		    "radian", "rad",
		    "steradian", "sr",
		    "becquerel", "Bq"
		};
		
		
		
		private static string[] CreateGameMixedChain(
		    string unit)
		{
		    string[] prefixes =
		        gameLinearUnits.Contains(unit)
		        ? gameLinearMixedPrefixes
		        : gameMassMixedPrefixes;
		
		    string[] chain = new string[prefixes.Length];
		
		    for (int i = 0; i < chain.Length; i++)
		    {
		        chain[i] = prefixes[i] + unit;
		    }
		
		    return chain;
		}
		
		private static Dictionary<(Dimension, Kind), string[]>
		    CreateGameMixedGroups()
		{
		    var groups =
		        new Dictionary<(Dimension, Kind), string[]>(
		            gameMixedGroups);
		
		    foreach (string symbol in gamePrefixableUnits)
		    {
		        var info = gameUnits[symbol];
		
		        var key = (info.dimen, info.ki);
		
		        // Не заменяем уже существующие цепочки.
		        if (groups.ContainsKey(key))
		            continue;
		
		        groups.Add(
		            key,
		            CreateGameMixedChain(symbol));
		    }
		
		    return groups;
		}
			
		
		
		public static UnitSystem Game { get; } =
		    new UnitSystem(
		        "Game",
		        gameUnits,
		        gamePrefixes,
		
		        baseUnits: new string?[]
		        {
		            "toise",
		            "livre",
		            "goutte",
		            "albert",
		            "brigitte",
		            "cels",
		            "cera"
		        },
		
		        prefixableUnits: gamePrefixableUnits,
		
		        mixedUnitGroups: CreateGameMixedGroups()
		    );

        public static UnitSystem SI { get; } =
		    new UnitSystem(
		        "SI",
		        unit,
		        prefixes,
		        new string?[]
		        {
		            "m",
		            "kg",
		            "s",
		            "A",
		            "K",
		            "mol",
		            "cd"
		        },
		        mixedUnitGroups: siMixedGroups );
    }
}
