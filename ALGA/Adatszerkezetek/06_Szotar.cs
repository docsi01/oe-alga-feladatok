using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 6. heti labor feladat - Tesztek: 06_SzotarTesztek.cs

    // 1.feladat
    public class SzotarElem<K, T>
    {
        public K kulcs;
        public T tart;

        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }
    }

    // 2.feladat
    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        private SzotarElem<K, T>[] E;
        private Func<K, int> h;
        private Lista<SzotarElem<K, T>> U;

        // 2/b
        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            E = new SzotarElem<K, T>[meret];
            U = new LancoltLista<SzotarElem<K, T>>();
            h = x => Math.Abs(hasitoFuggveny(x)) % E.Length;
        }

        // 2/c
        public HasitoSzotarTulcsordulasiTerulettel(int meret)
            : this(meret, x => x.GetHashCode())
        {
        }

        public void Felszabadit()
        {
            E = null;
            U.Felszabadit();
        }

        // 2/d
        private SzotarElem<K, T> KulcsKeres(K kulcs)
        {
            int index = h(kulcs);
            if (E[index] != null && object.Equals(E[index].kulcs, kulcs))
            {
                return E[index];
            }

            SzotarElem<K, T> talalat = null;
            U.Bejar(elem =>
            {
                if (object.Equals(elem.kulcs, kulcs))
                {
                    talalat = elem;
                }
            });

            return talalat;
        }

        // 2/e
        public void Beir(K kulcs, T ertek)
        {
            SzotarElem<K, T> meglevo = KulcsKeres(kulcs);
            if (meglevo != null)
            {
                meglevo.tart = ertek;
            }
            else
            {
                SzotarElem<K, T> uj = new SzotarElem<K, T>(kulcs, ertek);
                int index = h(kulcs);
                if (E[index] == null)
                {
                    E[index] = uj;
                }
                else
                {
                    U.Hozzafuz(uj);
                }
            }
        }

        // 2/f
        public T Kiolvas(K kulcs)
        {
            SzotarElem<K, T> meglevo = KulcsKeres(kulcs);
            if (meglevo != null)
            {
                return meglevo.tart;
            }
            else
            {
                throw new HibasKulcsKivetel();
            }
        }

        // 2/g
        public void Torol(K kulcs)
        {
            int index = h(kulcs);
            if (E[index] != null && object.Equals(E[index].kulcs, kulcs))
            {
                E[index] = null;
            }
            else
            {
                SzotarElem<K, T> torlendo = null;
                U.Bejar(elem =>
                {
                    if (object.Equals(elem.kulcs, kulcs))
                    {
                        torlendo = elem;
                    }
                });

                if (torlendo != null)
                {
                    U.Torol(torlendo);
                }
                else
                {
                    throw new HibasKulcsKivetel();
                }
            }
        }
    }
}
