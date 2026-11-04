namespace OE.ALGA.Optimalizalas
{
    // 8. heti labor feladat - Tesztek: 08_DinamikusProgramozasTesztek.cs
    public class DinamikusHatizsakPakolas
    {
        private HatizsakProblema problema;

        public int LepesSzam { get; set; }

        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        public double[,] TablazatFeltoltes()
        {
            int n = problema.n;
            int Wmax = problema.Wmax;
            double[,] F = new double[n + 1, Wmax + 1];
            LepesSzam = 0;

            for (int t = 0; t <= n; t++)
            {
                for (int h = 0; h <= Wmax; h++)
                {
                    if (t == 0 || h == 0)
                    {
                        F[t, h] = 0;
                        continue;
                    }
                    LepesSzam++;
                    if (h < problema.w[t - 1])
                    {
                        F[t, h] = F[t - 1, h];
                    }
                    else
                    {
                        double v1 = F[t - 1, h];
                        double v2 = F[t - 1, h - problema.w[t - 1]] + problema.p[t - 1];
                        F[t, h] = v1 > v2 ? v1 : v2;
                    }
                }
            }
            return F;
        }

        public double OptimalisErtek()
        {
            double[,] F = TablazatFeltoltes();
            return F[problema.n, problema.Wmax];
        }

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
                    h -= problema.w[t - 1];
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