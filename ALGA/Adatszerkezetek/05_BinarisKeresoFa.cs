using System;

// 5. heti labor feladat - Tesztek: 05_BinarisKeresoFaTesztek.cs
namespace OE.ALGA.Adatszerkezetek
{
    // A fa egy csucsa: adat + bal es jobb gyerek
    // JEGYZET: 6.1.2 "Egy elem felépítése" (fa) - PDF 139. old.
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
    // JEGYZET: 6.2 "Halmaz megvalósítása bináris keresőfával" - PDF 142. old. (6.1-6.10. Algoritmus)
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
        // JEGYZET: 6.8. Algoritmus "Bináris keresőfával megvalósított halmaz beszúrás művelete" - PDF 158. old.
        public virtual void Beszur(T ertek)
        {
            gyoker = ReszfabaBeszur(gyoker, ertek);
        }

        // Beszurja az erteket a p gyokeru reszfaba, visszaadja a reszfa gyokeret
        // JEGYZET: 6.7. Algoritmus "Részfába új elem beszúrása" - PDF 158. old.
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
        // JEGYZET: 6.6. Algoritmus "Bináris keresőfával megvalósított halmaz Eleme művelete" - PDF 155. old.
        public virtual bool Eleme(T ertek)
        {
            return ReszfaEleme(gyoker, ertek);
        }

        // Benne van-e az ertek a p gyokeru reszfaban
        // JEGYZET: 6.5. Algoritmus "Bináris keresőfában keresés rekurzív megvalósítása" - PDF 155. old.
        protected static bool ReszfaEleme(FaElem<T>? p, T ertek)
        {
            return ReszfaKeres(p, ertek) != null;
        }

        // Megkeresi az adott erteku csucsot (null, ha nincs). ZH-n jol jon (pl. Darab metodus).
        // JEGYZET: 6.5. Algoritmus (ugyanez, csak a csucsot adja vissza) - PDF 155. old.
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
        // JEGYZET: 6.10. Algoritmus "Bináris keresőfával megvalósított halmaz törlés művelete" - PDF 163. old.
        public virtual void Torol(T ertek)
        {
            gyoker = ReszfabolTorol(gyoker, ertek);
        }

        // Torli az erteket a p gyokeru reszfabol (nincs ilyen -> kivetel), visszaadja a reszfa gyokeret
        // JEGYZET: 6.9. Algoritmus "Részfából elem törlése" - PDF 162. old. (6.2.5 "Elem törlése")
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
        // JEGYZET: keress "KétGyerekesTörlés" - PDF 162. old. (a 6.9. Algoritmus resze)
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
        // JEGYZET: 6.4. Algoritmus "Bináris keresőfával megvalósított halmaz bejárása" - PDF 154. old.
        public void Bejar(Action<T> muvelet)
        {
            ReszfaBejarasPreOrder(gyoker, muvelet);
        }

        // PreOrder: gyoker, bal, jobb
        // JEGYZET: 6.1. Algoritmus "Részfa „preorder” bejárása" - PDF 146. old.
        protected static void ReszfaBejarasPreOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p == null) return;
            muvelet(p.tart);
            ReszfaBejarasPreOrder(p.bal, muvelet);
            ReszfaBejarasPreOrder(p.jobb, muvelet);
        }

        // InOrder: bal, gyoker, jobb (rendezett sorrend!)
        // JEGYZET: 6.2. Algoritmus "Részfa „inorder” bejárása" - PDF 147. old.
        protected static void ReszfaBejarasInOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p == null) return;
            ReszfaBejarasInOrder(p.bal, muvelet);
            muvelet(p.tart);
            ReszfaBejarasInOrder(p.jobb, muvelet);
        }

        // PostOrder: bal, jobb, gyoker
        // JEGYZET: 6.3. Algoritmus "Részfa „postorder” bejárása" - PDF 153. old.
        protected static void ReszfaBejarasPostOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p == null) return;
            ReszfaBejarasPostOrder(p.bal, muvelet);
            ReszfaBejarasPostOrder(p.jobb, muvelet);
            muvelet(p.tart);
        }
    }
}
