using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.AccessControl;

namespace OE.ALGA.Adatszerkezetek
{
    // 3. heti labor feladat - Tesztek: 03_TombImplementacioTesztek.cs
    public class TombVerem<T> : Verem<T>
    {
        private T[] E;
        private int n;
        public bool Ures => n == 0;

        public TombVerem(int meret)
        {
            E = new T[meret];
            n = 0;
        }
        public void Felszabadit()
        {
            E = null!;
            n = 0;
        }
        public void Verembe(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            E[n] = ertek;
            n++;
        }
        public T Verembol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            n--;
            T ertek = E[n];
            E[n] = default(T)!;
            return ertek;
        }
        public T Felso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            return E[n - 1];
        }
    }
    public class TombSor<T> : Sor<T>
    {
        private T[] E;
        private int e;
        private int u;
        private int n;
        public bool Ures => n == 0;

        public TombSor(int meret)
        {
            E = new T[meret];
            e = 0;
            n = 0;
            u = 0;
        }
        public void Felszabadit()
        {
            E = null!;
            e = 0;
            n = 0;
            u = 0;
        }
        public void Sorba(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            E[u] = ertek;
            u = (u + 1) % E.Length;
            n++;
        }
        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            T ertek = E[e];
            E[e] = default(T)!;
            e = (e + 1) % E.Length;
            n--;
            return ertek;
        }
        public T Elso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            return E[e];
        }
    }
    public class TombLista<T> : Lista<T>, IEnumerable<T>
    {
        private T[] E;
        private int n;
        public int Elemszam => n;

        public TombLista() : this(4) { }

        public TombLista(int meret)
        {
            E = new T[meret];
            n = 0;
        }
        public void Felszabadit()
        {
            E = null!;
            n = 0;
        }
        public void Noveles()
        {
            if (n >= E.Length)
            {
                T[] ujTomb = new T[E.Length * 2];
                for (int i = 0; i < n; i++)
                {
                    ujTomb[i] = E[i];
                }
                E = ujTomb;
            }
        }
        public T Kiolvas(int index)
        {
            if (index < 0 || index >= n)
            {
                throw new HibasIndexKivetel();
            }
            return E[index];
        }
        public void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= n)
            {
                throw new HibasIndexKivetel();
            }
            E[index] = ertek;
        }
        public void Hozzafuz(T ertek)
        {
            Noveles();
            E[n] = ertek;
            n++;
        }
        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > n)
            {
                throw new HibasIndexKivetel();
            }
            Noveles();
            for (int i = n; i > index; i--)
            {
                E[i] = E[i - 1];
            }
            E[index] = ertek;
            n++;
        }
        public void Torol(T ertek)
        {
            int i = 0;
            while (i < n)
            {
                if (object.Equals(E[i], ertek))
                {
                    for (int j = i; j < n - 1; j++)
                    {
                        E[j] = E[j + 1];
                    }
                    n--;
                    E[n] = default(T);
                }
                else
                {
                    i++;
                }
            }
        }
        public void Bejar(Action<T> muvelet)
        {
            for (int i = 0; i < n; i++)
            {
                muvelet(E[i]);
            }
        }
        public IEnumerator<T> GetEnumerator()
        {
            return new TombListaBejaro<T>(E, n);
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        public class TombListaBejaro<T> : IEnumerator<T>
        {
            private T[] E;
            private int n;
            private int aktualisIndex;
            public TombListaBejaro(T[] E, int n)
            {
                this.E = E;
                this.n = n;
                this.aktualisIndex = -1;
            }
            public T Current
            {
                get
                {
                    if (aktualisIndex >= 0 && aktualisIndex < n)
                    {
                        return E[aktualisIndex];
                    }
                    throw new InvalidOperationException("Érvénytelen.");
                }
            }
            object IEnumerator.Current => Current;
            public bool MoveNext()
            {
                aktualisIndex++;
                return aktualisIndex < n;
            }
            public void Reset()
            {
                aktualisIndex = -1;
            }
            public void Dispose() { }
        }
    }
}
