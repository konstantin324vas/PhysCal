using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Globalization;

namespace PhysLib
{
    public static class Phys
    {
		
		private static IReadOnlyDictionary<string, double>
			prefixes => UnitSystems.SI.Prefixes;

		private static IReadOnlyDictionary<string,
			(double coef, Dimension dimen, Kind ki)>
			unit => UnitSystems.SI.Units;
			
		private static readonly Regex MixedQuantityBoundary =
		    new Regex(
		        @"\s+(?=[+-]?(?:\d|[.,]\d))"
		        + @"|(?<=[\p{L}°])(?<![eE])"
		        + @"(?=[+-]?(?:\d|[.,]\d))",
		        RegexOptions.Compiled);
		        
		private static readonly Regex NumberPattern =
		    new Regex(
		        @"^[+-]?(?:\d+(?:[.,]\d+)?|[.,]\d+)(?:[eE][+-]?\d+)?",
		        RegexOptions.Compiled);
		
		private static readonly Regex PowerPattern =
		    new Regex(
		        @"^[+-]?\d+",
		        RegexOptions.Compiled);
		private const double MachineEpsilon =
			2.2204460492503131e-16;
		
        public static double GetMantissaExact(double n)
        {
            if (n == 0) return 0;
            string s = System.Math.Abs(n).ToString("E15", CultureInfo.InvariantCulture);
            string mantissaStr = s.Substring(0, s.IndexOf('E'));
            return double.Parse(mantissaStr, CultureInfo.InvariantCulture);
        }
        
        public static Quantity Sqrt(Quantity a)
		{
			if (a.dimension.IsEven &&
				a.val >=0)
			{
				double val = a.val;
				double koef = a.koef;

				if (koef == Math.PI)
				{
					val *= koef;
					koef = 1;
				}

				return new Quantity(
					Math.Sqrt(val),
					Math.Sqrt(koef),
					a.dimension.L / 2,
					a.dimension.M / 2,
					a.dimension.T / 2,
					a.dimension.I / 2,
					a.dimension.K / 2,
					a.dimension.N / 2,
					a.dimension.J / 2
				);
			}
			else
			{
				throw new ArgumentException(
					"Dimension exponents must be even!"
				);
			}
		}
        
        public static Quantity Procent(Quantity a, Quantity b)
        {
			
			if (b.val == 0 || b.koef == 0)
			{
				throw new DivideByZeroException();
			}
			
			if (a.dimension == b.dimension)
            {
                if (a.kind == b.kind)
                {
                    return new Quantity(a.val*a.koef/(b.val*b.koef)*100, 0.01, Quantity.NONEdim, Kind.None_kind);
                }
                else if (a.kind == Kind.Unknown)
                {
                    return new Quantity(a.val*a.koef/(b.val*b.koef)*100, 0.01, Quantity.NONEdim, Kind.None_kind);
                }
                else if (b.kind == Kind.Unknown)
                {
                    return new Quantity(a.val*a.koef/(b.val*b.koef)*100, 0.01, Quantity.NONEdim, Kind.None_kind);
                }
                else
                {
                    throw new ArgumentException("It is not possible to add quantities of different kind!");
                }
            }
            else
            {
                throw new ArgumentException("It is not possible to add quantities of different dimensions!");
            }
		}

		private static bool TryReadUnit(
		    string str,
		    UnitSystem system,
		    out string remaining,
		    out double coef,
		    out Dimension dimension,
		    out Kind kind)
		{
		    remaining = str;
		    coef = 1;
		    dimension = Quantity.NONEdim;
		    kind = Kind.None_kind;
		
		    int bestLength = 0;
		
		    foreach (var u in system.Units)
		    {
		        // Единица без приставки
		        if (str.StartsWith(u.Key, StringComparison.Ordinal)
		            && u.Key.Length >= bestLength)
		        {
		            bestLength = u.Key.Length;
		            coef = u.Value.coef;
		            dimension = u.Value.dimen;
		            kind = u.Value.ki;
		        }
		
		        // Проверка допустимости приставок
		        if (!system.AllowsPrefix(u.Key))
		            continue;
		
		        // Единица с приставкой
		        foreach (var p in system.Prefixes)
		        {
		            string fullName = p.Key + u.Key;
		
		            if (str.StartsWith(fullName, StringComparison.Ordinal)
		                && fullName.Length > bestLength)
		            {
		                bestLength = fullName.Length;
		                coef = p.Value * u.Value.coef;
		                dimension = u.Value.dimen;
		                kind = u.Value.ki;
		            }
		        }
		    }
		
		    if (bestLength == 0)
		        return false;
		
		    remaining = str.Substring(bestLength);
		    return true;
		}

