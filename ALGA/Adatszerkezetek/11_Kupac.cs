using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 11. heti labor feladat - Tesztek: 11_KupacTesztek.cs
    // JEGYZET: 11.1 "Kupac adatszerkezet", 11.1. Algoritmus "Bináris kupac segédműveletei" - PDF 270. old.
    public class Kupac<T>
    {
        protected T[] E;
        protected int n;
        protected Func<T, T, bool> nagyobbPrioritas;

        public Kupac(T[] E, int n, Func<T, T, bool> nagyobbPrioritas)
        {
            this.E = E;
            this.n = n;
            this.nagyobbPrioritas = nagyobbPrioritas;
            KupacotEpit();
        }

        public static int Bal(int i)
        {
            return 2 * i + 1;
        }

        public static int Jobb(int i)
        {
            return 2 * i + 2;
        }

        public static int Szulo(int i)
        {
            return (i - 1) / 2;
        }

        // JEGYZET: 11.2. Algoritmus "Kupac tulajdonság fenntartása" - PDF 272. old.
        protected void Kupacol(int i)
        {
            int b = Bal(i);
            int j = Jobb(i);
            int max = i;

            if (b < n && nagyobbPrioritas(E[b], E[max]))
            {
                max = b;
            }
            if (j < n && nagyobbPrioritas(E[j], E[max]))
            {
                max = j;
            }
            if (max != i)
            {
                T temp = E[i];
                E[i] = E[max];
                E[max] = temp;
                Kupacol(max);
            }
        }

        // JEGYZET: 11.3. Algoritmus "Kupac építése" - PDF 274. old.
        protected void KupacotEpit()
        {
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Kupacol(i);
            }
        }
    }

    // JEGYZET: 11.4. Algoritmus "Kupac rendezés" - PDF 278. old.
    public class KupacRendezes<T> : Kupac<T> where T : IComparable
    {
        public KupacRendezes(T[] A) : base(A, A.Length, (x, y) => x.CompareTo(y) > 0)
        {
        }

        // A feladatleiras szovege "Rendezes"-t, az UML "Rendez"-t ir: mindketto legyen meg
        public void Rendezes()
        {
            Rendez();
        }

        public void Rendez()
        {
            for (int i = n - 1; i > 0; i--)
            {
                T temp = E[0];
                E[0] = E[i];
                E[i] = temp;
                n--;
                Kupacol(0);
            }
        }
    }

    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        public bool Ures => n == 0;

        public KupacPrioritasosSor(int meret, Func<T, T, bool> nagyobbPrioritas) : base(new T[meret], 0, nagyobbPrioritas)
        {
        }

        // JEGYZET: 11.5. Algoritmus "Kupac tulajdonság fenntartása elem felvitelével" - PDF 285. old.
        private void KulcsotFelvisz(int i)
        {
            while (i > 0 && nagyobbPrioritas(E[i], E[Szulo(i)]))
            {
                T temp = E[i];
                E[i] = E[Szulo(i)];
                E[Szulo(i)] = temp;
                i = Szulo(i);
            }
        }

        public void Sorba(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            E[n] = ertek;
            n++;
            KulcsotFelvisz(n - 1);
        }

        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            T max = E[0];
            E[0] = E[n - 1];
            n--;
            Kupacol(0);
            return max;
        }

        public T Elso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            return E[0];
        }

        // JEGYZET: 11.8. Algoritmus "A paraméterként átadott elem frissítése" - PDF 290. old.
        public void Frissit(T ertek)
        {
            int i = 0;
            while (i < n && !object.Equals(E[i], ertek))
            {
                i++;
            }
            if (i >= n)
            {
                throw new NincsElemKivetel();
            }
            KulcsotFelvisz(i);
            Kupacol(i);
        }
    }
}