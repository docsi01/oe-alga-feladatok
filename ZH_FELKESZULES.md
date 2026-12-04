# ALGA – feladatok magyarázata és ZH felkészülés

> A ZH lényege (a minta alapján): **60 perc**, a saját heti megoldásaidat kell **módosítani / bővíteni**,
> beépített gyűjtemény (List, Dictionary, stb.) **TILOS**, a megadott neveket **betűre pontosan** kell követni.
> **A ZH témája: az 1–10. feladat** (11–13. nem jön).
> 📖 Részletes, példákkal végigkövetett magyarázat hetenként: [HETI_FELADATOK_RESZLETESEN.md](HETI_FELADATOK_RESZLETESEN.md)
> 📚 A féléves jegyzet (aa.pdf) használata, oldal-index, pszeudokód→C#: [ZH_JEGYZET_TIPPEK.md](ZH_JEGYZET_TIPPEK.md)
> Tipikusan két feladat: (1) egy meglévő adatszerkezet módosítása, (2) egy **leszármazott osztály** készítése öröklődéssel.

---

## 0. C# alapok, amik minden ZH-feladatban előjönnek

| Fogalom | Mit jelent | Példa a kódodból |
|---|---|---|
| Generikus osztály | `T` típusparaméter, bármilyen típussal működik | `TombVerem<T>` |
| Megszorítás (`where`) | Mit kell tudnia a `T`-nek | `where T : IComparable` (FaHalmaz) |
| Interfész megvalósítás | Az ADT.cs-ben lévő szerződés | `class LancoltSor<T> : Sor<T>` |
| Öröklődés + `base(...)` | Ős konstruktor hívása | `FuggoFeladatTarolo(int meret) : base(meret)` |
| `virtual` / `override` | Felülírható ős metódus | `MindentVegrehajt` |
| `base.Metodus()` | Az ős verziójának meghívása felülíráskor | ZH 2. feladat: `base.Beszur(index, ertek)` |
| Láthatóság | `private` csak az osztály, `protected` a leszármazott is, `public` mindenki | `protected T[] tarolo` |
| Függvényreferencia | `Func<bemenet, kimenet>` / `Action<T>` / `Predicate<T>` | `Func<T,bool> feltetel` |
| Lambda | Névtelen függvény | `x => x % 2 == 0` |
| Saját kivétel | `class Valami : Exception { }` | `TaroloMegteltKivetel` |

**`Func<T,bool>` vs `Predicate<T>`**: mindkettő „T → bool”. A feladat „függvény<T→logikai>”-t ír, bármelyik jó, de
légy következetes (a mintamegoldás `Predicate<T>`-t használ).

**A leggyakoribb ZH-hiba:** az ős metódusa nem `virtual`, ezért az `override` nem fordul.
Ilyenkor az ősben írd át `public void X(...)` → `public virtual void X(...)`. Ha a leszármazottnak kell egy mező,
ami az ősben `private`, akkor azt `protected`-re kell állítani („minimális módosítás”).

---

## 1. hét – Imperatív paradigma (`Paradigmak/01_ImperativParadigma.cs`)

- **`IVegrehajthato`**: interfész egy `Vegrehajtas()` metódussal.
- **`FeladatTarolo<T> where T : IVegrehajthato`**: fix méretű tömb (`tarolo`) + darabszám (`n`).
  - `Felvesz`: ha `n < tarolo.Length`, beteszi `tarolo[n]`-be és `n++`; különben `TaroloMegteltKivetel`.
  - `MindentVegrehajt` (`virtual`!): végigmegy `0..n-1`-en, és meghívja a `Vegrehajtas()`-t.
- **`IFuggo`**: csak olvasható `bool FuggosegTeljesul { get; }` tulajdonság.
- **`FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo`**: `override MindentVegrehajt` – csak akkor hajtja végre, ha `FuggosegTeljesul` igaz. A konstruktor `: base(meret)`.
- **Bejáró (`FeladatTaroloBejaro<T> : IEnumerator<T>`)**: így tudsz `foreach`-elni rajta.
  - `aktualisIndex` kezdetben **-1** (a `foreach` először `MoveNext()`-et hív!).
  - `MoveNext()`: `aktualisIndex++; return aktualisIndex < n;`
  - `Current`: `tarolo[aktualisIndex]`; `Reset()`: vissza -1-re.
  - A tároló `GetEnumerator()`-a adja vissza a bejárót (ez az „IBejárható”).

