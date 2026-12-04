using System;

namespace OE.ALGA.Optimalizalas
{
    // 9. heti labor feladat - Tesztek: 09VisszalepesesKeresesTesztek.cs
    // Altalanos visszalepeses kereses: szintenkent valaszt egy reszmegoldast,
    // es ha egy ag nem folytathato, visszalep es a kovetkezo valasztast probalja
    // JEGYZET: 10.2 "Optimalizálás visszalépéses kereséssel" - PDF 258. old.
    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;                          // szintek szama
        protected int[] M;                        // M[szint] = valasztasok szama az adott szinten
        protected T[,] R;                         // R[szint, i] = az i. valasztas
        protected Func<int, T, bool> ft;          // onmagaban valaszthato-e
        protected Func<int, T, T[], bool> fk;     // az eddigiekkel (E) egyutt valaszthato-e
        protected Func<T[], double> josag;        // egy teljes megoldas erteke

        public int LepesSzam { get; set; }

        public VisszalepesesOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], double> josag)
        {
            this.n = n;
            this.M = M;
            this.R = R;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
        }

        // Elinditja a keresest a 0. szintrol, es visszaadja a legjobb megoldast
        public T[] OptimalisMegoldas()
        {
            T[] E = new T[n]; // az eppen epulo megoldas
            T[] O = new T[n]; // az eddigi legjobb
            bool van = false;
            LepesSzam = 0;

            Backtrack(0, E, ref van, ref O);

            return O;
        }

        // Rekurzio: a szint. szinten kiprobalja az osszes valasztast
        // (van = talaltunk-e mar megoldast; ref, hogy a hivo is lassa a valtozast)
        // JEGYZET: 10.10. Algoritmus "Optimális megoldást visszaadó visszalépéses keresés" - PDF 259. old.
        protected virtual void Backtrack(int szint, T[] E, ref bool van, ref T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                T r = R[szint, i];
                LepesSzam++;
                if (ft(szint, r) && fk(szint, r, E)) // valaszthato?
                {
                    E[szint] = r;
                    if (szint == n - 1) // utolso szint: teljes megoldas
                    {
                        if (!van || josag(E) > josag(O)) // jobb az eddigi legjobbnal?
                        {
                            van = true;
                            for (int j = 0; j < n; j++) // masolat, mert E tovabb valtozik
                            {
                                O[j] = E[j];
                            }
                        }
                    }
                    else
                    {
                        Backtrack(szint + 1, E, ref van, ref O); // kovetkezo szint
                    }
                }
                i++;
            }
        }
    }

    // Hatizsak visszalepeses keresessel: szint = targy, valasztas = be (true) / ki (false)
    // JEGYZET: 10.11. Algoritmus "A 0-1 hátizsákprobléma megoldása „visszalépéses keresés” segítségével" - PDF 260. old.
    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;

        public int LepesSzam { get; set; }

        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        // Osszerakja a kereso parametereit, lefuttatja, es elmenti a lepesszamot
        public virtual bool[] OptimalisMegoldas()
        {
            int n = problema.n;
            int[] M = new int[n];
            bool[,] R = new bool[n, 2];

            for (int i = 0; i < n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }

            Func<int, bool, bool> ft = (szint, r) => true; // onmagaban minden valaszthato
            // fk: az eddigi targyak + az uj valasztas nem lepi tul a kapacitast
            Func<int, bool, bool[], bool> fk = (szint, r, E) =>
            {
                int suly = 0;
                for (int i = 0; i < szint; i++)
                {
                    if (E[i]) suly += problema.w[i];
                }
                if (r) suly += problema.w[szint];
                return suly <= problema.Wmax;
            };
            Func<bool[], double> josag = (E) =>
            {
                return problema.OsszErtek(E);
            };

            VisszalepesesOptimalizacio<bool> opt = new VisszalepesesOptimalizacio<bool>(n, M, R, ft, fk, josag);
            bool[] megoldas = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;

            return megoldas;
        }

        // Az optimalis pakolas erteke
        public double OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    // Szetvalasztas es korlatozas: felso becsles (fb) alapjan levagja a remenytelen agakat
    // JEGYZET: 10.3 "Szétválasztás és korlátozás technika" - PDF 263. old.
    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        protected Func<int, T[], double> fb; // max. mennyi ertek johet meg a hatralevo szintekrol

        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], double> josag, Func<int, T[], double> fb)
            : base(n, M, R, ft, fk, josag)
        {
            this.fb = fb;
        }

        // JEGYZET: 10.13. Algoritmus "Visszalépéses keresés alapú optimalizálás szétválasztás és korlátozással" - PDF 265. old.
        protected override void Backtrack(int szint, T[] E, ref bool van, ref T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                T r = R[szint, i];
                LepesSzam++;
                if (ft(szint, r) && fk(szint, r, E))
                {
                    E[szint] = r;
                    if (szint == n - 1)
                    {
                        if (!van || josag(E) > josag(O))
                        {
                            van = true;
                            for (int j = 0; j < n; j++)
                            {
                                O[j] = E[j];
                            }
                        }
                    }
                    else
                    {
                        // csak akkor megyunk tovabb, ha a legjobb esetben is javithatunk
                        if (!van || josag(E) + fb(szint, E) > josag(O))
                        {
                            Backtrack(szint + 1, E, ref van, ref O);
                        }
                    }
                }
                i++;
            }
        }
    }

    // Hatizsak szetvalasztas es korlatozassal (ugyanaz, mint az os, csak fb-vel)
    // JEGYZET: 10.14. Algoritmus "A 0-1 hátizsákprobléma megoldása „szétválasztás és korlátozás” technikával" - PDF 267. old.
    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }

        public override bool[] OptimalisMegoldas()
        {
            int n = problema.n;
            int[] M = new int[n];
            bool[,] R = new bool[n, 2];

            for (int i = 0; i < n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }

            Func<int, bool, bool> ft = (szint, r) => true;
            Func<int, bool, bool[], bool> fk = (szint, r, E) =>
            {
                int suly = 0;
                for (int i = 0; i < szint; i++)
                {
                    if (E[i]) suly += problema.w[i];
                }
                if (r) suly += problema.w[szint];
                return suly <= problema.Wmax;
            };
            Func<bool[], double> josag = (E) =>
            {
                return problema.OsszErtek(E);
            };
            // fb: a hatralevo targyak ertekeinek osszege
            Func<int, bool[], double> fb = (szint, E) =>
            {
                double maradekErtek = 0;
                for (int i = szint + 1; i < n; i++)
                {
                    maradekErtek += problema.p[i];
                }
                return maradekErtek;
            };

            SzetvalasztasEsKorlatozasOptimalizacio<bool> opt = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(n, M, R, ft, fk, josag, fb);
            bool[] megoldas = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;

            return megoldas;
        }
    }
}