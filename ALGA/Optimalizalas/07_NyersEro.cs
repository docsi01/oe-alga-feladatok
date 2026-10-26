using System;

namespace OE.ALGA.Optimalizalas
{
    // 7. heti labor feladat - Tesztek: 07_NyersEroTesztek.cs

    // 1. Feladat: HátizsákProbléma osztály
    public class HatizsakProblema
    {
        public int n { get; }
        public int Wmax { get; }
        public int[] w { get; }
        public float[] p { get; }

        public HatizsakProblema(int n, int Wmax, int[] w, float[] p)
        {
            this.n = n;
            this.Wmax = Wmax;
            this.w = w;
            this.p = p;
        }

        public int OsszSuly(bool[] pakolas)
        {
            int suly = 0;
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    suly += w[i];
                }
            }
            return suly;
        }

        public float OsszErtek(bool[] pakolas)
        {
            float ertek = 0;
            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                {
                    ertek += p[i];
                }
            }
            return ertek;
        }

        public bool Ervenyes(bool[] pakolas)
        {
            return OsszSuly(pakolas) <= Wmax;
        }
    }

    // 2. Feladat: NyersErő generikus osztály
    public class NyersEro<T>
    {
        private int m;
        private Func<int, T> generator;
        private Func<T, float> josag;

        public int LepesSzam { get; private set; }

        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
            this.LepesSzam = 0;
        }

        public T OptimalisMegoldas()
        {
            LepesSzam = 0;
            T o = generator(1);
            float maxJosag = josag(o);

            for (int i = 2; i <= m; i++)
            {
                T x = generator(i);
                float xJosag = josag(x);
                LepesSzam++;

                if (xJosag > maxJosag)
                {
                    o = x;
                    maxJosag = xJosag;
                }
            }

            return o;
        }
    }

    // 3. Feladat: NyersErőHátizsákPakolás osztály
    public class NyersEroHatizsakPakolas
    {
        private HatizsakProblema problema;
        private bool[] optimalis;

        public int LepesSzam { get; private set; }

        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
            this.LepesSzam = 0;
        }

        public bool[] Generator(int i)
        {
            int szam = i - 1;
            bool[] K = new bool[problema.n];
            for (int j = 0; j < problema.n; j++)
            {
                K[j] = (szam % 2) == 1;
                szam /= 2;
            }
            return K;
        }

        public float Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
            {
                return -1;
            }
            return problema.OsszErtek(pakolas);
        }

        public bool[] OptimalisMegoldas()
        {
            int m = 1 << problema.n;
            NyersEro<bool[]> nyersEro = new NyersEro<bool[]>(m, Generator, Josag);
            optimalis = nyersEro.OptimalisMegoldas();
            LepesSzam = nyersEro.LepesSzam;
            return optimalis;
        }

        public float OptimalisErtek()
        {
            if (optimalis == null)
            {
                OptimalisMegoldas();
            }
            return problema.OsszErtek(optimalis);
        }
    }
}