using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    // 1. heti labor feladat - Tesztek: 01_ImperativParadigmaTesztek.cs

    // Aki ezt megvalositja, annak biztosan van Vegrehajtas() metodusa
    // JEGYZET: 1.4 "Objektumorientált paradigma", interfész: keress "interfész" - PDF 30-40. old.
    public interface IVegrehajthato
    {
        void Vegrehajtas();
    }

    // Akkor dobjuk, ha a tarolo tombje mar tele van
    public class TaroloMegteltKivetel : Exception
    {
        public TaroloMegteltKivetel() : base("A tarolo megtelt.")
        {
        }
    }

    // Fix meretu tomb vegrehajthato feladatoknak.
    // A where T : IVegrehajthato miatt hivhato a tarolo[i].Vegrehajtas().
    // JEGYZET: 1.5 "Generikusok" - PDF 36. old.; megszorítás: keress "IÖsszehasonlítható" - PDF 34-35. old.
    public class FeladatTarolo<T> : IEnumerable<T> where T : IVegrehajthato
    {
        protected T[] tarolo; // az elemek (protected: a leszarmazott is latja)
        protected int n;      // hany elem van benne tenylegesen

        public FeladatTarolo(int meret)
        {
            tarolo = new T[meret];
            n = 0;
        }

        // Az elso szabad helyre (n. index) teszi az elemet, ha van meg hely
        public void Felvesz(T elem)
        {
            if (n < tarolo.Length)
            {
                tarolo[n] = elem;
                n++;
            }
            else
            {
                throw new TaroloMegteltKivetel();
            }
        }

        // Minden elemet vegrehajt (virtual: a leszarmazott felulirhatja)
        public virtual void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)
            {
                tarolo[i].Vegrehajtas();
            }
        }

        // Bejaro letrehozasa: ettol mukodik a foreach
        public IEnumerator<T> GetEnumerator()
        {
            return new FeladatTaroloBejaro<T>(tarolo, n);
        }

        // A nem generikus IEnumerable miatt kotelezo, csak tovabbhiv
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    // Aki ezt megvalositja, meg tudja mondani, teljesul-e a fuggosege
    public interface IFuggo
    {
        bool FuggosegTeljesul { get; } // csak olvashato tulajdonsag
    }

    // Csak azokat hajtja vegre, amiknek teljesul a fuggosege
    // JEGYZET: 1.4.4 "Öröklés" - PDF 29. old.; 1.4.5 "Polimorfizmus" - PDF 30. old.
    public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo
    {
        // A konstruktor nem oroklodik, ezert tovabbadjuk az osnek
        public FuggoFeladatTarolo(int meret) : base(meret)
        {
        }

        public override void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)
            {
                if (tarolo[i].FuggosegTeljesul)
                {
                    tarolo[i].Vegrehajtas();
                }
            }
        }
    }

    // Bejaro: egyesevel, a felvetel sorrendjeben adja vissza az elemeket
    // JEGYZET: bejáró: keress "IBejárható" / "IBejáró" - PDF 39-40. old.
    public class FeladatTaroloBejaro<T> : IEnumerator<T> where T : IVegrehajthato
    {
        private T[] tarolo;
        private int n;
        private int aktualisIndex; // -1 = meg az elso elem elott allunk

        public FeladatTaroloBejaro(T[] tarolo, int n)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.aktualisIndex = -1;
        }

        // Az aktualis elem (csak ervenyes indexnel)
        public T Current
        {
            get
            {
                if (aktualisIndex >= 0 && aktualisIndex < n)
                {
                    return tarolo[aktualisIndex];
                }
                throw new InvalidOperationException("Az enumerator ervenytelen allapotban van.");
            }
        }

        object IEnumerator.Current => Current;

        // Tovabblep, es megmondja, van-e meg elem
        public bool MoveNext()
        {
            aktualisIndex++;
            return aktualisIndex < n;
        }

        // Vissza az elejere
        public void Reset()
        {
            aktualisIndex = -1;
        }

        public void Dispose()
        {
        }
    }
}
