using System;

namespace PhysLib
{
	public class Quantity
    {
        private double _val;
        private double _koef;
        private Dimension _dimension;
        private Kind _kind;

        public static readonly Dimension NM = new Dimension(2, 1, -2, 0, 0, 0, 0);
        public static readonly Dimension CD = new Dimension(0, 0, 0, 0, 0, 0, 1);
        public static readonly Dimension CDnaM2 = new Dimension(-2, 0, 0, 0, 0, 0, 1);
        public static readonly Dimension naS = new Dimension(0, 0, -1, 0, 0, 0, 0);
        public static readonly Dimension JK = new Dimension(2, 1, -2, 0, -1, 0, 0);
        public static readonly Dimension NONEdim = new Dimension(0, 0, 0, 0, 0, 0, 0);

        public static readonly Dimension M = new Dimension(1, 0, 0, 0, 0, 0, 0);
        public static readonly Dimension M2 = new Dimension(2, 0, 0, 0, 0, 0, 0);
        public static readonly Dimension M3 = new Dimension(3, 0, 0, 0, 0, 0, 0);
        public static readonly Dimension M_ = new Dimension(-1, 0, 0, 0, 0, 0, 0);
        public static readonly Dimension M_2 = new Dimension(-2, 0, 0, 0, 0, 0, 0);
        public static readonly Dimension M_3 = new Dimension(-3, 0, 0, 0, 0, 0, 0);

        public static readonly Dimension Sec = new Dimension(0, 0, 1, 0, 0, 0, 0);

        public static readonly Dimension Speed = new Dimension(1, 0, -1, 0, 0, 0, 0);
        public static readonly Dimension Acceleration = new Dimension(1, 0, -2, 0, 0, 0, 0);
        public static readonly Dimension Mol =
			new Dimension(0, 0, 0, 0, 0, 1, 0);

        public static readonly Dimension Mass = new Dimension(0, 1, 0, 0, 0, 0, 0);
        public static readonly Dimension Density = new Dimension(-3, 1, 0, 0, 0, 0, 0);
        public static readonly Dimension Molar_mass = new Dimension(0, 1, 0, 0, 0, -1, 0);
        public static readonly Dimension Impulse = new Dimension(1, 1, -1, 0, 0, 0, 0);

        public static readonly Dimension Worse = new Dimension(1, 1, -2, 0, 0, 0, 0);
        public static readonly Dimension Stiffness = new Dimension(0, 1, -2, 0, 0, 0, 0);

        public static readonly Dimension Power = new Dimension(2, 1, -3, 0, 0, 0, 0);

        public static readonly Dimension Pressure = new Dimension(-1, 1, -2, 0, 0, 0, 0);

        public static readonly Dimension Temperature = new Dimension(0, 0, 0, 0, 1, 0, 0);
        public static readonly Dimension HC_KG = new Dimension(2, 0, -2, 0, -1, 0, 0);
        public static readonly Dimension Molar_hc = new Dimension(2, 1, -2, 0, -1, -1, 0);
        public static readonly Dimension J_kg = new Dimension(2, 0, -2, 0, 0, 0, 0);

        public static readonly Dimension ElectricCurrent = new Dimension(0, 0, 0, 1, 0, 0, 0);
        public static readonly Dimension Charge = new Dimension(0, 0, 1, 1, 0, 0, 0);
        public static readonly Dimension Voltage = new Dimension(2, 1, -3, -1, 0, 0, 0);
        public static readonly Dimension Resistanse = new Dimension(2, 1, -3, -2, 0, 0, 0);
        public static readonly Dimension Conductivity = new Dimension(-2, -1, 3, 2, 0, 0, 0);
        public static readonly Dimension Resistivity = new Dimension(3, 1, -3, -2, 0, 0, 0);

        public static readonly Dimension Strength = new Dimension(1, 1, -3, -1, 0, 0, 0);
        public static readonly Dimension Capacity = new Dimension(-2, -1, 4, 2, 0, 0, 0);
        public static readonly Dimension ElectricConst = new Dimension(-3, -1, 4, 2, 0, 0, 0);
        public  static readonly Dimension KlnaM2 = new Dimension(-2, 0, 1, 1, 0, 0, 0);

        public static readonly Dimension Induction = new Dimension(0, 1, -2, -1, 0, 0, 0);
        public static readonly Dimension MagneticFlux = new Dimension(2, 1, -2, -1, 0, 0, 0);
        public static readonly Dimension Inductance = new Dimension(2, 1, -2, -2, 0, 0, 0);
        public static readonly Dimension MagneticConst = new Dimension(1, 1, -2, -2, 0, 0, 0);
        public static readonly Dimension Magnetization = new Dimension(-1, 0, 0, 1, 0, 0, 0);

        public double val
        {
            //set { _val = value; }
            get { return _val; }
        }

        public double koef
        {
            //set { _koef = value; }
            get { return _koef; }
        }

        public Dimension dimension
        {
            //set { _dimension = value; }
            get { return _dimension; }
        }

        public Kind kind
        {
            set { _kind = value; }
            get { return _kind; } 
        }