        public static Quantity QuantityParse(string str)
		{
			return QuantityParse(str, UnitSystems.SI);
		}
		
		public static Quantity QuantityParse(
		    string str, UnitSystem system)
		{
		    ArgumentNullException.ThrowIfNull(system);
		    ArgumentNullException.ThrowIfNull(str);
		
		    str = str.Trim();
		
		    bool negative = str.StartsWith("-");
		
		    Quantity result = ParseSingleQuantity(
		        str, system, out string remaining);
		
		    if (remaining.Length == 0)
		        return result;
		
		    if (result.dimension == Quantity.NONEdim &&
			    result.kind != Kind.Rad &&
			    result.kind != Kind.Srad)
			{
			    throw new ArgumentException(
			        "Mixed quantity must have a dimension or an angular kind.");
			}
		
		    while (remaining.Length > 0)
		    {
		        string part = remaining.TrimStart();
		
		        // Наследование начального знака
		        if (negative &&
		            !part.StartsWith("+") &&
		            !part.StartsWith("-"))
		        {
		            part = "-" + part;
		        }
		
		        Quantity next = ParseSingleQuantity(
		            part, system, out remaining);
		
		        if (result.dimension != next.dimension)
		        {
		            throw new ArgumentException(
		                "Mixed quantity dimensions must match.");
		        }
		
		        if (result.kind != next.kind)
		        {
		            throw new ArgumentException(
		                "Mixed quantity kinds must match.");
		        }
		
		        result = result + next;
		    }
		
		    return result;
		}
		
		private static Quantity ParseSingleQuantity(
		    string str,
		    UnitSystem system,
		    out string remainder)
		{
			ArgumentNullException.ThrowIfNull(system);
            if (string.IsNullOrWhiteSpace(str)) throw new ArgumentException("Empty string");

            str = str.TrimStart();
			remainder = "";
            double val = 0.0;
            double coeff = 1.0;

            // 1. Число
			Match match = NumberPattern.Match(str);
			
			if (match.Success)
			{
			    val = double.Parse(
			        match.Value.Replace(',', '.'),
			        CultureInfo.InvariantCulture);
			
			    str = str.Substring(match.Length).TrimStart();
			
			    if (str == "%")
			    {
			        return new Quantity(val, 0.01);
			    }
			}
			else if (str.StartsWith("π"))
			{
			    val = 1;
			}
			else if (str.StartsWith("-π"))
			{
			    val = -1;
			    str = str.Substring(1).TrimStart();
			}
			else if (str.StartsWith("+π"))
			{
			    val = 1;
			    str = str.Substring(1).TrimStart();
			}
			else
			{
			    throw new ArgumentException(
			        "Parse error: number expected");
			}
			
			// 2. π в коэффициенте
			if (str.StartsWith("π"))
			{
			    coeff *= Math.PI;
			
			    // Удаляем π
			    str = str.Substring(1).TrimStart();
			
			    if (str.StartsWith("/"))
			    {
			        // Удаляем /
			        str = str.Substring(1).TrimStart();
			
			        match = Regex.Match(str, @"^\d+");
			
			        if (!match.Success)
			        {
			            throw new ArgumentException(
			                "Number expected after π/");
			        }
			
			        double divisor = double.Parse(
			            match.Value,
			            CultureInfo.InvariantCulture);
			
			        if (divisor == 0)
			            throw new DivideByZeroException();
			
			        val /= divisor;
			
			        str = str.Substring(match.Length).TrimStart();
			    }
			}

            Quantity tmp = new Quantity(val, coeff);
            bool denominator = false;
            
            while (str.Length > 0)
			{
				if (!TryReadUnit(
					str, system,
					out string remaining,
					out double unitCoef,
					out Dimension unitDim,
					out Kind unitKind))
				{
					throw new ArgumentException(
						$"Unknown unit: {str}");
				}

				str = remaining.TrimStart();

				int pow = 1;

				// Степень единицы измерения
				if (str.StartsWith("^"))
				{
					str = str.Substring(1).TrimStart();

					match = Regex.Match(str, @"^[+-]?\d+");

				if (!match.Success)
					throw new ArgumentException(
						"Power expected");

				pow = int.Parse(match.Value);
				str = str.Substring(match.Length).TrimStart();
				}

				Dimension finalDim = unitDim * pow;
				double finalCoef = Math.Pow(unitCoef, pow);

				if (pow != 1)
				{
				    if (finalDim == Quantity.NM ||
				        finalDim == Quantity.JK ||
				        finalDim == Quantity.naS ||
				        finalDim == Quantity.CD ||
				        finalDim == Quantity.CDnaM2)
				    {
				        unitKind = Kind.Unknown;
				    }
				    else
				    {
				        unitKind = Kind.None_kind;
				    }
				}

				Quantity q = new Quantity(
					1, finalCoef, finalDim, unitKind);

				if (denominator)
					tmp = tmp / q;
				else
					tmp = tmp * q;

				if (str.Length == 0)
					break;
				// Начало следующей смешанной величины
				if (NumberPattern.IsMatch(str))
				{
					remainder = str;
					return tmp;
				}
									
				switch (str[0])
				{
					case '*':
						str = str.Substring(1).TrimStart();
						break;

					case '/':
						str = str.Substring(1).TrimStart();
						denominator = true;
						break;

					default:
						throw new ArgumentException(
						$"Expected * or /, found: {str[0]}");
				}

				if (str.Length == 0)
					throw new ArgumentException("Unit expected");
			}
			return tmp;
        }
        