## 2. hét – Funkcionális paradigma (`02_FunkcionalisParadigma.cs`)

- **`FeltetelesFeladatTarolo<T> : FeladatTarolo<T>`**: `FeltetelesVegrehajtas(Func<T,bool> feltetel)` – csak azokra hívja a `Vegrehajtas`-t, amelyekre `feltetel(elem)` igaz. **Ez a ZH 2. feladatának ősmintája** (függvényt kapunk paraméterként és meghívjuk).
- **`BejaroFeltetel`** tulajdonság: ha `null`, akkor „mindig igaz” lambdát adunk: `BejaroFeltetel ?? (x => true)`.
- **`FeltetelesFeladatTaroloBejaro`**: a `MoveNext` addig lép előre, amíg nem talál a feltételnek megfelelő elemet.
- A `GetEnumerator` itt `new` kulcsszóval van elrejtve (nem override), mert az ősben nem virtual.

## 3. hét – Tömbös implementációk (`03_TombImplementacio.cs`)

- **`TombVerem<T>`** (LIFO): `E[n]`-be teszünk, `E[n-1]`-ből veszünk. Tele → `NincsHelyKivetel`, üres → `NincsElemKivetel`.
- **`TombSor<T>`** (FIFO) **körkörös tömbbel**: `e` = első elem indexe, `u` = következő szabad hely, `n` = darab.
  Léptetés: `u = (u + 1) % E.Length` – így a tömb „körbeér”.
- **`TombLista<T>`**: dinamikusan növő tömb – ha betelt, **kétszer akkora** új tömb + átmásolás (`Noveles()`).
  - `Beszur(index)`: az elemeket egyel jobbra tolja hátulról előre, aztán beír. Index `0..n` érvényes!
  - `Kiolvas/Modosit`: index `0..n-1`, különben `HibasIndexKivetel`.
  - `Torol(ertek)`: **minden** előfordulást töröl, balra tolással.

## 4. hét – Láncolt implementációk (`04_LancoltImplementacio.cs`)

- **`LancElem<T>`**: `tart` (adat) + `kov` (következő elem, lehet `null`).
- **`LancoltVerem`**: minden a `fej`-en történik: `Verembe` → `fej = new LancElem(ertek, fej)`; `Verembol` → `fej = fej.kov`. O(1).
- **`LancoltSor`**: `fej` + `vege`. Beszúrás a végére (`vege.kov = uj; vege = uj`), kivétel az elejéről. Ha kiürül, `vege = null` is!
- **`LancoltLista`**: `ElemKeres(index)` privát segédfüggvény lépked `index`-szer a `kov`-on.
  - `Beszur(0, x)` → új fej; különben az `index-1`-edik elem után fűzi be.
  - `Hozzafuz(x)` = `Beszur(Elemszam, x)`. **Figyelem ZH-n:** ha a leszármazottban a `Beszur`-t és a `Hozzafuz`-t is felülírod, a `base.Hozzafuz` belül a (felülírt) `Beszur`-t hívja → kétszer ellenőriz. Ez nem hiba, csak tudj róla.
  - `Torol(ertek)`: `p` (aktuális) és `e` (előző) mutatóval; ha `e == null`, a fejet kell átállítani.
- **`LancoltListaBejaro`**: `aktualisElem` a `fej`-ről indul, `MoveNext` → `aktualisElem.kov`.

## 5. hét – Bináris keresőfa (`05_BinarisKeresoFa.cs`) ⭐ ZH 1. feladat

Szabály: **bal részfa < csúcs < jobb részfa**. Az összehasonlítás `p.tart.CompareTo(ertek)`:
`> 0` → balra, `< 0` → jobbra, `== 0` → megtaláltuk.

- **Rekurzív minta**: a publikus metódus a gyökérrel hívja a statikus rekurzív segédet, és **visszaírja** az eredményt:
  ```csharp
  public void Beszur(T ertek) { gyoker = ReszfabaBeszur(gyoker, ertek); }
  ```
  A segédfüggvény az (esetleg megváltozott) részfa gyökerét adja vissza. Ezért működik az, hogy `p.bal = ReszfabaBeszur(p.bal, ertek)`.
