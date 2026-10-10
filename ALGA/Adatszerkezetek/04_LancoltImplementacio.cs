using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // 4. heti labor feladat - Tesztek: 04_LancoltImplementacioTesztek.cs
    public class LancElem<T>
    {
        public T tart;
        public LancElem<T> kov;

        public LancElem(T tart, LancElem<T> kov)
        {
            this.tart = tart;
            this.kov = kov;
        }

    }
    public class LancoltVerem<T> : Verem<T>
    {
        private LancElem<T> fej;
        public bool Ures => fej == null;

        public LancoltVerem()
        {
            fej = null;
        }

        public void Felszabadit()
        {
            fej = null;
        }

        public void Verembe(T ertek)
        {
            fej = new LancElem<T>(ertek, fej);
        }
        public T Verembol()
        {
            if (Ures)
                throw new NincsElemKivetel();
            T ertek = fej.tart;
            fej = fej.kov;
            return ertek;
        }

        public T Felso()
        {
            if (Ures)
                throw new NincsElemKivetel();
            return fej.tart;
        }
    }
    public class LancoltSor<T> : Sor<T>
    {
        private LancElem<T> fej;
        private LancElem<T> vege;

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

        public void Sorba(T ertek)
        {
            LancElem<T> ujElem = new LancElem<T>(ertek, null);
            if (Ures)
            {
                fej = ujElem;
                vege = ujElem;
            }
            else
            {
                vege.kov = ujElem;
                vege = ujElem;
            }
        }

        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            T ertek = fej.tart;
            fej = fej.kov;
            if (fej == null)
            {
                vege = null;
            }
            return ertek;
        }

        public T Elso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            return fej.tart;
        }
    }

    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        private LancElem<T> fej;

        public int Elemszam { get; private set; }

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

        private LancElem<T> ElemKeres(int index)
        {
            if (index < 0 || index >= Elemszam)
            {
                throw new HibasIndexKivetel();
            }
            LancElem<T> p = fej;
            for (int i = 0; i < index; i++)
            {
                p = p.kov;
            }
            return p;
        }

        public T Kiolvas(int index)
        {
            LancElem<T> elem = ElemKeres(index);
            return elem.tart;
        }

        public void Modosit(int index, T ertek)
        {
            LancElem<T> elem = ElemKeres(index);
            elem.tart = ertek;
        }

        public void Hozzafuz(T ertek)
        {
            Beszur(Elemszam, ertek);
        }

        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > Elemszam)
            {
                throw new HibasIndexKivetel();
            }

            if (index == 0)
            {
                fej = new LancElem<T>(ertek, fej);
            }
            else
            {
                LancElem<T> elozo = ElemKeres(index - 1);
                elozo.kov = new LancElem<T>(ertek, elozo.kov);
            }
            Elemszam++;
        }

        public void Torol(T ertek)
        {
            LancElem<T> p = fej;
            LancElem<T> e = null;

            while (p != null)
            {
                if (object.Equals(p.tart, ertek))
                {
                    if (e == null)
                    {
                        fej = p.kov;
                    }
                    else
                    {
                        e.kov = p.kov;
                    }
                    Elemszam--;
                }
                else
                {
                    e = p;
                }
                p = p.kov;
            }
        }

        public void Bejar(Action<T> muvelet)
        {
            LancElem<T> p = fej;
            while (p != null)
            {
                muvelet(p.tart);
                p = p.kov;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new LancoltListaBejaro<T>(fej);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        private LancElem<T> fej;
        private LancElem<T> aktualisElem;
        private bool indult;

        public LancoltListaBejaro(LancElem<T> fej)
        {
            this.fej = fej;
            this.aktualisElem = null;
            this.indult = false;
        }

        public T Current
        {
            get
            {
                if (aktualisElem != null)
                {
                    return aktualisElem.tart;
                }
                throw new InvalidOperationException("Érvénytelen állapot.");
            }
        }

        object IEnumerator.Current => Current;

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

        public void Dispose()
        {
        }
    }
}