        public Quantity(double val, double koef,
                        int l, int m, int t, int i,
                        int k, int n, int j,
                        Kind kind)
        {
            _val = val;
            _koef = koef;
            _dimension = new Dimension(l, m, t, i, k, n, j);
            _kind = kind;
        }

        public Quantity(double val, double koef,
                        int l, int m, int t, int i,
                        int k, int n, int j)
        {
            _val = val;
            _koef = koef;
            _dimension = new Dimension(l, m, t, i, k, n, j);
            _kind = Kind.None_kind;
        }

        public Quantity(double val,
                        int l, int m, int t, int i,
                        int k, int n, int j,
                        Kind kind)
        {
            _val = val;
            _koef = 1;
            _dimension = new Dimension(l, m, t, i, k, n, j);
            _kind = kind;
        }

        public Quantity(double val,
                        int l, int m, int t, int i,
                        int k, int n, int j)
        {
            _val = val;
            _koef = 1;
            _dimension = new Dimension(l, m, t, i, k, n, j);
            _kind = Kind.None_kind;
        }

        public Quantity(double val, double koef,
                        Kind kind)
        {
            _val = val;
            _koef = koef;
            _dimension = new Dimension(0, 0, 0, 0, 0, 0, 0);
            _kind = kind;
        }

        public Quantity(double val, double koef)
        {
            _val = val;
            _koef = koef;
            _dimension = new Dimension(0, 0, 0, 0, 0, 0, 0);
            _kind = Kind.None_kind;
        }

        public Quantity(double val,
                        Kind kind)
        {
            _val = val;
            _koef = 1;
            _dimension = new Dimension(0, 0, 0, 0, 0, 0, 0);
            _kind = kind;
        }

        public Quantity(double val)
        {
            _val = val;
            _koef = 1;
            _dimension = new Dimension(0, 0, 0, 0, 0, 0, 0);
            _kind = Kind.None_kind;
        }

        public Quantity(double val, double koef,
                        Dimension di,
                        Kind kind)
        {
            _val = val;
            _koef = koef;
            _dimension = di; 
            _kind = kind;
        }

        public Quantity(double val, double koef,
                        Dimension di)
        {
            _val = val;
            _koef = koef;
            _dimension = di; 
            _kind = Kind.None_kind;
        }

        public Quantity(double val,
                        Dimension di,
                        Kind kind)
        {
            _val = val;
            _koef = 1;
            _dimension = di;
            _kind = kind;
        } 

        public Quantity(double val,
                        Dimension di)
        {
            _val = val;
            _koef = 1;
            _dimension = di;
            _kind = Kind.None_kind;
        }

