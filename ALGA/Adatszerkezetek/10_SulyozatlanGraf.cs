using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 10. heti labor feladat - Tesztek: 10_SulyozatlanGrafTesztek.cs
    // Egy iranyitott el (Honnan -> Hova). Azert osszehasonlithato, hogy FaHalmaz-ba tehessuk.
    // JEGYZET: 12.1.2 "Egy elem felépítése" (gráf) - PDF 303. old.
    public class EgeszGrafEl : GrafEl<int>, IComparable
    {
        public int Honnan { get; }
        public int Hova { get; }

        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }

        // Elobb Honnan, egyenloseg eseten Hova szerint rendez
        public int CompareTo(object? obj)
        {
            if (obj is EgeszGrafEl masik)
            {
                if (Honnan != masik.Honnan)
                {
                    return Honnan.CompareTo(masik.Honnan);
                }
                return Hova.CompareTo(masik.Hova);
            }
            throw new ArgumentException();
        }
    }

    // Iranyitott, sulyozatlan graf csucsmatrixban: M[i, j] igaz, ha van el i-bol j-be.
    // A csucsok a 0..n-1 egesz szamok.
    // JEGYZET: 12.2.2 "Tárolás csúcsmátrixban" - PDF 304. old.
    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        private int n;      // csucsok szama
        private bool[,] M;  // csucsmatrix

        public int CsucsokSzama => n;

        // Az igaz cellak szama a matrixban
        public int ElekSzama
        {
            get
            {
                int db = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            db++;
                        }
                    }
                }
                return db;
            }
        }

        // A 0..n-1 szamok halmaza
        public Halmaz<int> Csucsok
        {
            get
            {
                Halmaz<int> csucsok = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                {
                    csucsok.Beszur(i);
                }
                return csucsok;
            }
        }

        // Minden igaz cellabol egy el
        public Halmaz<EgeszGrafEl> Elek
        {
            get
            {
                Halmaz<EgeszGrafEl> elek = new FaHalmaz<EgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            elek.Beszur(new EgeszGrafEl(i, j));
                        }
                    }
                }
                return elek;
            }
        }

        public CsucsmatrixSulyozatlanEgeszGraf(int n)
        {
            this.n = n;
            M = new bool[n, n]; // kezdetben minden hamis = nincs el
        }

        // El felvetele honnan -> hova
        public void UjEl(int honnan, int hova)
        {
            M[honnan, hova] = true;
        }

        // Van-e el honnan -> hova
        public bool VezetEl(int honnan, int hova)
        {
            return M[honnan, hova];
        }

        // Azok a csucsok, amikbe vezet el a megadott csucsbol (a csucs soraban az igaz oszlopok)
        public Halmaz<int> Szomszedai(int csucs)
        {
            Halmaz<int> szomszedok = new FaHalmaz<int>();
            for (int j = 0; j < n; j++)
            {
                if (M[csucs, j])
                {
                    szomszedok.Beszur(j);
                }
            }
            return szomszedok;
        }
    }

    // Grafbejarasok tetszoleges Graf<V, E>-re
    public class GrafBejarasok
    {
        // Szelessegi bejaras (BFS): SOR-ral, retegenkent (elobb a kozeli csucsok).
        // Visszaadja az elert csucsok halmazat.
        // JEGYZET: 12.1. Algoritmus "Gráf szélességi bejárása" - PDF 308. old.
        public static Halmaz<V> SzelessegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet) where V : IComparable
        {
            Sor<V> S = new LancoltSor<V>();     // a feldolgozasra varo csucsok
            S.Sorba(start);
            Halmaz<V> F = new FaHalmaz<V>();    // a mar latott csucsok
            F.Beszur(start);

            while (!S.Ures)
            {
                V k = S.Sorbol();
                muvelet(k); // feldolgozas
                g.Szomszedai(k).Bejar(x =>
                {
                    if (!F.Eleme(x)) // uj csucs: sorba tesszuk es megjeloljuk
                    {
                        S.Sorba(x);
                        F.Beszur(x);
                    }
                });
            }

            return F;
        }

        // Melysegi bejaras (DFS): rekurzioval, egy ag vegeig megy, aztan visszalep
        // JEGYZET: 12.2. Algoritmus "Gráf mélységi bejárása" - PDF 313. old.
        public static Halmaz<V> MelysegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet) where V : IComparable
        {
            Halmaz<V> F = new FaHalmaz<V>();
            MelysegiBejarasRekurzio(g, start, F, muvelet);
            return F;
        }

        // A DFS rekurzioja: megjeloli es feldolgozza k-t, majd minden uj szomszedjara meghivja magat
        public static void MelysegiBejarasRekurzio<V, E>(Graf<V, E> g, V k, Halmaz<V> F, Action<V> muvelet)
        {
            F.Beszur(k);
            muvelet(k);
            g.Szomszedai(k).Bejar(x =>
            {
                if (!F.Eleme(x))
                {
                    MelysegiBejarasRekurzio(g, x, F, muvelet);
                }
            });
        }
    }
}