- **`ReszfabaBeszur`**: ha `p == null` → új levél; ha az elem már bent van → nem csinál semmit (halmaz!).
- **`ReszfabolTorol`** – 3 eset:
  1. nincs bal gyerek → `p = p.jobb`
  2. nincs jobb gyerek → `p = p.bal`
  3. két gyerek → `KetGyerekesTorles(p, p.bal)`: megkeresi a **bal részfa legjobboldalibb** elemét (a törlendő „megelőzőjét”), annak tartalmát átmásolja `e.tart`-ba, és azt a csúcsot kivágja (`return p.bal`).
  - Nem létező elem → `NincsElemKivetel`.
- **Bejárások**: PreOrder (gyökér, bal, jobb), **InOrder (bal, gyökér, jobb → rendezett sorrend!)**, PostOrder (bal, jobb, gyökér).

## 6. hét – Hasító szótár (`06_Szotar.cs`)

- `E` tömb (`SzotarElem<K,T>[]`) + `U` túlcsordulási **láncolt lista** + `h` hasítófüggvény.
- `h = x => Math.Abs(hasitoFuggveny(x)) % E.Length` → mindig érvényes tömbindex (az `Abs` a negatív `GetHashCode` miatt kell).
- 1 paraméteres konstruktor: `: this(meret, x => x.GetHashCode())` (konstruktor-láncolás).
- `KulcsKeres`: először `E[h(kulcs)]`, ha nem az, akkor végignézi `U`-t. Nincs → `null`.
- `Beir`: ha van ilyen kulcs → felülírja; ha nincs és `E[h]` üres → oda; különben `U.Hozzafuz`.
- `Kiolvas` / `Torol`: ha nincs → `HibasKulcsKivetel`.

## 7. hét – Nyers erő (`Optimalizalas/07_NyersEro.cs`)

- **0-1 hátizsák**: `n` tárgy, `w[i]` súly, `p[i]` érték, `Wmax` kapacitás. Minden tárgy vagy bent van, vagy nincs (`bool[] pakolas`).
- `HatizsakProblema`: `OsszSuly`, `OsszErtek`, `Ervenyes` (súly ≤ Wmax).
- `NyersEro<T>`: általános – `generator(i)` legyártja az i. megoldást (1-től m-ig), `josag(x)` értékeli, a legjobbat adja vissza.
- `Generator(i)`: az `i-1` szám **bináris alakja** a pakolás (j. bit = j. tárgy). Így 2ⁿ megoldás van (`1 << n`).
- `Josag`: érvénytelen → -1, egyébként az összérték.

## 8. hét – Dinamikus programozás (`08_DinamikusProgramozas.cs`)

- `F[t, h]` = a legjobb érték az **első t tárggyal**, **h kapacitással**. Méret: `(n+1) × (Wmax+1)`.
- Képlet: ha a t. tárgy nem fér (`h < w[t]`) → `F[t-1,h]`; különben `max(F[t-1,h], F[t-1,h-w[t]] + p[t])` (vagy kihagyom, vagy beteszem).
- **Indexelés**: a tömbben `w[t-1]`, mert a táblázat 1-től számolja a tárgyakat, a tömb 0-tól.
- Optimális érték: `F[n, Wmax]`.
- Optimális megoldás visszafejtése: hátulról, ha `F[t,h] != F[t-1,h]`, akkor a t. tárgy bent van, és `h -= w[t-1]`.

## 9. hét – Visszalépéses keresés (`09_VisszalepesesKereses.cs`)

- Szintenként (`szint` = tárgy sorszáma) kipróbálja a részmegoldásokat (`R[szint,i]` → `true`/`false`).
- `ft` – önmagában választható-e; `fk` – az eddigiekkel együtt választható-e (itt: nem lépi túl a súlyt).
- Ha elértük az utolsó szintet → összevetjük az eddigi legjobbal (`O`), különben mélyebbre megyünk (rekurzió).
- `ref bool van, ref T[] O` – a `ref` azért kell, hogy a rekurzióban módosított érték „kijöjjön”.
- **Szétválasztás és korlátozás**: `override Backtrack` + `fb` felső becslés: ha
  `jelenlegi érték + fb ≤ eddigi legjobb`, akkor **nem érdemes** tovább menni (levágjuk az ágat).