        private static bool CoeffEqual(double a, double b)
		{
			if (a == b)
				return true;

			return Math.Abs(a - b) <=
				Math.Max(Math.Abs(a), Math.Abs(b)) * 1e-12;
		}
		
		private static string FormatNumber(double value)
		{
			return value.ToString(
				"G17",
				CultureInfo.InvariantCulture);
		}
		
		private static string FormatDimension(Dimension d)
		{
			string[] symbols =
			{
				"m", "kg", "s", "A", "K", "mol", "cd"
			};

			int[] powers =
			{
				d.L, d.M, d.T, d.I, d.K, d.N, d.J
			};

			var numerator = new List<string>();
			var denominator = new List<string>();

			for (int i = 0; i < symbols.Length; i++)
			{
				int power = powers[i];

				if (power == 0)
					continue;

				if (power > 0)
				{
					numerator.Add(
						symbols[i] +
						(power == 1 ? "" : "^" + power));
				}
				else
				{
					denominator.Add(
						symbols[i] +
						(power == -1 ? "" : "^" + -(long)power));
				}
			}

			if (numerator.Count == 0)
			{
				var negative = new List<string>();

				for (int i = 0; i < symbols.Length; i++)
				{
					if (powers[i] < 0)
						negative.Add(symbols[i] + "^" + powers[i]);
				}

				return string.Join("*", negative);
			}

			string result = string.Join("*", numerator);

			if (denominator.Count > 0)
				result += "/" + string.Join("*", denominator);

			return result;
		}
		
