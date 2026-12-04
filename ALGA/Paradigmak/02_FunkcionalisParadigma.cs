using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    // 2. heti labor feladat - Tesztek: 02_FunkcionalisParadigmaTesztek.cs

    // Feladattarolo, ami feltetel (fuggveny) alapjan hajt vegre / jar be
    // JEGYZET: 2.4.3 "Függvény referenciák megjelenése" - PDF 59. old.; 2.4.4 "Névtelen függvények, λ-kifejezések" - PDF 60. old.; 2.16. Algoritmus - PDF 61. old.
    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        // A bejaras feltetele; null = nincs megadva (ilyenkor mindent visszaad)
        public Func<T, bool>? BejaroFeltetel { get; set; }

        public FeltetelesFeladatTarolo(int meret) : base(meret)
        {
        }

        // Csak azokat hajtja vegre, amikre a kapott feltetel igazat ad
        public void FeltetelesVegrehajtas(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    tarolo[i].Vegrehajtas();
                }
            }
        }

        // Feltetelt figyelembe vevo bejaro (new: elrejti az os nem virtual GetEnumerator-at)
        public new IEnumerator<T> GetEnumerator()
        {
            Func<T, bool> feltetel = BejaroFeltetel ?? (x => true); // ha nincs feltetel: mindig igaz
            return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, feltetel);
        }
    }

    // Bejaro, ami csak a feltetelnek megfelelo elemeket adja vissza
    // JEGYZET: bejáró: keress "IBejáró" - PDF 39-40. old.
    public class FeltetelesFeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;
        private int n;
        private int aktualisIndex;      // -1 = az elso elem elott
        private Func<T, bool> feltetel; // ezeket az elemeket adjuk vissza

        public FeltetelesFeladatTaroloBejaro(T[] tarolo, int n, Func<T, bool> feltetel)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.feltetel = feltetel;
            this.aktualisIndex = -1;
        }

        public T Current
        {
            get
            {
                if (aktualisIndex >= 0 && aktualisIndex < n)
                {
                    return tarolo[aktualisIndex];
                }
                throw new InvalidOperationException("Az enumerator érvénytelen.");
            }
        }

        object IEnumerator.Current => Current;

        // Addig lep elore, amig a feltetelnek megfelelo elemet nem talal
        public bool MoveNext()
        {
            while (aktualisIndex + 1 < n)
            {
                aktualisIndex++;
                if (feltetel(tarolo[aktualisIndex]))
                {
                    return true; // talaltunk megfelelot
                }
            }

            aktualisIndex = n; // elfogytak az elemek
            return false;
        }

        public void Reset()
        {
            aktualisIndex = -1;
        }

        public void Dispose()
        {
        }
    }
}