> ℹ️ A 9. feladat 4 tesztje (lépésszám 62 / 618) szándékosan piros marad: a GitHubos ellenőrző hibás,
> a megoldás maga rendben van. Ne ijedj meg tőle ZH közben, ha `dotnet test`-et futtatsz.

## 10. hét – Súlyozatlan gráf (`10_SulyozatlanGraf.cs`)

- Csúcsok: `0..n-1` egészek. **Csúcsmátrix**: `M[honnan, hova] == true`, ha van él.
- `EgeszGrafEl : IComparable` – azért kell, mert `FaHalmaz`-ba tesszük (a keresőfának tudnia kell összehasonlítani). Előbb `Honnan`, egyenlőség esetén `Hova` szerint.
- **Szélességi bejárás (BFS)**: **sor** + feldolgozott halmaz `F`. Kivesz, feldolgoz, a még nem látott szomszédokat sorba teszi.
- **Mélységi bejárás (DFS)**: **rekurzió** – beteszi `F`-be, feldolgozza, majd minden nem látott szomszédra rekurzívan hívja magát.

---

> ⚠️ **A 11–13. hét anyaga NEM lesz a ZH-ban** (csak az első 10 feladatból jöhet kérdés). Csak a teljesség kedvéért van itt.

## 11. hét – Kupac (`11_Kupac.cs`)

- Teljes bináris fa tömbben. **0-tól indexelve**: `Bal(i) = 2i+1`, `Jobb(i) = 2i+2`, `Szulo(i) = (i-1)/2`.
- `nagyobbPrioritas(a, b)` – függvényként kapja, így ugyanaz a kód lehet max- vagy min-kupac.
- `Kupacol(i)` (lebillegtetés): ha valamelyik gyerek nagyobb prioritású, csere és rekurzió lefelé.
- `KupacotEpit()`: `n/2-1`-től visszafelé 0-ig mindenkit kupacol.
- `KupacRendezes`: az első (max) elemet a végére cseréli, `n--`, `Kupacol(0)` → növekvő sorrend.
- `KupacPrioritasosSor`: `Sorba` → végére + `KulcsotFelvisz` (felfelé buborékol); `Sorbol` → első kivétele, utolsót előre, `Kupacol(0)`; `Frissit` → megkeresi, felvisz + kupacol.

## 12–13. hét – Súlyozott gráf (`12_SulyozottGraf.cs`)

- `M` mátrix `float`, **`NaN` = nincs él** (`float.IsNaN(...)`). `Suly` nem létező élre → `NincsElKivetel`.
- `SulyozottEgeszGrafEl : EgeszGrafEl` – örökli a `Honnan/Hova`-t és az összehasonlítást, plusz `Suly`.
- **Dijkstra**: `L` szótár (távolságok, kezdetben ∞, start = 0), prioritásos sor a legkisebb `L` szerint.
  Kivesz `u`-t, minden szomszéd `x`-re: ha `L[u] + suly(u,x) < L[x]` → frissít.
- **Prim**: mint a Dijkstra, de `K[x]` = a legolcsóbb él, amivel `x`-et be lehet kötni; `P[x]` = melyik csúcson át. `F` halmaz mutatja, mi van még a sorban.
- **Kruskal**: élek súly szerint növekvőben; ha az él két vége **különböző komponensben** van, felvesszük és a két komponenst összevonjuk.

---

# ZH FELKÉSZÜLÉS

## A minta ZH megoldása a TE kódodra szabva

A kapott `mintaZH_megoldas.txt` nem 100%-ban illik a te kódodhoz (`Kereses` metódust hív, és a `Darab`-ból hiányzik egy `{`).
Ezért itt a te kódodhoz illő változat. ✅ A kódod már elő van készítve: a `FaHalmaz`-ban van `ReszfaKeres`, a
`LancoltLista` módosító metódusai pedig már `virtual`-ok.

### 1. feladat – `05_BinarisKeresoFa.cs`

