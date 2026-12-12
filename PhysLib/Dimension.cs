using System;

namespace PhysLib
{
	public class Dimension
    {
        private readonly int _L; //m
        private readonly int _M; //kg
        private readonly int _T; //s
        private readonly int _I; //A
        private readonly int _K; //K
        private readonly int _N; //nu
        private readonly int _J; //cd

        public Dimension(int l, int m, int t, int i, int k, int n, int j)
        {
            _L = l;
            _M = m;
            _T = t;
            _I = i;
            _K = k;
            _N = n;
            _J = j;
        }
        public Dimension()
        {
			_L = 0;
            _M = 0;
            _T = 0;
            _I = 0;
            _K = 0;
            _N = 0;
            _J = 0;
		}

        public int L { get { return _L; } }
        public int M { get { return _M; } }
        public int T { get { return _T; } }
        public int I { get { return _I; } }
        public int K { get { return _K; } }
        public int N { get { return _N; } }
        public int J { get { return _J; } }

        public static Dimension operator +(Dimension a, Dimension b)
        {
            return new Dimension(a.L + b.L, a.M + b.M, a.T + b.T, a.I + b.I, a.K + b.K, a.N + b.N, a.J + b.J);
        }

        public static Dimension operator -(Dimension a, Dimension b)
        {
            return new Dimension(a.L - b.L, a.M - b.M, a.T - b.T, a.I - b.I, a.K - b.K, a.N - b.N, a.J - b.J);
        }
        
        public static Dimension operator *(Dimension a, int b)
        {
			return new Dimension(a.L*b, a.M*b, a.T*b, a.I*b, a.K*b, a.N*b, a.J*b); 
		}
		
		public static Dimension operator *(int a, Dimension b)
        {
			return new Dimension(b.L*a, b.M*a, b.T*a, b.I*a, b.K*a, b.N*a, b.J*a ); 
		}

        public static bool operator ==(
		    Dimension? a, Dimension? b)
		{
		    if (ReferenceEquals(a, b))
		        return true;
		
		    if (a is null || b is null)
		        return false;
		
		    return a.L == b.L &&
		           a.M == b.M &&
		           a.T == b.T &&
		           a.I == b.I &&
		           a.K == b.K &&
		           a.N == b.N &&
		           a.J == b.J;
		}
		
		public static bool operator !=(
		    Dimension? a, Dimension? b)
		{
		    return !(a == b);
		}
		
		public override bool Equals(object? obj)
		{
		    return obj is Dimension other &&
		           this == other;
		}

        public override int GetHashCode()
        {
            return HashCode.Combine(_L, _M, _T, _I, _K, _N, _J);
        }
        
        public bool IsDimensionless =>
			L == 0 && M == 0 && T == 0 &&
			I == 0 && K == 0 && N == 0 && J == 0;
			
		public bool IsEven =>
			L % 2 == 0 &&
			M % 2 == 0 &&
			T % 2 == 0 &&
			I % 2 == 0 &&
			K % 2 == 0 &&
			N % 2 == 0 &&
			J % 2 == 0;
    }

}