		private static string FormatDimension(
		    Dimension dimension,
		    UnitSystem system,
		    out double coef)
		{
		    int[] powers =
		    {
		        dimension.L,
		        dimension.M,
		        dimension.T,
		        dimension.I,
		        dimension.K,
		        dimension.N,
		        dimension.J
		    };
		
		    List<string> numerator = new();
		    List<string> denominator = new();
		
		    coef = 1.0;
		
		    for (int i = 0; i < powers.Length; i++)
		    {
		        int power = powers[i];
		
		        if (power == 0)
		            continue;
		
		        string? symbol = system.BaseUnits[i];
		
		        if (symbol == null)
		        {
		            throw new InvalidOperationException(
		                $"Base unit {i} is not defined in {system.Name}");
		        }
		
		        var info = system.Units[symbol];
		
		        coef *= Math.Pow(info.coef, power);
		
		        int absPower = Math.Abs(power);
		
		        string part = absPower == 1
		            ? symbol
		            : symbol + "^" + absPower;
		
		        if (power > 0)
		            numerator.Add(part);
		        else
		            denominator.Add(part);
		    }
		
		    if (denominator.Count == 0)
		        return string.Join("*", numerator);
		
		    if (numerator.Count == 0)
		    {
		        return string.Join("*",
		            denominator.ConvertAll(part =>
		                part.Contains("^")
		                    ? part.Replace("^", "^-")
		                    : part + "^-1"));
		    }
		
		    return string.Join("*", numerator)
		        + "/"
		        + string.Join("*", denominator);
		}
		
		public static string FormatQuantity(Quantity q)
		{
		    return FormatQuantity(q, UnitSystems.SI);
		}
		
		public static string FormatQuantity(
		    Quantity q, UnitSystem system)
		{
		    ArgumentNullException.ThrowIfNull(system);

			string number = FormatNumber(q.val);

			// Безразмерные величины
			if (q.dimension == Quantity.NONEdim &&
				q.kind == Kind.None_kind)
			{
				if (CoeffEqual(q.koef, 1))
					return number;

				if (CoeffEqual(q.koef, Math.PI))
				{
				    if (q.val == 1)
				        return "π";
				
				    if (q.val == -1)
				        return "-π";
				
				    return FormatNumber(q.val) + "π";
				}

				if (CoeffEqual(q.koef, 0.01))
					return number + "%";

				return FormatNumber(q.val * q.koef);
			}

			// Поиск единицы без приставки
			foreach (var u in system.Units)
			{
				if (u.Value.dimen == q.dimension &&
					u.Value.ki == q.kind &&
					CoeffEqual(u.Value.coef, q.koef))
				{
					return number + " " + u.Key;
				}
			}

			// Поиск единицы с приставкой
			foreach (var u in system.Units)
			{
				if (!system.AllowsPrefix(u.Key))
					continue;
				if (u.Value.dimen != q.dimension ||
					u.Value.ki != q.kind)
					continue;

				// Не используем приставки для этих единиц
				if (u.Key == "kg" ||
					u.Key == "tn" ||
					u.Key == "min" ||
					u.Key == "h" ||
					u.Key == "°" ||
					u.Key == "′" ||
					u.Key == "″")
					continue;

				foreach (var p in system.Prefixes)
				{
					double coef = u.Value.coef * p.Value;

					if (CoeffEqual(coef, q.koef))
						return number + " " + p.Key + u.Key;
				}
			}
			
			if (!ReferenceEquals(system, UnitSystems.SI))
			{
			    foreach (var item in system.Units)
			    {
			        var info = item.Value;
			
			        if (info.dimen == q.dimension &&
			            info.ki == q.kind)
			        {
			            double value = q.val * q.koef / info.coef;
			
			            return FormatNumber(value) + " " + item.Key;
			        }
			    }
			}
			
			// Поиск степеней единиц длины
			if (ReferenceEquals(system, UnitSystems.SI))
			{
				foreach (int power in new[] { 2, 3, -1, -2, -3 })
				{
					if (q.dimension != Quantity.M * power ||
						q.kind != Kind.None_kind)
						continue;
	
					if (CoeffEqual(q.koef, 1))
						return number + " m^" + power;
	
					foreach (var p in system.Prefixes)
					{
						double coef = Math.Pow(p.Value, power);
	
						if (CoeffEqual(coef, q.koef))
						{
							return number + " " +
								p.Key + "m^" + power;
						}
					}
				}
			}

			// Переход к единицам с коэффициентом 1
			number = FormatNumber(q.val * q.koef);

			foreach (var u in system.Units)
			{
				if (u.Value.dimen == q.dimension &&
					u.Value.ki == q.kind &&
					CoeffEqual(u.Value.coef, 1))
				{
					return number + " " + u.Key;
				}
			}

			if (!ReferenceEquals(system, UnitSystems.SI))
			{
			    string symbol = FormatDimension(
			        q.dimension,
			        system,
			        out double baseCoef);
			
			    double value = q.val * q.koef / baseCoef;
			
			    return FormatNumber(value) + " " + symbol;
			}
			// Произвольная размерность
			string dimension = FormatDimension(q.dimension);

			if (dimension.Length == 0)
				return number;

			return number + " " + dimension;
		}
		