```csharp
public class FaElem<T> where T : IComparable
{
    public T tart;
    public FaElem<T> bal;
    public FaElem<T> jobb;
    public int darab = 1;                         // (1) új mező, kezdőérték 1
    // konstruktor változatlan
}

// ReszfabaBeszur – az if/else if lánc végére:
else
{
    p.darab++;                                    // (2) már létezik → darab++
}

// ReszfabolTorol – a "megtaláltuk" ág (cmp == 0) átírva:
else if (cmp < 0) { p.jobb = ReszfabolTorol(p.jobb, ertek); }
else
{
    p.darab--;                                    // (3) i.
    if (p.darab == 0)                             // (3) ii. csak ekkor törlünk ténylegesen
    {
        if (p.bal == null)       p = p.jobb;
        else if (p.jobb == null) p = p.bal;
        else                     p.bal = KetGyerekesTorles(p, p.bal);
    }
}

// KetGyerekesTorles – a tartalommal együtt a darabot is át kell vinni!
else
{
    e.tart = p.tart;
    e.darab = p.darab;                            // <- könnyű elfelejteni!
    return p.bal;
}

// (5) Darab metódus
public int Darab(T ertek)
{
    FaElem<T>? p = ReszfaKeres(gyoker, ertek);   // a meglévő segédfüggvény
    if (p == null) return 0;                      // nincs a fában
    return p.darab;
}
```

**Miért kell `e.darab = p.darab`?** Két gyerekes törlésnél nem a csúcsot töröljük, hanem a megelőző elem
tartalmát „másoljuk rá”. Ha csak a `tart`-ot másolod, a régi darabszám marad a csúcsban → rossz eredmény.

### 2. feladat – `04_LancoltImplementacio.cs`

Az ősben (`LancoltLista<T>`) a `Beszur`, `Hozzafuz`, `Modosit` már **`virtual`** (ha egy másik feladatnál valami még nem az, így kell átírni):
```csharp
public virtual void Modosit(int index, T ertek) { ... }
public virtual void Hozzafuz(T ertek) { ... }
public virtual void Beszur(int index, T ertek) { ... }
```

Utána ugyanabba a fájlba, ugyanabba a névtérbe:
```csharp
public class FeltetelNemTeljesul : Exception { }

public class FeltetelesLancoltLista<T> : LancoltLista<T>
{
    private Predicate<T> feltetel;                       // (2)

    public FeltetelesLancoltLista(Predicate<T> feltetel)  // (2) base() automatikusan hívódik
    {
        this.feltetel = feltetel;
    }

    public override void Beszur(int index, T ertek)       // (3)+(2)
    {
        if (!feltetel(ertek)) throw new FeltetelNemTeljesul();
        base.Beszur(index, ertek);
    }

    public override void Hozzafuz(T ertek)
    {
        if (!feltetel(ertek)) throw new FeltetelNemTeljesul();
        base.Hozzafuz(ertek);
    }

    public override void Modosit(int index, T ertek)
    {
        if (!feltetel(ertek)) throw new FeltetelNemTeljesul();
        base.Modosit(index, ertek);
    }

    public void FelteteltModosit(Predicate<T> ujFeltetel)  // (4)
    {
        Bejar(x => { if (!ujFeltetel(x)) throw new FeltetelNemTeljesul(); });
        feltetel = ujFeltetel;      // csak akkor jut ide, ha nem dobott kivételt
    }
}
```

**Trükk a `FelteteltModosit`-ban:** a `Bejar` minden elemre lefuttatja a lambdát; ha bármelyik nem felel meg,
a kivétel „kiugrik” a `Bejar`-ból és a metódusból is, így a `feltetel = ujFeltetel` sor nem fut le.

> 💡 Gyakorlásként **csináld meg ezt a ZH-t magad** a repóban (a kódodban még nincs benne), majd ellenőrizd
> a `Sandbox/Program.cs`-ben a mintamegoldás tesztjével. Időzíts 60 percet!

---

## Gyakorló feladatok (ZH-stílusban)

A minta alapján a ZH-n mindig **egy meglévő osztályt kell módosítani** és/vagy **egy leszármazottat írni**.
Ezek alapján várható feladattípusok:

