using System;

// 5. heti labor feladat - Tesztek: 05_BinarisKeresoFaTesztek.cs
namespace OE.ALGA.Adatszerkezetek
{
        public class FaElem<T> where T : IComparable
        {
            public T tart;
            public FaElem<T> bal;
            public FaElem<T> jobb;

            public FaElem(T tart, FaElem<T> bal, FaElem<T> jobb)
            {
                this.tart = tart;
                this.bal = bal;
                this.jobb = jobb;
            }
        }

        public class FaHalmaz<T> : Halmaz<T> where T : IComparable
        {
            private FaElem<T> gyoker;

            public FaHalmaz()
            {
                gyoker = null;
            }

            public void Felszabadit()
            {
                gyoker = null;
            }

            public void Beszur(T ertek)
            {
                gyoker = ReszfabaBeszur(gyoker, ertek);
            }

            protected static FaElem<T> ReszfabaBeszur(FaElem<T> p, T ertek)
            {
                if (p == null)
                {
                    return new FaElem<T>(ertek, null, null);
                }
                else
                {
                    int cmp = p.tart.CompareTo(ertek);
                    if (cmp > 0)
                    {
                        p.bal = ReszfabaBeszur(p.bal, ertek);
                    }
                    else if (cmp < 0)
                    {
                        p.jobb = ReszfabaBeszur(p.jobb, ertek);
                    }
                    return p;
                }
            }

            public bool Eleme(T ertek)
            {
                return ReszfaEleme(gyoker, ertek);
            }

            protected static bool ReszfaEleme(FaElem<T> p, T ertek)
            {
                if (p != null)
                {
                    int cmp = p.tart.CompareTo(ertek);
                    if (cmp > 0)
                    {
                        return ReszfaEleme(p.bal, ertek);
                    }
                    else if (cmp < 0)
                    {
                        return ReszfaEleme(p.jobb, ertek);
                    }
                    else
                    {
                        return true;
                    }
                }
                return false;
            }

            public void Torol(T ertek)
            {
                gyoker = ReszfabolTorol(gyoker, ertek);
            }

            protected static FaElem<T> ReszfabolTorol(FaElem<T> p, T ertek)
            {
                if (p != null)
                {
                    int cmp = p.tart.CompareTo(ertek);
                    if (cmp > 0)
                    {
                        p.bal = ReszfabolTorol(p.bal, ertek);
                    }
                    else if (cmp < 0)
                    {
                        p.jobb = ReszfabolTorol(p.jobb, ertek);
                    }
                    else if (p.bal == null)
                    {
                        p = p.jobb;
                    }
                    else if (p.jobb == null)
                    {
                        p = p.bal;
                    }
                    else
                    {
                        p.bal = KetGyerekesTorles(p, p.bal);
                    }
                    return p;
                }
                else
                {
                    throw new NincsElemKivetel();
                }
            }

            protected static FaElem<T> KetGyerekesTorles(FaElem<T> e, FaElem<T> p)
            {
                if (p.jobb != null)
                {
                    p.jobb = KetGyerekesTorles(e, p.jobb);
                    return p;
                }
                else
                {
                    e.tart = p.tart;
                    return p.bal;
                }
            }

            public void Bejar(Action<T> muvelet)
            {
                ReszfaBejarasPreOrder(gyoker, muvelet);
            }

            protected void ReszfaBejarasPreOrder(FaElem<T> p, Action<T> muvelet)
            {
                if (p != null)
                {
                    muvelet(p.tart);
                    ReszfaBejarasPreOrder(p.bal, muvelet);
                    ReszfaBejarasPreOrder(p.jobb, muvelet);
                }
            }

            protected void ReszfaBejarasInOrder(FaElem<T> p, Action<T> muvelet)
            {
                if (p != null)
                {
                    ReszfaBejarasInOrder(p.bal, muvelet);
                    muvelet(p.tart);
                    ReszfaBejarasInOrder(p.jobb, muvelet);
                }
            }

            protected void ReszfaBejarasPostOrder(FaElem<T> p, Action<T> muvelet)
            {
                if (p != null)
                {
                    ReszfaBejarasPostOrder(p.bal, muvelet);
                    ReszfaBejarasPostOrder(p.jobb, muvelet);
                    muvelet(p.tart);
                }
            }
    }
}
