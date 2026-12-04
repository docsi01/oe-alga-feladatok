using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 12. heti labor feladat - Tesztek: 12_SulyozottGrafTesztek.cs
    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        public float Suly { get; }

        public SulyozottEgeszGrafEl(int honnan, int hova, float suly) : base(honnan, hova)
        {
            Suly = suly;
        }
    }

    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        private int n;
        private float[,] M;

        public int CsucsokSzama => n;

        public int ElekSzama
        {
            get
            {
                int db = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j]))
                        {
                            db++;
                        }
                    }
                }
                return db;
            }
        }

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

        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                Halmaz<SulyozottEgeszGrafEl> elek = new FaHalmaz<SulyozottEgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j]))
                        {
                            elek.Beszur(new SulyozottEgeszGrafEl(i, j, M[i, j]));
                        }
                    }
                }
                return elek;
            }
        }

        public CsucsmatrixSulyozottEgeszGraf(int n)
        {
            this.n = n;
            M = new float[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    M[i, j] = float.NaN;
                }
            }
        }

        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan, hova]);
        }

        public float Suly(int honnan, int hova)
        {
            if (float.IsNaN(M[honnan, hova]))
            {
                throw new NincsElKivetel();
            }
            return M[honnan, hova];
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            Halmaz<int> szomszedok = new FaHalmaz<int>();
            for (int j = 0; j < n; j++)
            {
                if (!float.IsNaN(M[csucs, j]))
                {
                    szomszedok.Beszur(j);
                }
            }
            return szomszedok;
        }
    }

    public class Utkereses
    {
        // JEGYZET: 13.1. Algoritmus "Dijkstra algoritmusa" - PDF 328. old.
        public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
        {
            Szotar<V, float> L = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => L.Kiolvas(x) < L.Kiolvas(y));

            g.Csucsok.Bejar(x =>
            {
                L.Beir(x, float.PositiveInfinity);
                S.Sorba(x);
            });

            L.Beir(start, 0);
            S.Frissit(start);

            while (!S.Ures)
            {
                V u = S.Sorbol();
                g.Szomszedai(u).Bejar(x =>
                {
                    float ujTav = L.Kiolvas(u) + g.Suly(u, x);
                    if (ujTav < L.Kiolvas(x))
                    {
                        L.Beir(x, ujTav);
                        S.Frissit(x);
                    }
                });
            }

            return L;
        }
    }

    public class FeszitofaKereses
    {
        // JEGYZET: 13.3. Algoritmus "Prim algoritmusa" - PDF 339. old.
        public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start) where V : IComparable
        {
            Szotar<V, float> K = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            Halmaz<V> F = new FaHalmaz<V>();
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => K.Kiolvas(x) < K.Kiolvas(y));

            g.Csucsok.Bejar(x =>
            {
                K.Beir(x, float.PositiveInfinity);
                P.Beir(x, default(V));
                S.Sorba(x);
                F.Beszur(x);
            });

            K.Beir(start, 0);
            S.Frissit(start);

            while (!S.Ures)
            {
                V u = S.Sorbol();
                F.Torol(u);
                g.Szomszedai(u).Bejar(x =>
                {
                    if (F.Eleme(x) && g.Suly(u, x) < K.Kiolvas(x))
                    {
                        K.Beir(x, g.Suly(u, x));
                        P.Beir(x, u);
                        S.Frissit(x);
                    }
                });
            }

            return P;
        }

        // JEGYZET: 13.4. Algoritmus "Kruskal algoritmusa" - PDF 345. old.
        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g) where E : SulyozottGrafEl<V>, IComparable
        {
            Halmaz<E> A = new FaHalmaz<E>();
            Szotar<V, int> halmaz = new HasitoSzotarTulcsordulasiTerulettel<V, int>(g.CsucsokSzama);
            PrioritasosSor<E> S = new KupacPrioritasosSor<E>(g.ElekSzama, (x, y) => x.Suly < y.Suly);

            int id = 0;
            g.Csucsok.Bejar(x =>
            {
                halmaz.Beir(x, id++);
            });

            g.Elek.Bejar(e =>
            {
                S.Sorba(e);
            });

            while (!S.Ures)
            {
                E e = S.Sorbol();
                int uHalmaz = halmaz.Kiolvas(e.Honnan);
                int vHalmaz = halmaz.Kiolvas(e.Hova);
                if (uHalmaz != vHalmaz)
                {
                    A.Beszur(e);
                    g.Csucsok.Bejar(x =>
                    {
                        if (halmaz.Kiolvas(x) == vHalmaz)
                        {
                            halmaz.Beir(x, uHalmaz);
                        }
                    });
                }
            }

            return A;
        }

        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g, V start) where E : SulyozottGrafEl<V>, IComparable
        {
            return Kruskal(g);
        }
    }
}