### A) Adatszerkezet bővítése
1. **FaHalmaz** – `int Magassag()` (rekurzívan: `1 + max(bal, jobb)`, üres fa = 0).
2. **FaHalmaz** – `T Minimum()` / `T Maximum()` (legbaloldalibb / legjobboldalibb elem; üres fa → `NincsElemKivetel`).
3. **FaHalmaz** – `int ElemekSzama()` rekurzívan; `void BejarInOrder(Action<T> muvelet)` publikusan.
4. **LancoltLista** – `void Megfordit()` (a láncot helyben megfordítani 3 mutatóval: `elozo`, `p`, `kov`).
5. **LancoltLista** – `int Hanyadik(T ertek)` (első előfordulás indexe, -1 ha nincs).
6. **TombLista** – `void Csere(int i, int j)` hibás indexre `HibasIndexKivetel`.
7. **HasitoSzotar** – `bool Tartalmaz(K kulcs)` (a `KulcsKeres`-t használva!).
8. **Súlyozatlan gráf** – `int KiFok(int csucs)`, `int BeFok(int csucs)`, `void ElTorol(int honnan, int hova)`.

### B) Leszármazott osztály (öröklődés + override)
9. **`KorlatosLancoltVerem<T> : LancoltVerem<T>`** – konstruktorban kap egy `maxMeret`-et; ha tele van,
   `Verembe` dobjon `NincsHelyKivetel`-t. (Kell: `virtual Verembe`, és egy saját darabszámláló, amit `Verembol`-nál is csökkenteni kell → az is `virtual`!)
10. **`NaplozoLancoltLista<T> : LancoltLista<T>`** – számolja, hányszor hívták a `Beszur`/`Torol` metódust (`public int ModositasokSzama { get; private set; }`).
11. **`EgyediTombLista<T> : TombLista<T>`** – a `Hozzafuz`/`Beszur` ne engedjen duplikátumot (saját kivétel: `MarLetezikKivetel`).
12. **`FeltetelesFaHalmaz<T> : FaHalmaz<T>`** – a minta 2. feladatának párja: `Beszur` csak akkor szúr be, ha `feltetel(ertek)` igaz. (Kell: `virtual Beszur` a `FaHalmaz`-ban; a `Bejar` segít a `FelteteltModosit`-ban.)

### Gyors „megoldókulcs” a 9-eshez (minta az öröklődéses feladatokhoz)
```csharp
// LancoltVerem-ben: public virtual void Verembe(...), public virtual T Verembol()
public class KorlatosLancoltVerem<T> : LancoltVerem<T>
{
    private int maxMeret;
    private int db;

    public KorlatosLancoltVerem(int maxMeret) { this.maxMeret = maxMeret; db = 0; }

    public override void Verembe(T ertek)
    {
        if (db >= maxMeret) throw new NincsHelyKivetel();
        base.Verembe(ertek);
        db++;
    }

    public override T Verembol()
    {
        T ertek = base.Verembol();   // ha üres, az ős dobja a NincsElemKivetel-t
        db--;
        return ertek;
    }
}
```

---

## ZH-ellenőrzőlista (nyomtasd ki fejben 🙂)

- [ ] Pontosan a feladatban szereplő **nevek** (ékezet nélkül!): `darab`, `Darab`, `feltetel`, `FeltetelNemTeljesul`…
- [ ] Ugyanabban a **fájlban és névtérben** (`OE.ALGA.Adatszerkezetek`).
- [ ] Ős metódus **`virtual`**, leszármazottban **`override`**, és **`base.Metodus(...)`**-szal hívod az őst (ne másold le a kódját!).
- [ ] Ha a leszármazott nem látja a mezőt → `private` → `protected`.
- [ ] Saját kivétel: `public class X : Exception { }`.
- [ ] **Nincs** `List<>`, `Dictionary<>`, LINQ – csak a saját osztályaid.
- [ ] A változtatás után **minden régi teszt** is zöld legyen (kivéve a 9. feladat 4 ismert piros tesztjét): `dotnet test` (a régi viselkedés ne romoljon el!).
- [ ] Gyors próba a `Sandbox/Program.cs`-ben, `Console.WriteLine`-nal.
- [ ] A végén a **teljes mappát** tömörítsd `.zip`-be.

### Tesztek futtatása
```powershell
dotnet test Tesztek/Tesztek.csproj
```
Csak egy hét tesztjei (pl. 5. hét):
```powershell
dotnet test Tesztek/Tesztek.csproj --filter "FullyQualifiedName~FaHalmazTesztek"
```
