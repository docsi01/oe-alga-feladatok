using System;

namespace OE.ALGA.Optimalizalas
{
    // 9. heti labor feladat - Tesztek: 09VisszalepesesKeresesTesztek.cs
    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;
        protected int[] M;
        protected T[,] R;
        protected Func<int, T, bool> ft;
        protected Func<int, T, T[], bool> fk;
        protected Func<T[], double> josag;

        public int LepesSzam { get; set; }

        public VisszalepesesOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], double> josag)
        {
            this.n = n;
            this.M = M;
            this.R = R;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
        }

        public T[] OptimalisMegoldas()
        {
            T[] E = new T[n];
            T[] O = new T[n];
            bool van = false;
            LepesSzam = 0;

            Backtrack(0, E, ref van, ref O);

            return O;
        }

        protected virtual void Backtrack(int szint, T[] E, ref bool van, ref T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                T r = R[szint, i];
                LepesSzam++;
                if (ft(szint, r) && fk(szint, r, E))
                {
                    E[szint] = r;
                    if (szint == n - 1)
                    {
                        if (!van || josag(E) > josag(O))
                        {
                            van = true;
                            for (int j = 0; j < n; j++)
                            {
                                O[j] = E[j];
                            }
                        }
                    }
                    else
                    {
                        Backtrack(szint + 1, E, ref van, ref O);
                    }
                }
                i++;
            }
        }
    }

    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;

        public int LepesSzam { get; set; }

        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        public virtual bool[] OptimalisMegoldas()
        {
            int n = problema.n;
            int[] M = new int[n];
            bool[,] R = new bool[n, 2];

            for (int i = 0; i < n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }

            Func<int, bool, bool> ft = (szint, r) => true;
            Func<int, bool, bool[], bool> fk = (szint, r, E) =>
            {
                int suly = 0;
                for (int i = 0; i < szint; i++)
                {
                    if (E[i]) suly += problema.w[i];
                }
                if (r) suly += problema.w[szint];
                return suly <= problema.Wmax;
            };
            Func<bool[], double> josag = (E) =>
            {
                return problema.OsszErtek(E);
            };

            VisszalepesesOptimalizacio<bool> opt = new VisszalepesesOptimalizacio<bool>(n, M, R, ft, fk, josag);
            bool[] megoldas = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;

            return megoldas;
        }

        public double OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        protected Func<int, T[], double> fb;

        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], double> josag, Func<int, T[], double> fb)
            : base(n, M, R, ft, fk, josag)
        {
            this.fb = fb;
        }

        protected override void Backtrack(int szint, T[] E, ref bool van, ref T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                T r = R[szint, i];
                LepesSzam++;
                if (ft(szint, r) && fk(szint, r, E))
                {
                    E[szint] = r;
                    if (szint == n - 1)
                    {
                        if (!van || josag(E) > josag(O))
                        {
                            van = true;
                            for (int j = 0; j < n; j++)
                            {
                                O[j] = E[j];
                            }
                        }
                    }
                    else
                    {
                        if (!van || josag(E) + fb(szint, E) > josag(O))
                        {
                            Backtrack(szint + 1, E, ref van, ref O);
                        }
                    }
                }
                i++;
            }
        }
    }

    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }

        public override bool[] OptimalisMegoldas()
        {
            int n = problema.n;
            int[] M = new int[n];
            bool[,] R = new bool[n, 2];

            for (int i = 0; i < n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }

            Func<int, bool, bool> ft = (szint, r) => true;
            Func<int, bool, bool[], bool> fk = (szint, r, E) =>
            {
                int suly = 0;
                for (int i = 0; i < szint; i++)
                {
                    if (E[i]) suly += problema.w[i];
                }
                if (r) suly += problema.w[szint];
                return suly <= problema.Wmax;
            };
            Func<bool[], double> josag = (E) =>
            {
                return problema.OsszErtek(E);
            };
            Func<int, bool[], double> fb = (szint, E) =>
            {
                double maradekErtek = 0;
                for (int i = szint + 1; i < n; i++)
                {
                    maradekErtek += problema.p[i];
                }
                return maradekErtek;
            };

            SzetvalasztasEsKorlatozasOptimalizacio<bool> opt = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(n, M, R, ft, fk, josag, fb);
            bool[] megoldas = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;

            return megoldas;
        }
    }
}