        public static Quantity operator +(Quantity a, Quantity b)
        {
            if (a.dimension == b.dimension)
            {
                if (a.kind == b.kind)
                {
                    return new Quantity((a.val * a.koef + b.val * b.koef) / System.Math.Min(a.koef, b.koef), System.Math.Min(a.koef, b.koef), a.dimension, a.kind);
                }
                else if (a.kind == Kind.Unknown)
                {
                    return new Quantity((a.val * a.koef + b.val * b.koef) / System.Math.Min(a.koef, b.koef), System.Math.Min(a.koef, b.koef), a.dimension, b.kind);
                }
                else if (b.kind == Kind.Unknown)
                {
                    return new Quantity((a.val * a.koef + b.val * b.koef) / System.Math.Min(a.koef, b.koef), System.Math.Min(a.koef, b.koef), a.dimension, a.kind);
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

        public static Quantity operator -(Quantity a, Quantity b)
        {
            if (a.dimension == b.dimension)
            {
                if (a.kind == b.kind)
                {
                    return new Quantity((a.val * a.koef - b.val * b.koef) / System.Math.Min(a.koef, b.koef), System.Math.Min(a.koef, b.koef), a.dimension, a.kind);
                }
                else if (a.kind == Kind.Unknown)
                {
                    return new Quantity((a.val * a.koef - b.val * b.koef) / System.Math.Min(a.koef, b.koef), System.Math.Min(a.koef, b.koef), a.dimension, b.kind);
                }
                else if (b.kind == Kind.Unknown)
                {
                    return new Quantity((a.val * a.koef - b.val * b.koef) / System.Math.Min(a.koef, b.koef), System.Math.Min(a.koef, b.koef), a.dimension, a.kind);
                }
                else
                {
                    throw new ArgumentException("It is not possible to sub quantities of different kind!");
                }
            }
            else
            {
                throw new ArgumentException("It is not possible to sub quantities of different dimensions!");
            }
        }

		public static Quantity operator *(Quantity a, Quantity b)
		{
			// Умножение на обычное число
			if (a.dimension == NONEdim && a.kind == Kind.None_kind)
			{
				return new Quantity(
					a.val * b.val,
					a.koef * b.koef,
					b.dimension,
					b.kind);
			}

			if (b.dimension == NONEdim && b.kind == Kind.None_kind)
			{
				return new Quantity(
					a.val * b.val,
					a.koef * b.koef,
					a.dimension,
					a.kind);
			}

			Quantity tmp;

			// Умножение на угол или телесный угол
			if (a.dimension == NONEdim &&
				(a.kind == Kind.Rad || a.kind == Kind.Srad))
			{
				tmp = new Quantity(
					a.val * b.val * a.koef,
					b.koef,
					a.dimension + b.dimension);
			}
			else if (b.dimension == NONEdim &&
					(b.kind == Kind.Rad || b.kind == Kind.Srad))
			{
				tmp = new Quantity(
					a.val * b.val * b.koef,
					a.koef,
					a.dimension + b.dimension);
			}
			else
			{
				tmp = new Quantity(
					a.val * b.val,
					a.koef * b.koef,
					a.dimension + b.dimension);
			}

			// Определение рода величины
			// Illuminance * Area = Luminous flux
			if ((a.kind == Kind.Lx &&
				 b.dimension == M2 &&
				 b.kind == Kind.None_kind)
				||
				(b.kind == Kind.Lx &&
				 a.dimension == M2 &&
				 a.kind == Kind.None_kind))
			{
				tmp.kind = Kind.Lm;
			}

			// Luminance * Area = Luminous intensity
			else if ((a.kind == Kind.Cd_m2 &&
					  b.dimension == M2 &&
					  b.kind == Kind.None_kind)
					 ||
					 (b.kind == Kind.Cd_m2 &&
					  a.dimension == M2 &&
					  a.kind == Kind.None_kind))
			{
				tmp.kind = Kind.Cd;
			}
			else if (tmp.dimension == JK ||
				tmp.dimension == NM ||
				tmp.dimension == naS ||
				tmp.dimension == CDnaM2 ||
				tmp.dimension == NONEdim)
			{
				tmp.kind = Kind.Unknown;
			}
			else if (tmp.dimension == CD)
			{
				if ((a.kind == Kind.Cd && b.kind == Kind.Srad) ||
					(b.kind == Kind.Cd && a.kind == Kind.Srad))
				{
					tmp.kind = Kind.Lm;
				}
				else
				{
					tmp.kind = Kind.Unknown;
				}
			}

			return tmp;
		}

        public static Quantity operator /(Quantity a, Quantity b)
		{
			// Проверка деления на ноль
			if (b.val == 0 || b.koef == 0)
			{
				throw new DivideByZeroException();
			}
			
			if (a.dimension == b.dimension &&
			    a.kind == b.kind &&
			    a.kind != Kind.Unknown)
			{
			    return new Quantity(
			        a.val / b.val,
			        a.koef / b.koef,
			        NONEdim,
			        Kind.None_kind);
			}
			
			// Деление на обычное число
			if (b.dimension == NONEdim && b.kind == Kind.None_kind)
			{
				return new Quantity(
					a.val / b.val,
					a.koef / b.koef,
					a.dimension,
					a.kind);
			}

			Quantity tmp;

			// Деление с участием углов
			if (a.dimension == NONEdim &&
				(a.kind == Kind.Rad || a.kind == Kind.Srad))
			{
				tmp = new Quantity(
					a.val / b.val * a.koef,
					1 / b.koef,
					a.dimension - b.dimension);
			}
			else if (b.dimension == NONEdim &&
				(b.kind == Kind.Rad || b.kind == Kind.Srad))
			{
				tmp = new Quantity(
					a.val / b.val / b.koef,
					a.koef,
					a.dimension - b.dimension);
			}
			else
			{
				tmp = new Quantity(
					a.val / b.val,
					a.koef / b.koef,
					a.dimension - b.dimension);
			}

			// Определение рода величины
			if (a.kind == Kind.Rad &&
			    b.dimension == Sec &&
			    b.kind == Kind.None_kind)
			{
			    tmp.kind = Kind.Rad_S;
			}
			else if (tmp.dimension == JK ||
				tmp.dimension == NM ||
				tmp.dimension == naS ||
				tmp.dimension == NONEdim)
			{
				tmp.kind = Kind.Unknown;
			}
			else if (tmp.dimension == CDnaM2)
			{
				if (a.kind == Kind.Cd && b.dimension == M2)
				{
					tmp.kind = Kind.Cd_m2;
				}
				else if (a.kind == Kind.Lm && b.dimension == M2)
				{
					tmp.kind = Kind.Lx;
				}
				else
				{
					tmp.kind = Kind.Unknown;
				}
			}
			else if (tmp.dimension == CD)
			{
				if (a.kind == Kind.Lm && b.kind == Kind.Srad)
				{
					tmp.kind = Kind.Cd;
				}
				else
				{
					tmp.kind = Kind.Unknown;
				}
			}

			return tmp;
		}

        public override string ToString()
		{
			return Phys.FormatQuantity(this);
		}
		
		public string ToString(UnitSystem system)
		{
		    return Phys.FormatQuantity(this, system);
		}
		
		public string ToMixedString(params string[] units)
		{
			return Phys.FormatMixedQuantity(
		        this, UnitSystems.SI, units);
		}
		
		public string ToMixedString(
		    UnitSystem system, params string[] units)
		{
		    return Phys.FormatMixedQuantity(
		        this, system, units);
		}
    }
}
