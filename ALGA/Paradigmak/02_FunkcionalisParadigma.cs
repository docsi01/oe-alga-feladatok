using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{

    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        public Func<T, bool> BejaroFeltetel { get; set; }

        public FeltetelesFeladatTarolo(int meret) : base(meret)
        {
        }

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

        public new IEnumerator<T> GetEnumerator()
        {
            Func<T, bool> feltetel = BejaroFeltetel ?? (x => true);
            return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, feltetel);
        }
    }

    public class FeltetelesFeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;
        private int n;
        private int aktualisIndex;
        private Func<T, bool> feltetel;

       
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

        
        public bool MoveNext()
        {
            while (aktualisIndex + 1 < n)
            {
                aktualisIndex++;
                if (feltetel(tarolo[aktualisIndex]))
                {
                    return true;
                }
            }

            aktualisIndex = n; 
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