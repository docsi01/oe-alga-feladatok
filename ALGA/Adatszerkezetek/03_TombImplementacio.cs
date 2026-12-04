using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // 3. heti labor feladat - Tesztek: 03_TombImplementacioTesztek.cs
    // Verem (LIFO) fix meretu tombben: mindig a tomb "tetejen" (n-1. index) dolgozunk
    public class TombVerem<T> : Verem<T>
    {
        private T[] E; // az elemek
        private int n; // darabszam = az elso szabad hely indexe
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

        // Betesz a tetejere (tele verem -> kivetel)
        public void Verembe(T ertek)
        {
            if (n >= E.Length)
                throw new NincsHelyKivetel();
            E[n] = ertek;
            n++;
        }

        // Kiveszi es visszaadja a felso elemet (ures verem -> kivetel)
        public T Verembol()
        {
            if (Ures)
                throw new NincsElemKivetel();
            n--;
            return E[n];
        }

        // Megnezi a felso elemet, de bent hagyja
        public T Felso()
        {
            if (Ures)
                throw new NincsElemKivetel();
            return E[n - 1];
        }
    }

    // Sor (FIFO) korkoros tombben: a vegere teszunk (u), az elejerol veszunk ki (e)
    public class TombSor<T> : Sor<T>
    {
        private T[] E;
        private int e; // az elso elem indexe
        private int u; // az utolso utani (kovetkezo szabad) hely indexe
        private int n; // darabszam
        public bool Ures => n == 0;

        public TombSor(int meret)
        {
            E = new T[meret];
            e = 0;
            u = 0;
            n = 0;
        }

        public void Felszabadit()
        {
            E = null!;
            e = 0;
            u = 0;
            n = 0;
        }

        // Betesz a sor vegere
        public void Sorba(T ertek)
        {
            if (n >= E.Length)
                throw new NincsHelyKivetel();
            E[u] = ertek;
            u = (u + 1) % E.Length; // korbeer a tomb vegen
            n++;
        }

        // Kiveszi a sor elejen levo elemet
        public T Sorbol()
        {
            if (Ures)
                throw new NincsElemKivetel();
            T ertek = E[e];
            e = (e + 1) % E.Length;
            n--;
            return ertek;
        }

        // Megnezi az elso elemet, de bent hagyja
        public T Elso()
        {
            if (Ures)
                throw new NincsElemKivetel();
            return E[e];
        }
    }

    // Lista dinamikusan novo tombben, 0-tol indexelve
    public class TombLista<T> : Lista<T>, IEnumerable<T>
    {
        private T[] E; // az elemek (a merete nagyobb is lehet, mint n)
        private int n; // darabszam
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

        // Ha betelt a tomb, ketszer akkorara noveli
        private void Noveles()
        {
            if (n < E.Length)
                return;
            T[] ujTomb = new T[E.Length * 2];
            for (int i = 0; i < n; i++)
                ujTomb[i] = E[i];
            E = ujTomb;
        }

        // Kiolvas/Modosit-hoz: ervenyes index 0..n-1
        private void IndexEllenoriz(int index)
        {
            if (index < 0 || index >= n)
                throw new HibasIndexKivetel();
        }

        public T Kiolvas(int index)
        {
            IndexEllenoriz(index);
            return E[index];
        }

        public void Modosit(int index, T ertek)
        {
            IndexEllenoriz(index);
            E[index] = ertek;
        }

        // A lista vegere fuz (= beszuras az n. helyre)
        public void Hozzafuz(T ertek)
        {
            Beszur(n, ertek);
        }

        // Az index. helyre szur be, a mogotte levoket jobbra tolja
        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > n) // index == n is jo: a vegere fuz
                throw new HibasIndexKivetel();
            Noveles();
            for (int i = n; i > index; i--) // hatulrol elore tolunk jobbra
                E[i] = E[i - 1];
            E[index] = ertek;
            n++;
        }

        // Az osszes elofordulast torli, a megmaradokat balra tolja
        public void Torol(T ertek)
        {
            int j = 0; // ide masoljuk a megtartott elemeket
            for (int i = 0; i < n; i++)
            {
                if (!object.Equals(E[i], ertek))
                {
                    E[j] = E[i];
                    j++;
                }
            }
            n = j;
        }

        // Minden elemre meghivja a kapott muveletet
        public void Bejar(Action<T> muvelet)
        {
            for (int i = 0; i < n; i++)
                muvelet(E[i]);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new TombListaBejaro<T>(E, n);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // Bejaro a TombListahoz (foreach-hez): -1-rol indul, MoveNext lep, Current az aktualis elem
    public class TombListaBejaro<T> : IEnumerator<T>
    {
        private T[] E;
        private int n;
        private int aktualisIndex;

        public TombListaBejaro(T[] E, int n)
        {
            this.E = E;
            this.n = n;
            aktualisIndex = -1;
        }

        public T Current => E[aktualisIndex];

        object? IEnumerator.Current => Current;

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
