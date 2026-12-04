using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // 4. heti labor feladat - Tesztek: 04_LancoltImplementacioTesztek.cs
    // A lanc egy eleme: adat + mutato a kovetkezo elemre
    public class LancElem<T>
    {
        public T tart;   // a tarolt adat
        public LancElem<T>? kov; // null = ez az utolso elem

        public LancElem(T tart, LancElem<T>? kov)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }

    // Verem lancolt elemekkel: minden muvelet a lanc elejen (fej) tortenik
    public class LancoltVerem<T> : Verem<T>
    {
        protected LancElem<T>? fej; // a verem teteje
        public bool Ures => fej == null;

        public LancoltVerem()
        {
            fej = null;
        }

        public void Felszabadit()
        {
            fej = null;
        }

        public virtual void Verembe(T ertek)
        {
            fej = new LancElem<T>(ertek, fej); // az uj elem a regi fejre mutat
        }

        // Kiveszi a felso elemet: a fej tovabblep
        public virtual T Verembol()
        {
            if (fej == null)
                throw new NincsElemKivetel();
            T ertek = fej.tart;
            fej = fej.kov;
            return ertek;
        }

        // Megnezi a felso elemet, de bent hagyja
        public virtual T Felso()
        {
            if (fej == null)
                throw new NincsElemKivetel();
            return fej.tart;
        }
    }

    // Sor lancolt elemekkel: a vegere teszunk (vege), az elejerol veszunk ki (fej)
    public class LancoltSor<T> : Sor<T>
    {
        protected LancElem<T>? fej;  // innen veszunk ki
        protected LancElem<T>? vege; // ide fuzunk (igy nem kell vegigmenni a lancon)
        public bool Ures => fej == null;

        public LancoltSor()
        {
            fej = null;
            vege = null;
        }

        public void Felszabadit()
        {
            fej = null;
            vege = null;
        }

        // Uj elemet fuz a sor vegere
        public virtual void Sorba(T ertek)
        {
            LancElem<T> ujElem = new LancElem<T>(ertek, null);
            if (vege == null)
                fej = ujElem;       // ures sor: ez lesz az elso
            else
                vege.kov = ujElem;  // a regi utolso utan fuzzuk
            vege = ujElem;
        }

        // Kiveszi az elso elemet
        public virtual T Sorbol()
        {
            if (fej == null)
                throw new NincsElemKivetel();
            T ertek = fej.tart;
            fej = fej.kov;
            if (fej == null)
                vege = null; // kiurult
            return ertek;
        }

        // Megnezi az elso elemet, de bent hagyja
        public virtual T Elso()
        {
            if (fej == null)
                throw new NincsElemKivetel();
            return fej.tart;
        }
    }

    // Lista lancolt elemekkel, 0-tol indexelve
    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        protected LancElem<T>? fej; // az elso elem

        public int Elemszam { get; protected set; }

        public LancoltLista()
        {
            fej = null;
            Elemszam = 0;
        }

        public void Felszabadit()
        {
            fej = null;
            Elemszam = 0;
        }

        // Visszaadja az index. lancelemet (hibas indexnel kivetelt dob)
        protected LancElem<T> ElemKeres(int index)
        {
            if (index < 0 || index >= Elemszam)
                throw new HibasIndexKivetel();
            LancElem<T> p = fej!;
            for (int i = 0; i < index; i++)
                p = p.kov!;
            return p;
        }

        // Az index. elem erteke
        public virtual T Kiolvas(int index)
        {
            return ElemKeres(index).tart;
        }

        // Az index. elem erteket atirja
        public virtual void Modosit(int index, T ertek)
        {
            ElemKeres(index).tart = ertek;
        }

        // A lista vegere fuz
        public virtual void Hozzafuz(T ertek)
        {
            Beszur(Elemszam, ertek);
        }

        // Az index. helyre szur be
        public virtual void Beszur(int index, T ertek)
        {
            if (index < 0 || index > Elemszam)
                throw new HibasIndexKivetel();

            if (index == 0)
            {
                fej = new LancElem<T>(ertek, fej); // uj elso elem
            }
            else
            {
                LancElem<T> elozo = ElemKeres(index - 1); // a beszurasi hely ELOTTI elem
                elozo.kov = new LancElem<T>(ertek, elozo.kov);
            }
            Elemszam++;
        }

        // Az osszes elofordulast torli
        public virtual void Torol(T ertek)
        {
            LancElem<T>? p = fej;     // aktualis
            LancElem<T>? e = null;    // elozo

            while (p != null)
            {
                if (object.Equals(p.tart, ertek))
                {
                    if (e == null)
                        fej = p.kov;  // az elsot toroljuk
                    else
                        e.kov = p.kov; // az elozo atugorja p-t
                    Elemszam--;
                }
                else
                {
                    e = p;
                }
                p = p.kov;
            }
        }

        // Vegiglepked a lancon, es minden elemre meghivja a muveletet
        public void Bejar(Action<T> muvelet)
        {
            for (LancElem<T>? p = fej; p != null; p = p.kov)
                muvelet(p.tart);
        }

        // Bejaro letrehozasa (foreach-hez)
        public IEnumerator<T> GetEnumerator()
        {
            return new LancoltListaBejaro<T>(fej);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // Bejaro a LancoltListahoz: elemrol elemre lep a kov mutatokon
    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        private LancElem<T>? fej;
        private LancElem<T>? aktualisElem;
        private bool indult; // hivtuk-e mar a MoveNext-et

        public LancoltListaBejaro(LancElem<T>? fej)
        {
            this.fej = fej;
            Reset();
        }

        public T Current => aktualisElem!.tart;

        object? IEnumerator.Current => Current;

        // Elso hivasnal a fejre all, utana mindig a kovetkezore
        public bool MoveNext()
        {
            if (!indult)
            {
                aktualisElem = fej;
                indult = true;
            }
            else if (aktualisElem != null)
            {
                aktualisElem = aktualisElem.kov;
            }
            return aktualisElem != null;
        }

        public void Reset()
        {
            aktualisElem = null;
            indult = false;
        }

        public void Dispose() { }
    }
}
