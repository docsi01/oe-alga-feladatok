namespace OE.ALGA.Sandbox
{
    internal class Program
    {
        static void Main()
        {
        }
    }
}

// =========================================================================================
// ZH GYAKORLO FELADATOK
//
//  1. TIPUS: meglevo adatszerkezet bovitese -> a metodust az EREDETI osztalyba kell irni
//  2. TIPUS: leszarmazott osztaly -> ugyanabba a fajlba es nevterbe, mint az os
//
// Recept a 2. tipushoz:
//   1) az osben a felulirando metodus legyen: virtual
//   2) ha a leszarmazott nem latja a mezot: private -> protected
//   3) a leszarmazottban: override, ellenorzes, aztan base.Metodus(...)
// =========================================================================================

/*
// =========================================================================================
// 1. TIPUS - BOVITESEK
// =========================================================================================

// -----------------------------------------------------------------------------------------
// FaHalmaz<T> bovitesek  ->  05_BinarisKeresoFa.cs, a FaHalmaz<T> osztalyba
// -----------------------------------------------------------------------------------------

        // Magassag: ures fa = 0, egy csucs = 1
        // JEGYZET: a fa fogalmai (magasság, levél): 6.1.1 "Alapvető fogalmak" - PDF 138. old.
        public int Magassag()
        {
            return ReszfaMagassag(gyoker);
        }

        protected static int ReszfaMagassag(FaElem<T>? p)
        {
            if (p == null) return 0;
            return 1 + Math.Max(ReszfaMagassag(p.bal), ReszfaMagassag(p.jobb));
        }

        // Legkisebb elem: a legbaloldalibb csucs
        // JEGYZET: hasonló ötlet: 14.8. Algoritmus "Adott gyökerű (rész)fa legkisebb tartalma" - PDF 378. old.
        public T Min()
        {
            if (gyoker == null) throw new NincsElemKivetel();
            FaElem<T> p = gyoker;
            while (p.bal != null) p = p.bal;
            return p.tart;
        }

        // Legnagyobb elem: a legjobboldalibb csucs
        // JEGYZET: hasonló ötlet: 14.9. Algoritmus "Adott gyökerű (rész)fa legnagyobb tartalma" - PDF 378. old.
        public T Max()
        {
            if (gyoker == null) throw new NincsElemKivetel();
            FaElem<T> p = gyoker;
            while (p.jobb != null) p = p.jobb;
            return p.tart;
        }

        // Hany elem van a faban
        public int ElemekSzama()
        {
            return ReszfaElemekSzama(gyoker);
        }

        protected static int ReszfaElemekSzama(FaElem<T>? p)
        {
            if (p == null) return 0;
            return 1 + ReszfaElemekSzama(p.bal) + ReszfaElemekSzama(p.jobb);
        }

        // Hany level van (csucs gyerekek nelkul)
        public int LevelekSzama()
        {
            return ReszfaLevelekSzama(gyoker);
        }

        protected static int ReszfaLevelekSzama(FaElem<T>? p)
        {
            if (p == null) return 0;
            if (p.bal == null && p.jobb == null) return 1;
            return ReszfaLevelekSzama(p.bal) + ReszfaLevelekSzama(p.jobb);
        }

        // Hany elem kisebb a megadott erteknel
        // JEGYZET: keresés a fában: 6.5. Algoritmus - PDF 155. old.
        public int KisebbekSzama(T ertek)
        {
            return ReszfaKisebbekSzama(gyoker, ertek);
        }

        protected static int ReszfaKisebbekSzama(FaElem<T>? p, T ertek)
        {
            if (p == null) return 0;
            if (p.tart.CompareTo(ertek) < 0)
                // p kisebb: p + a teljes bal reszfa kisebb, a jobb reszfaban tovabb keresunk
                return 1 + ReszfaElemekSzama(p.bal) + ReszfaKisebbekSzama(p.jobb, ertek);
            else
                // p nem kisebb: csak balra lehetnek kisebbek
                return ReszfaKisebbekSzama(p.bal, ertek);
        }

        // InOrder bejaras publikusan (rendezett sorrend)
        // JEGYZET: 6.2. Algoritmus "Részfa „inorder” bejárása" - PDF 147. old.
        public void BejarInOrder(Action<T> muvelet)
        {
            ReszfaBejarasInOrder(gyoker, muvelet);
        }

// -----------------------------------------------------------------------------------------
// LancoltLista<T> bovitesek  ->  04_LancoltImplementacio.cs, a LancoltLista<T> osztalyba
// -----------------------------------------------------------------------------------------

        // A lanc helyben megforditasa harom mutatoval
        // JEGYZET: láncolás alapjai: 5.1.3 "Lánc felépítése" - PDF 99. old.
        public void Megfordit()
        {
            LancElem<T>? elozo = null;
            LancElem<T>? p = fej;
            while (p != null)
            {
                LancElem<T>? kov = p.kov; // megjegyezzuk, mert atirjuk
                p.kov = elozo;            // a nyil visszafele mutat
                elozo = p;
                p = kov;
            }
            fej = elozo; // a regi utolso lett az elso
        }

        // Az elso elofordulas indexe, -1 ha nincs
        public int Hanyadik(T ertek)
        {
            int i = 0;
            for (LancElem<T>? p = fej; p != null; p = p.kov)
            {
                if (object.Equals(p.tart, ertek)) return i;
                i++;
            }
            return -1;
        }

        // Az index. elem torlese
        // JEGYZET: törlés láncból: 5.8. Algoritmus - PDF 112. old.; 5.24. Algoritmus "Mutatott elem törlése" - PDF 133. old.
        public void TorolIndex(int index)
        {
            if (index < 0 || index >= Elemszam)
                throw new HibasIndexKivetel();

            if (index == 0)
            {
                fej = fej!.kov;
            }
            else
            {
                LancElem<T> elozo = ElemKeres(index - 1);
                elozo.kov = elozo.kov!.kov; // atugorjuk a torlendot
            }
            Elemszam--;
        }

// -----------------------------------------------------------------------------------------
// TombVerem<T>: tele tombnel kivetel helyett ketszeresere no
//   ->  03_TombImplementacio.cs, a TombVerem<T> Verembe metodusat ird at erre
// -----------------------------------------------------------------------------------------

        // JEGYZET: 4.5. Algoritmus + 4.16. Algoritmus "Tömb alapú lista kapacitásának növelése" - PDF 83. és 92. old.
        public void Verembe(T ertek)
        {
            if (n >= E.Length)
            {
                T[] uj = new T[E.Length * 2];
                for (int i = 0; i < n; i++) uj[i] = E[i];
                E = uj;
            }
            E[n] = ertek;
            n++;
        }

// -----------------------------------------------------------------------------------------
// TombSor<T>: tele tombnel ketszeresere no
//   ->  03_TombImplementacio.cs, a TombSor<T> Sorba metodusat ird at erre
// -----------------------------------------------------------------------------------------

        // JEGYZET: 4.11. Algoritmus + körkörös (4.1) képlet - PDF 86-88. old.
        public void Sorba(T ertek)
        {
            if (n >= E.Length)
            {
                T[] uj = new T[E.Length * 2];
                for (int i = 0; i < n; i++)
                    uj[i] = E[(e + i) % E.Length]; // e-tol indulva, korbe olvasva!
                E = uj;
                e = 0; // az uj tombben az elejen kezdodik
                u = n; // es rogton utana a szabad hely
            }
            E[u] = ertek;
            u = (u + 1) % E.Length;
            n++;
        }

// -----------------------------------------------------------------------------------------
// TombLista<T> bovitesek  ->  03_TombImplementacio.cs, a TombLista<T> osztalyba
// -----------------------------------------------------------------------------------------

        // Ket elem csereje (hibas indexnel a Kiolvas dobja a HibasIndexKivetel-t)
        // JEGYZET: 4.20-4.21. Algoritmus (Kiolvas/Módosít) - PDF 95. old.
        public void Csere(int i, int j)
        {
            T temp = Kiolvas(i);
            Modosit(i, Kiolvas(j));
            Modosit(j, temp);
        }

        // Sorrend megforditasa: az elejet a vegevel csereljuk, a kozepig
        public void Megfordit()
        {
            for (int i = 0; i < n / 2; i++)
            {
                T temp = E[i];
                E[i] = E[n - 1 - i];
                E[n - 1 - i] = temp;
            }
        }

        public bool Tartalmaz(T ertek)
        {
            for (int i = 0; i < n; i++)
                if (object.Equals(E[i], ertek)) return true;
            return false;
        }

// -----------------------------------------------------------------------------------------
// Szotar bovitesek  ->  06_Szotar.cs, a HasitoSzotarTulcsordulasiTerulettel<K, T> osztalyba
// -----------------------------------------------------------------------------------------

        // JEGYZET: 7.11. Algoritmus "Kulcs keresése túlcsordulási területtel..." - PDF 188. old.
        public bool Tartalmaz(K kulcs)
        {
            return KulcsKeres(kulcs) != null;
        }

        // Elemek szama: a tomb nem ures helyei + a tulcsordulasi lista
        public int Elemszam
        {
            get
            {
                int db = 0;
                for (int i = 0; i < E.Length; i++)
                    if (E[i] != null) db++;
                return db + U.Elemszam;
            }
        }

        // Minden kulcsra meghivja a muveletet (tomb + lista)
        public void KulcsokBejar(Action<K> muvelet)
        {
            for (int i = 0; i < E.Length; i++)
                if (E[i] != null) muvelet(E[i]!.kulcs);
            U.Bejar(x => muvelet(x.kulcs));
        }

// -----------------------------------------------------------------------------------------
// Graf bovitesek  ->  10_SulyozatlanGraf.cs, a CsucsmatrixSulyozatlanEgeszGraf osztalyba
// -----------------------------------------------------------------------------------------

        // Kifok: hany el indul a csucsbol (a csucs soraban az igazak)
        // JEGYZET: 12.2.2 "Tárolás csúcsmátrixban" - PDF 304. old.
        public int KiFok(int csucs)
        {
            int db = 0;
            for (int j = 0; j < n; j++)
                if (M[csucs, j]) db++;
            return db;
        }

        // Befok: hany el erkezik a csucsba (a csucs oszlopaban az igazak)
        public int BeFok(int csucs)
        {
            int db = 0;
            for (int i = 0; i < n; i++)
                if (M[i, csucs]) db++;
            return db;
        }

        public void ElTorol(int honnan, int hova)
        {
            if (!M[honnan, hova]) throw new NincsElKivetel();
            M[honnan, hova] = false;
        }

        // Iranyitatlan el = ket iranyitott el
        public void IranyitatlanEl(int a, int b)
        {
            UjEl(a, b);
            UjEl(b, a);
        }

        // Elerheto-e hova a honnan csucsbol (szelessegi bejarassal)
        // JEGYZET: 12.1. Algoritmus "Gráf szélességi bejárása" - PDF 308. old.
        public bool Elerheto(int honnan, int hova)
        {
            return GrafBejarasok.SzelessegiBejaras(this, honnan, x => { }).Eleme(hova);
        }


// =========================================================================================
// 2. TIPUS - LESZARMAZOTT OSZTALYOK
// =========================================================================================

    // Sajat kivetelek (abba a fajlba, ahova a feladat kerul)
    public class FeltetelNemTeljesul : Exception { }
    public class MarLetezikKivetel : Exception { }
    public class RendezettsegSerulKivetel : Exception { }

// -----------------------------------------------------------------------------------------
// KorlatosVerem: legfeljebb maxMeret elem  ->  04_LancoltImplementacio.cs
// (az osben Verembe es Verembol: virtual - ez nalad mar megvan)
// -----------------------------------------------------------------------------------------

    // JEGYZET: öröklés: 1.4.4 "Öröklés" - PDF 29. old.; 5.11-5.12. Algoritmus - PDF 116-117. old.
    public class KorlatosVerem<T> : LancoltVerem<T>
    {
        private int maxMeret;
        private int db; // hany elem van most benne

        public KorlatosVerem(int maxMeret)
        {
            this.maxMeret = maxMeret;
            db = 0;
        }

        public override void Verembe(T ertek)
        {
            if (db >= maxMeret) throw new NincsHelyKivetel();
            base.Verembe(ertek);
            db++;
        }

        public override T Verembol()
        {
            T ertek = base.Verembol(); // ures veremnel az os dobja a NincsElemKivetel-t
            db--;
            return ertek;
        }
    }

// -----------------------------------------------------------------------------------------
// KorlatosSor: ugyanez sorra  ->  04_LancoltImplementacio.cs
// -----------------------------------------------------------------------------------------

    public class KorlatosSor<T> : LancoltSor<T>
    {
        private int maxMeret;
        private int db;

        public KorlatosSor(int maxMeret)
        {
            this.maxMeret = maxMeret;
            db = 0;
        }

        public override void Sorba(T ertek)
        {
            if (db >= maxMeret) throw new NincsHelyKivetel();
            base.Sorba(ertek);
            db++;
        }

        public override T Sorbol()
        {
            T ertek = base.Sorbol();
            db--;
            return ertek;
        }
    }

// -----------------------------------------------------------------------------------------
// SzamlaloVerem: kivulrol olvashato Darab  ->  04_LancoltImplementacio.cs
// -----------------------------------------------------------------------------------------

    public class SzamlaloVerem<T> : LancoltVerem<T>
    {
        public int Darab { get; private set; }

        public override void Verembe(T ertek)
        {
            base.Verembe(ertek);
            Darab++;
        }

        public override T Verembol()
        {
            T ertek = base.Verembol();
            Darab--;
            return ertek;
        }
    }

// -----------------------------------------------------------------------------------------
// FeltetelesFaHalmaz: a minta ZH 2. feladatanak parja fara  ->  05_BinarisKeresoFa.cs
// (az osben Beszur: virtual - ez nalad mar megvan)
// -----------------------------------------------------------------------------------------

    // JEGYZET: függvényreferencia: 2.4.3 - PDF 59. old.; 6.8. Algoritmus - PDF 158. old.
    public class FeltetelesFaHalmaz<T> : FaHalmaz<T> where T : IComparable
    {
        private Predicate<T> feltetel;

        public FeltetelesFaHalmaz(Predicate<T> feltetel)
        {
            this.feltetel = feltetel;
        }

        public override void Beszur(T ertek)
        {
            if (!feltetel(ertek)) throw new FeltetelNemTeljesul();
            base.Beszur(ertek);
        }

        // Csak akkor csereli le a feltetelt, ha minden meglevo elem megfelel neki
        public void FelteteltModosit(Predicate<T> ujFeltetel)
        {
            Bejar(x => { if (!ujFeltetel(x)) throw new FeltetelNemTeljesul(); });
            feltetel = ujFeltetel;
        }
    }

// -----------------------------------------------------------------------------------------
// EgyediLancoltLista: nem enged duplikatumot  ->  04_LancoltImplementacio.cs
// -----------------------------------------------------------------------------------------

    public class EgyediLancoltLista<T> : LancoltLista<T>
    {
        // Van-e mar ilyen ertek (a Bejar-ral nezzuk vegig)
        public bool Tartalmaz(T ertek)
        {
            bool van = false;
            Bejar(x => { if (object.Equals(x, ertek)) van = true; });
            return van;
        }

        // A Hozzafuz is a Beszur-t hivja, ezert eleg ezt felulirni
        public override void Beszur(int index, T ertek)
        {
            if (Tartalmaz(ertek)) throw new MarLetezikKivetel();
            base.Beszur(index, ertek);
        }

        // Modositasnal csak akkor hiba, ha MASIK indexen mar szerepel
        public override void Modosit(int index, T ertek)
        {
            if (!object.Equals(Kiolvas(index), ertek) && Tartalmaz(ertek))
                throw new MarLetezikKivetel();
            base.Modosit(index, ertek);
        }
    }

// -----------------------------------------------------------------------------------------
// EgyediTombLista: ugyanez TombListaval  ->  03_TombImplementacio.cs
// (az osben: E es n -> protected; Beszur es Modosit -> virtual)
// -----------------------------------------------------------------------------------------

    public class EgyediTombLista<T> : TombLista<T>
    {
        public bool Tartalmaz(T ertek)
        {
            for (int i = 0; i < n; i++)
                if (object.Equals(E[i], ertek)) return true;
            return false;
        }

        public override void Beszur(int index, T ertek)
        {
            if (Tartalmaz(ertek)) throw new MarLetezikKivetel();
            base.Beszur(index, ertek);
        }

        public override void Modosit(int index, T ertek)
        {
            if (!object.Equals(Kiolvas(index), ertek) && Tartalmaz(ertek))
                throw new MarLetezikKivetel();
            base.Modosit(index, ertek);
        }
    }

// -----------------------------------------------------------------------------------------
// NaplozoLancoltLista: szamolja a modosito muveleteket  ->  04_LancoltImplementacio.cs
// -----------------------------------------------------------------------------------------

    public class NaplozoLancoltLista<T> : LancoltLista<T>
    {
        public int ModositasokSzama { get; private set; }

        // A Hozzafuz a Beszur-t hivja, igy azt is (egyszer) szamolja
        public override void Beszur(int index, T ertek)
        {
            base.Beszur(index, ertek);
            ModositasokSzama++;
        }

        public override void Modosit(int index, T ertek)
        {
            base.Modosit(index, ertek);
            ModositasokSzama++;
        }

        public override void Torol(T ertek)
        {
            base.Torol(ertek);
            ModositasokSzama++;
        }
    }

// -----------------------------------------------------------------------------------------
// RendezettLancoltLista: a Hozzafuz mindig a helyere szur be  ->  04_LancoltImplementacio.cs
// -----------------------------------------------------------------------------------------

    // JEGYZET: 5.21. Algoritmus "Rendezett láncolt listába új elem beszúrása" - PDF 127. old.; 5.20 - PDF 125. old.
    public class RendezettLancoltLista<T> : LancoltLista<T> where T : IComparable
    {
        public override void Hozzafuz(T ertek)
        {
            // megkeressuk az elso nagyobb elem helyet
            int index = 0;
            LancElem<T>? p = fej;
            while (p != null && p.tart.CompareTo(ertek) <= 0)
            {
                index++;
                p = p.kov;
            }
            base.Beszur(index, ertek); // base! a sajat Beszur kivetelt dobna
        }

        // Tetszoleges helyre nem szabad beszurni / atirni, mert elrontana a sorrendet
        public override void Beszur(int index, T ertek)
        {
            throw new RendezettsegSerulKivetel();
        }

        public override void Modosit(int index, T ertek)
        {
            throw new RendezettsegSerulKivetel();
        }
    }

// -----------------------------------------------------------------------------------------
// VisszavonhatoLancoltLista: a torolt ertekeket verembe menti  ->  04_LancoltImplementacio.cs
// -----------------------------------------------------------------------------------------

    // JEGYZET: 5.8. Algoritmus (törlés) - PDF 112. old.; láncolt verem 5.11-5.12 - PDF 116-117. old.
    public class VisszavonhatoLancoltLista<T> : LancoltLista<T>
    {
        private Verem<T> toroltek = new LancoltVerem<T>(); // sajat verem, nem beepitett!

        public override void Torol(T ertek)
        {
            int elotte = Elemszam;
            base.Torol(ertek);
            if (Elemszam < elotte)          // tenyleg torolt valamit
                toroltek.Verembe(ertek);
        }

        // Az utoljara torolt erteket visszafuzi a lista vegere
        public void Visszavon()
        {
            if (toroltek.Ures) throw new NincsElemKivetel();
            Hozzafuz(toroltek.Verembol());
        }
    }
*/
