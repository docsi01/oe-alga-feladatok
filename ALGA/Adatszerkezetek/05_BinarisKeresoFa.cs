using System;

// 5. heti labor feladat - Tesztek: 05_BinarisKeresoFaTesztek.cs
namespace OE.ALGA.Adatszerkezetek
{
    // A fa egy csucsa: adat + bal es jobb gyerek
    public class FaElem<T> where T : IComparable
    {
        public T tart;           // a tarolt adat
        public FaElem<T>? bal;   // a kisebb elemek reszfaja
        public FaElem<T>? jobb;  // a nagyobb elemek reszfaja

        public FaElem(T tart, FaElem<T>? bal, FaElem<T>? jobb)
        {
            this.tart = tart;
            this.bal = bal;
            this.jobb = jobb;
        }
    }

    // Halmaz binaris keresofaval: bal reszfa < csucs < jobb reszfa.
    // A muveletek rekurzivak: a publikus metodus a gyokerrel hivja a Reszfa... segedet,
    // ami a (modositott) reszfa gyokeret adja vissza.
    public class FaHalmaz<T> : Halmaz<T> where T : IComparable
    {
        protected FaElem<T>? gyoker;

        public FaHalmaz()
        {
            gyoker = null;
        }

        public void Felszabadit()
        {
            gyoker = null;
        }

        // ---------- Beszuras ----------
        public virtual void Beszur(T ertek)
        {
            gyoker = ReszfabaBeszur(gyoker, ertek);
        }

        // Beszurja az erteket a p gyokeru reszfaba, visszaadja a reszfa gyokeret
        protected static FaElem<T> ReszfabaBeszur(FaElem<T>? p, T ertek)
        {
            if (p == null)
                return new FaElem<T>(ertek, null, null); // ures helyre ertunk: uj level

            int cmp = p.tart.CompareTo(ertek);
            if (cmp > 0)
                p.bal = ReszfabaBeszur(p.bal, ertek);
            else if (cmp < 0)
                p.jobb = ReszfabaBeszur(p.jobb, ertek);
            // cmp == 0: mar benne van, nincs teendo
            return p;
        }

        // ---------- Kereses ----------
        public virtual bool Eleme(T ertek)
        {
            return ReszfaEleme(gyoker, ertek);
        }

        // Benne van-e az ertek a p gyokeru reszfaban
        protected static bool ReszfaEleme(FaElem<T>? p, T ertek)
        {
            return ReszfaKeres(p, ertek) != null;
        }

        // Megkeresi az adott erteku csucsot (null, ha nincs). ZH-n jol jon (pl. Darab metodus).
        protected static FaElem<T>? ReszfaKeres(FaElem<T>? p, T ertek)
        {
            while (p != null)
            {
                int cmp = p.tart.CompareTo(ertek);
                if (cmp > 0)
                    p = p.bal;
                else if (cmp < 0)
                    p = p.jobb;
                else
                    return p;
            }
            return null;
        }

        // ---------- Torles ----------
        public virtual void Torol(T ertek)
        {
            gyoker = ReszfabolTorol(gyoker, ertek);
        }

        // Torli az erteket a p gyokeru reszfabol (nincs ilyen -> kivetel), visszaadja a reszfa gyokeret
        protected static FaElem<T>? ReszfabolTorol(FaElem<T>? p, T ertek)
        {
            if (p == null)
                throw new NincsElemKivetel();

            int cmp = p.tart.CompareTo(ertek);
            if (cmp > 0)
                p.bal = ReszfabolTorol(p.bal, ertek);
            else if (cmp < 0)
                p.jobb = ReszfabolTorol(p.jobb, ertek);
            else if (p.bal == null)
                p = p.jobb;  // nincs bal gyerek
            else if (p.jobb == null)
                p = p.bal;   // nincs jobb gyerek
            else
                p.bal = KetGyerekesTorles(p, p.bal); // ket gyerek
            return p;
        }

        // A bal reszfa legjobboldalibb elemet (e megelozojet) atmasolja e-be, es kivagja
        protected static FaElem<T>? KetGyerekesTorles(FaElem<T> e, FaElem<T> p)
        {
            if (p.jobb != null)
            {
                p.jobb = KetGyerekesTorles(e, p.jobb);
                return p;
            }
            e.tart = p.tart;
            return p.bal;
        }

        // ---------- Bejarasok ----------
        // A Halmaz interfesz bejarasa: preorder
        public void Bejar(Action<T> muvelet)
        {
            ReszfaBejarasPreOrder(gyoker, muvelet);
        }

        // PreOrder: gyoker, bal, jobb
        protected static void ReszfaBejarasPreOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p == null) return;
            muvelet(p.tart);
            ReszfaBejarasPreOrder(p.bal, muvelet);
            ReszfaBejarasPreOrder(p.jobb, muvelet);
        }

        // InOrder: bal, gyoker, jobb (rendezett sorrend!)
        protected static void ReszfaBejarasInOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p == null) return;
            ReszfaBejarasInOrder(p.bal, muvelet);
            muvelet(p.tart);
            ReszfaBejarasInOrder(p.jobb, muvelet);
        }

        // PostOrder: bal, jobb, gyoker
        protected static void ReszfaBejarasPostOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p == null) return;
            ReszfaBejarasPostOrder(p.bal, muvelet);
            ReszfaBejarasPostOrder(p.jobb, muvelet);
            muvelet(p.tart);
        }
    }
}
