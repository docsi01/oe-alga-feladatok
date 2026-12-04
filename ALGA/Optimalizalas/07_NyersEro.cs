using System;

namespace OE.ALGA.Optimalizalas
{
    // 7. heti labor feladat - Tesztek: 07_NyersEroTesztek.cs

    // 1.feladat
    // A 0-1 hatizsak problema adatai: n targy, w[i] suly, p[i] ertek, Wmax kapacitas.
    // Egy pakolas = bool[], az i. elem igaz, ha az i. targy bent van.
    // JEGYZET: 8.1.2 "A 0-1 hátizsák probléma" - PDF 198. old.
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

        // A pakolasban levo targyak osszsulya
        // JEGYZET: 8.2. Algoritmus "Egy pakolás összsúlyának kiszámítása" - PDF 200. old.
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

        // A pakolasban levo targyak osszerteke
        // JEGYZET: 8.1. Algoritmus "Egy pakolás összértékének kiszámítása" - PDF 199. old.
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

        // Belefer-e a hatizsakba
        public bool Ervenyes(bool[] pakolas)
        {
            return OsszSuly(pakolas) <= Wmax;
        }
    }

    // 2.feladat
    // Altalanos nyers ero: mind az m lehetseges megoldast kiprobalja, a legjobbat adja vissza
    // JEGYZET: 8.2 "Nyers erő módszere", 8.3. Algoritmus "A „nyers erő” módszer általános alakja" - PDF 202. old.
    public class NyersEro<T>
    {
        private int m;                   // lehetseges megoldasok szama
        private Func<int, T> generator;  // i -> az i. megoldas (1..m)
        private Func<T, float> josag;    // megoldas -> mennyire jo

        public int LepesSzam { get; private set; } // osszehasonlitasok szama

        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
            this.LepesSzam = 0;
        }

        // Vegigmegy az osszes megoldason, es megjegyzi a legjobbat (o)
        public T OptimalisMegoldas()
        {
            LepesSzam = 0;
            T o = generator(1); // az elso az eddigi legjobb
            float maxJosag = josag(o);

            for (int i = 2; i <= m; i++)
            {
                T x = generator(i);
                float xJosag = josag(x);
                LepesSzam++;

                if (xJosag > maxJosag) // jobbat talaltunk
                {
                    o = x;
                    maxJosag = xJosag;
                }
            }

            return o;
        }
    }

    // 3.feladat
    // A hatizsak problemat oldja meg a NyersEro osztallyal
    // JEGYZET: 8.5. Algoritmus "A 0-1 hátizsákprobléma megoldása „nyers erő” algoritmussal" - PDF 204. old.
    public class NyersEroHatizsakPakolas
    {
        private HatizsakProblema problema;
        private bool[]? optimalis; // a kiszamolt legjobb pakolas (null, amig nem szamoltuk ki)

        public int LepesSzam { get; private set; }

        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
            this.LepesSzam = 0;
        }

        // Az i. pakolas: az (i-1) szam binaris alakja (j. bit = j. targy bent van-e)
        // JEGYZET: 8.4. Algoritmus "A lehetséges pakolásokat visszaadó generátor függvény" - PDF 203. old.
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

        // Ervenytelen (tul nehez) pakolas: -1, egyebkent az osszertek
        public float Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
            {
                return -1;
            }
            return problema.OsszErtek(pakolas);
        }

        // Letrehoz egy NyersEro keresot a sajat Generator/Josag fuggvenyeivel, es lefuttatja
        public bool[] OptimalisMegoldas()
        {
            int m = 1 << problema.n; // 2^n lehetseges pakolas
            NyersEro<bool[]> nyersEro = new NyersEro<bool[]>(m, Generator, Josag);
            optimalis = nyersEro.OptimalisMegoldas();
            LepesSzam = nyersEro.LepesSzam;
            return optimalis;
        }

        // Az optimalis pakolas erteke
        public float OptimalisErtek()
        {
            return problema.OsszErtek(optimalis ?? OptimalisMegoldas()); // ha meg nem szamoltuk ki, kiszamolja
        }
    }
}