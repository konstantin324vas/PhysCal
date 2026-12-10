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
			out string remaining,
			out double coef,
			out Dimension dimension,
			out Kind kind)
		{
			remaining = str;
			coef = 1;
			dimension = null;
			kind = Kind.None_kind;

			int bestLength = 0;

			foreach (var u in unit)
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

				// Единица с приставкой
				foreach (var p in prefixes)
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
            if (string.IsNullOrWhiteSpace(str)) throw new ArgumentException("Empty string");

            str = str.Replace(" ", "");
            double val = 0.0;
            double coeff = 1.0;

            // 1. Число
            Match match = Regex.Match(str,
				@"^[+-]?(?:\d+(?:[.,]\d+)?|[.,]\d+)(?:[eE][+-]?\d+)?");
            if (match.Success)
            {
                val = double.Parse(
					match.Value.Replace(',', '.'),
					CultureInfo.InvariantCulture);
                str = str.Remove(0, match.Length);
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
				str = str.Remove(0, 1);
			}
			else if (str.StartsWith("+π"))
			{
				val = 1;
				str = str.Remove(0, 1);
			}
            else
            {
                throw new ArgumentException("Parse error: number expected");
            }

            // 2. π в коэффициенте
            if (str.StartsWith("π"))
            {
                coeff *= Math.PI;
                str = str.Remove(0, 1);
                if (str.StartsWith("/"))
				{
					str = str.Remove(0, 1);
		
					match = Regex.Match(str, @"^\d+");
		
					if (!match.Success)
						throw new ArgumentException(
						"Number expected after π/");
		
					double divisor = double.Parse(
					match.Value, CultureInfo.InvariantCulture);
		
					if (divisor == 0)
						throw new DivideByZeroException();
		
					val /= divisor;
					str = str.Remove(0, match.Length);
				}
            }
            Quantity tmp = new Quantity(val, coeff);
            bool denominator = false;
            var sortedUnits = new List<string>(unit.Keys);
            sortedUnits.Sort((a, b) => b.Length.CompareTo(a.Length));
            while (str.Length > 0)
			{
				if (!TryReadUnit(
					str,
					out string remaining,
					out double unitCoef,
					out Dimension unitDim,
					out Kind unitKind))
				{
					throw new ArgumentException(
						$"Unknown unit: {str}");
				}

				str = remaining;

				int pow = 1;

				// Степень единицы измерения
				if (str.StartsWith("^"))
				{
					str = str.Substring(1);

					match = Regex.Match(str, @"^[+-]?\d+");

				if (!match.Success)
					throw new ArgumentException(
						"Power expected");

				pow = int.Parse(match.Value);
				str = str.Substring(match.Length);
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

				switch (str[0])
				{
					case '*':
						str = str.Substring(1);
						break;

					case '/':
						str = str.Substring(1);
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
		
		public static string FormatQuantity(Quantity q)
		{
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
			foreach (var u in unit)
			{
				if (u.Value.dimen == q.dimension &&
					u.Value.ki == q.kind &&
					CoeffEqual(u.Value.coef, q.koef))
				{
					return number + " " + u.Key;
				}
			}

			// Поиск единицы с приставкой
			foreach (var u in unit)
			{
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

				foreach (var p in prefixes)
				{
					double coef = u.Value.coef * p.Value;

					if (CoeffEqual(coef, q.koef))
						return number + " " + p.Key + u.Key;
				}
			}

			// Поиск степеней единиц длины
			foreach (int power in new[] { 2, 3, -1, -2, -3 })
			{
				if (q.dimension != Quantity.M * power ||
					q.kind != Kind.None_kind)
					continue;

				if (CoeffEqual(q.koef, 1))
					return number + " m^" + power;

				foreach (var p in prefixes)
				{
					double coef = Math.Pow(p.Value, power);

					if (CoeffEqual(coef, q.koef))
					{
						return number + " " +
							p.Key + "m^" + power;
					}
				}
			}

			// Переход к единицам с коэффициентом 1
			number = FormatNumber(q.val * q.koef);

			foreach (var u in unit)
			{
				if (u.Value.dimen == q.dimension &&
					u.Value.ki == q.kind &&
					CoeffEqual(u.Value.coef, 1))
				{
					return number + " " + u.Key;
				}
			}

			// Произвольная размерность
			string dimension = FormatDimension(q.dimension);

			if (dimension.Length == 0)
				return number;

			return number + " " + dimension;
		}
    }
}
