using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 6. heti labor feladat - Tesztek: 06_SzotarTesztek.cs

    // 1.feladat
    // Egy kulcs-ertek par
    // JEGYZET: 7.5.2 "Egy elem felépítése" (szótár) - PDF 186. old.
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
    // Szotar hasitotablaval: a kulcs helye a tombben h(kulcs);
    // ha az a hely foglalt (utkozes), az elem a tulcsordulasi listaba (U) kerul
    // JEGYZET: 7.5.3 "Túlcsordulási terület" - PDF 186-190. old.; hasítófüggvények: 7.4 - PDF 182. old.
    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        private SzotarElem<K, T>?[] E;         // a fo tomb (null = ures hely)
        private Func<K, int> h;                // kulcs -> tombindex
        private Lista<SzotarElem<K, T>> U;     // tulcsordulasi terulet (sajat LancoltLista)

        // 2/b - h = a kapott hasitofuggveny maradekos osztassal a tomb meretere szukitve
        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            E = new SzotarElem<K, T>?[meret];
            U = new LancoltLista<SzotarElem<K, T>>();
            h = x => Math.Abs(hasitoFuggveny(x)) % E.Length; // mindig ervenyes tombindex
        }

        // 2/c - alapertelmezett hasitofuggveny: a kulcs GetHashCode-ja
        public HasitoSzotarTulcsordulasiTerulettel(int meret)
            : this(meret, x => x!.GetHashCode())
        {
        }

        public void Felszabadit()
        {
            E = null!;
            U.Felszabadit();
        }

        // 2/d - eloszor a tombben, aztan a tulcsordulasi listaban keres
        // JEGYZET: 7.11. Algoritmus "Kulcs keresése túlcsordulási területtel rendelkező szótárban" - PDF 188. old.
        private SzotarElem<K, T>? KulcsKeres(K kulcs)
        {
            SzotarElem<K, T>? elem = E[h(kulcs)];
            if (elem != null && object.Equals(elem.kulcs, kulcs))
                return elem;

            SzotarElem<K, T>? talalat = null;
            U.Bejar(x =>
            {
                if (object.Equals(x.kulcs, kulcs))
                    talalat = x;
            });
            return talalat;
        }

        // 2/e - beiras: letezo kulcsnal felulir, egyebkent uj elem a tombbe vagy a listaba
        // JEGYZET: 7.12. Algoritmus "Beírás túlcsordulási területtel rendelkező szótárba" - PDF 189. old.
        public void Beir(K kulcs, T ertek)
        {
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);
            if (meglevo != null)
            {
                meglevo.tart = ertek; // mar van ilyen kulcs: felulirjuk
                return;
            }

            SzotarElem<K, T> uj = new SzotarElem<K, T>(kulcs, ertek);
            int index = h(kulcs);
            if (E[index] == null)
                E[index] = uj;
            else
                U.Hozzafuz(uj); // foglalt a hely: tulcsordulasi teruletre
        }

        // 2/f - kiolvasas (nincs ilyen kulcs -> kivetel)
        // JEGYZET: 7.13. Algoritmus "Kiolvasás túlcsordulási területtel rendelkező szótárban" - PDF 189. old.
        public T Kiolvas(K kulcs)
        {
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);
            if (meglevo == null)
                throw new HibasKulcsKivetel();
            return meglevo.tart;
        }

        // 2/g - torles (nincs ilyen kulcs -> kivetel)
        // JEGYZET: 7.14. Algoritmus "Törlés túlcsordulási területtel rendelkező szótárból" - PDF 190. old.
        public void Torol(K kulcs)
        {
            SzotarElem<K, T>? torlendo = KulcsKeres(kulcs);
            if (torlendo == null)
                throw new HibasKulcsKivetel();

            int index = h(kulcs);
            if (E[index] == torlendo)
                E[index] = null;     // a tombben volt
            else
                U.Torol(torlendo);   // a listaban volt
        }
    }
}