		private static string FormatMixedNumber(
		    double value, double tolerance)
		{
		    for (int precision = 1; precision <= 17; precision++)
		    {
		        string text = value.ToString(
		            "G" + precision,
		            CultureInfo.InvariantCulture);
		
		        double rounded = double.Parse(
		            text,
		            CultureInfo.InvariantCulture);
		
		        if (Math.Abs(value - rounded) <= tolerance)
				    return rounded.ToString(
				        "G", CultureInfo.InvariantCulture);
		    }
		
		    return FormatNumber(value);
		}
		
		public static string FormatMixedQuantity(
		    Quantity q,
		    UnitSystem system,
		    params string[] units)
		{
		    ArgumentNullException.ThrowIfNull(system);
		    ArgumentNullException.ThrowIfNull(units);
		
		    if (units.Length == 0)
			{
				if (system.TryGetMixedUnits(
					q.dimension,
					q.kind,
					out var preferredUnits))
				{
					units = new string[preferredUnits.Count];

					for (int i = 0; i < preferredUnits.Count; i++)
						units[i] = preferredUnits[i];
				}
				else
				{
					return FormatQuantity(q, system);
				}
			}
		
		    var parsedUnits =
		        new List<(string symbol, double coef)>();
		
		    foreach (string symbol in units)
		    {
		        Quantity u = ParseSingleQuantity(
		            "1 " + symbol,
		            system,
		            out string remaining);
		
		        if (remaining.Length != 0)
		            throw new ArgumentException(
		                "Single unit expected.");
		
		        if (q.dimension != u.dimension)
		            throw new ArgumentException(
		                "Unit dimensions must match.");
		
		        if (q.kind != u.kind)
		            throw new ArgumentException(
		                "Unit kinds must match.");
		
		        double coef = u.val * u.koef;
		
		        if (!double.IsFinite(coef) || coef <= 0)
		            throw new ArgumentException(
		                "Invalid unit coefficient.");
		
		        parsedUnits.Add((symbol, coef));
		    }
		
		    // Сортировка от старших единиц к младшим
		    parsedUnits.Sort(
		        (a, b) => b.coef.CompareTo(a.coef));
		
		    double value = q.val * q.koef;
		
		    if (!double.IsFinite(value))
		        throw new ArgumentException(
		            "Quantity must be finite.");
		
		    bool negative = value < 0;
		    double rest = Math.Abs(value);
		    double tolerance = rest * (4 * MachineEpsilon);
		
		    var parts = new List<string>();
		
		    for (int i = 0; i < parsedUnits.Count; i++)
			{
			    var u = parsedUnits[i];
			
			    bool last = i == parsedUnits.Count - 1;
			
			    double ratio = rest / u.coef;
			    double count;
			
			    if (last)
			    {
			        count = ratio;
			    }
			    else
			    {
			        double nearest = Math.Round(ratio);
			
			        // Защита от погрешности перед Math.Floor()
			        if (nearest > 0 &&
			            Math.Abs(rest - nearest * u.coef)
			                <= tolerance)
			        {
			            count = nearest;
			        }
			        else
			        {
			            count = Math.Floor(ratio);
			        }
			
			        rest -= count * u.coef;
			
			        // Устранение ложного остатка
			        if (count != 0 &&
			            Math.Abs(rest) <= tolerance)
			        {
			            rest = 0;
			        }
			    }
			
			    if (count != 0)
			    {
			        string text = last
			            ? FormatMixedNumber(
			                count, tolerance / u.coef)
			            : FormatNumber(count);
			
			        parts.Add(text + " " + u.symbol);
			    }
			}
		
		    if (parts.Count == 0)
		        return "0 " + parsedUnits[^1].symbol;
		
		    return (negative ? "-" : "") +
		        string.Join(" ", parts);
		}
    }
}
