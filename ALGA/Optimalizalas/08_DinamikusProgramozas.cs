namespace OE.ALGA.Optimalizalas
{
    // 8. heti labor feladat - Tesztek: 08_DinamikusProgramozasTesztek.cs
    // Hatizsak dinamikus programozassal:
    // F[t, h] = a legjobb ertek az elso t targybol, h kapacitassal
    // JEGYZET: 9.3 "Táblázatos módszer" - PDF 222. old.
    public class DinamikusHatizsakPakolas
    {
        private HatizsakProblema problema;

        public int LepesSzam { get; set; } // kiszamolt cellak szama

        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        // Kitolti az (n+1) x (Wmax+1) meretu F tablazatot
        // JEGYZET: 9.6. Algoritmus "A 0-1 hátizsák probléma megoldása „táblázatos” dinamikus programozás technikával" - PDF 225. old.
        public double[,] TablazatFeltoltes()
        {
            int n = problema.n;
            int Wmax = problema.Wmax;
            double[,] F = new double[n + 1, Wmax + 1]; // C#-ban minden elem eleve 0, igy a 0. sor/oszlop kesz
            LepesSzam = 0;

            for (int t = 1; t <= n; t++)
            {
                for (int h = 1; h <= Wmax; h++)
                {
                    LepesSzam++;
                    // a t. targy a tombben a (t-1). indexen van
                    if (h < problema.w[t - 1]) // nem fer be: ugyanaz, mint t-1 targgyal
                    {
                        F[t, h] = F[t - 1, h];
                    }
                    else
                    {
                        double v1 = F[t - 1, h]; // nem tesszuk be
                        double v2 = F[t - 1, h - problema.w[t - 1]] + problema.p[t - 1];
                        F[t, h] = v1 > v2 ? v1 : v2; // a jobbik (a v2: betesszuk)
                    }
                }
            }
            return F;
        }

        // Az optimalis ertek a tablazat jobb also sarka
        public double OptimalisErtek()
        {
            double[,] F = TablazatFeltoltes();
            return F[problema.n, problema.Wmax];
        }

        // Visszafejtes alulrol: ha F[t,h] != F[t-1,h], akkor a t. targy bent van
        // JEGYZET: 9.7. Algoritmus "A 0-1 hátizsákprobléma egyik optimális pakolásának előállítása" - PDF 234. old.
        public bool[] OptimalisMegoldas()
        {
            double[,] F = TablazatFeltoltes();
            int n = problema.n;
            int h = problema.Wmax;
            bool[] megoldas = new bool[n];

            for (int t = n; t > 0; t--)
            {
                if (F[t, h] != F[t - 1, h])
                {
                    megoldas[t - 1] = true;
                    h -= problema.w[t - 1]; // ennyi hely maradt a tobbinek
                }
                else
                {
                    megoldas[t - 1] = false;
                }
            }
            return megoldas;
        }
    }
}