# A heti feladatok részletesen (1–10. hét)

Minden hétnél ugyanaz a felépítés:
1. **Mit kért a feladat?** – röviden, a leírás alapján
2. **Az ötlet** – miért így működik
3. **A kódod lépésről lépésre** – a te megoldásodból
4. **Példa futás** – papíron végigkövetve
5. **Mire figyelj / mit kérdezhetnek ZH-n**

> A 11–13. hét (kupac, súlyozott gráf) nem lesz a ZH-ban, ezért azok a végén csak röviden szerepelnek.

---

## 1. hét – Imperatív paradigma
📁 `ALGA/Paradigmak/01_ImperativParadigma.cs` · névtér: `OE.ALGA.Paradigmak`

### Mit kért a feladat?
Egy **feladattárolót**: egy tömböt, amibe „végrehajtható” dolgokat lehet tenni, és egyszerre mindet le lehet futtatni.
Utána egy olyan változatot, ami csak azokat futtatja, amiknek „teljesül a függősége”, végül egy **bejárót**, hogy
`foreach`-csel végig lehessen menni rajta.

### Az ötlet
- Az **interfész** egy „szerződés”: aki megvalósítja az `IVegrehajthato`-t, annak **biztosan** van `Vegrehajtas()` metódusa.
- A tároló **generikus** (`FeladatTarolo<T>`), de a `where T : IVegrehajthato` megszorítás miatt a fordító tudja, hogy
  a `T`-n hívható a `Vegrehajtas()`. Megszorítás nélkül a `tarolo[i].Vegrehajtas()` sor nem fordulna le!

### A kódod lépésről lépésre

**Interfészek és kivétel:**
```csharp
public interface IVegrehajthato { void Vegrehajtas(); }
public interface IFuggo { bool FuggosegTeljesul { get; } }   // csak olvasható tulajdonság = csak get
public class TaroloMegteltKivetel : Exception { ... }          // saját kivétel = Exception leszármazott
```

**A tároló mezői** – `protected`, hogy a leszármazott (`FuggoFeladatTarolo`) is lássa őket:
```csharp
protected T[] tarolo;   // az elemek
protected int n;        // hány elem van benne ténylegesen (nem a tömb mérete!)
```
A `tarolo.Length` a tömb **kapacitása**, az `n` a **tényleges darabszám**. Ez a „tömb + darabszám” páros
végig visszajön (TombVerem, TombLista, Kupac).

**Felvesz:**
```csharp
if (n < tarolo.Length) { tarolo[n] = elem; n++; }   // az első szabad hely mindig az n. index
else throw new TaroloMegteltKivetel();
```

**MindentVegrehajt** – `virtual`, mert a leszármazott felülírja:
```csharp
for (int i = 0; i < n; i++) tarolo[i].Vegrehajtas();   // n-ig, NEM tarolo.Length-ig (ott null-ok lehetnek)
```

**FuggoFeladatTarolo** – öröklés:
```csharp
public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo
{
    public FuggoFeladatTarolo(int meret) : base(meret) { }   // a konstruktor nem öröklődik → továbbadjuk
    public override void MindentVegrehajt()
    {
        for (int i = 0; i < n; i++)
            if (tarolo[i].FuggosegTeljesul) tarolo[i].Vegrehajtas();
    }
}
```
A leszármazott megszorításában **mindkét** interfész szerepel, különben a `FuggosegTeljesul` nem lenne elérhető.

**A bejáró (IEnumerator)** – ez a legfontosabb új dolog a héten:
```csharp
public class FeladatTaroloBejaro<T> : IEnumerator<T>
{
    private T[] tarolo; private int n; private int aktualisIndex;
    public FeladatTaroloBejaro(T[] tarolo, int n) { ...; aktualisIndex = -1; }  // az első ELŐTT áll
    public T Current => tarolo[aktualisIndex];
    public bool MoveNext() { aktualisIndex++; return aktualisIndex < n; }    // lép, és megmondja, van-e még
    public void Reset() { aktualisIndex = -1; }
    public void Dispose() { }
}
```
A tárolóban: `public IEnumerator<T> GetEnumerator() => new FeladatTaroloBejaro<T>(tarolo, n);`

### Példa: mit csinál a `foreach`?
```csharp
foreach (var x in tarolo) Console.WriteLine(x);
```
A fordító valójában ezt csinálja:
```csharp
var b = tarolo.GetEnumerator();      // aktualisIndex = -1
while (b.MoveNext())                 // -1→0 (van), 0→1 (van), ... n-1→n (nincs → vége)
    Console.WriteLine(b.Current);
```
Ezért kell **-1-ről** indulni: az első `MoveNext` lép a 0. elemre.

### Mire figyelj
- `virtual` az ősben, `override` a leszármazottban.
- A ciklus `n`-ig megy, nem `Length`-ig.
- Pszeudokód → C#: `BejáróLétrehozás` = `GetEnumerator`, `Aktuális` = `Current`, `Következő` = `MoveNext`, `Alaphelyzet` = `Reset`.

---

## 2. hét – Funkcionális (deklaratív) paradigma
📁 `ALGA/Paradigmak/02_FunkcionalisParadigma.cs`

### Mit kért a feladat?
A feladattároló egy leszármazottját, ami **függvényt kap paraméterként**, és csak azokat az elemeket hajtja végre
vagy járja be, amikre ez a függvény igazat ad.

### Az ötlet
A függvény is lehet **érték**: változóban tárolható, paraméterként átadható. C#-ban:
| Pszeudokód | C# | Példa |
|---|---|---|
| `függvény<T→logikai>` | `Func<T, bool>` vagy `Predicate<T>` | `x => x.Prioritas > 3` |
| `eljárás<T>` (nincs visszatérési érték) | `Action<T>` | `x => Console.WriteLine(x)` |
| `függvény<A,B→C>` | `Func<A, B, C>` (az utolsó a visszatérési típus!) | `(a, b) => a + b` |

### A kódod lépésről lépésre
```csharp
public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
{
    public Func<T, bool> BejaroFeltetel { get; set; }           // írható/olvasható tulajdonság

    public FeltetelesFeladatTarolo(int meret) : base(meret) { }

    public void FeltetelesVegrehajtas(Func<T, bool> feltetel)
    {
        for (int i = 0; i < n; i++)
            if (feltetel(tarolo[i]))         // a kapott függvényt meghívjuk az elemre
                tarolo[i].Vegrehajtas();
    }

    public new IEnumerator<T> GetEnumerator()
    {
        Func<T, bool> feltetel = BejaroFeltetel ?? (x => true);   // ha nincs megadva: mindent átenged
        return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, feltetel);
    }
}
```
- `??` = „ha a bal oldal `null`, akkor a jobb oldalt használd”.
- `new` = az ős (nem virtual) `GetEnumerator`-át **elrejti**, nem felülírja.

**A feltételes bejáró `MoveNext`-je** átugorja a nem megfelelő elemeket:
```csharp
while (aktualisIndex + 1 < n)
{
    aktualisIndex++;
    if (feltetel(tarolo[aktualisIndex])) return true;   // találtunk megfelelőt → itt megállunk
}
aktualisIndex = n; return false;                         // elfogytak az elemek
```

### Példa
Tároló: `[A(prio 1), B(prio 5), C(prio 2), D(prio 7)]`, `BejaroFeltetel = x => x.prio > 3`
- `MoveNext`: index 0 (A, nem jó) → 1 (B, jó) → **true**, `Current` = B
- `MoveNext`: 2 (C, nem jó) → 3 (D, jó) → **true**, `Current` = D
- `MoveNext`: nincs több → **false**
A `foreach` így csak B-t és D-t látja.

### Mire figyelj
- **Ez a hét a ZH 2. feladatának alapja!** Ott is egy `feltetel` függvényt kell eltárolni egy mezőben, és minden módosítás előtt meghívni.
- A lambda zárójelezése: egy paraméter: `x => ...`; kettő: `(x, y) => ...`; több soros: `x => { ...; return ...; }`.

---

## 3. hét – Tömbös implementációk
📁 `ALGA/Adatszerkezetek/03_TombImplementacio.cs` · névtér: `OE.ALGA.Adatszerkezetek`

### Mit kért a feladat?
Három klasszikus adatszerkezetet **tömbbel** megvalósítva: **verem**, **sor**, **lista**. Az interfészek
(`Verem<T>`, `Sor<T>`, `Lista<T>`) és a kivételek az `ADT.cs`-ben már megvannak, ezeket nem szabad újra létrehozni.

### 3.1 TombVerem – LIFO (Last In, First Out: amit utoljára betettél, azt veszed ki először)

**Ötlet:** a tömb „alja” a 0. index, a „teteje” az `n-1`. Mindig a tetején dolgozunk, így nincs elemtologatás.
```csharp
public void Verembe(T ertek)
{
    if (n >= E.Length) throw new NincsHelyKivetel();   // tele
    E[n] = ertek; n++;
}
public T Verembol()
{
    if (Ures) throw new NincsElemKivetel();           // üres
    n--; return E[n];                                  // a tetejét adjuk vissza
}
public T Felso() { if (Ures) throw new NincsElemKivetel(); return E[n - 1]; }  // kivétel nélkül megnézi
public bool Ures => n == 0;
```
**Példa** (méret 3): `Verembe(1)`, `Verembe(2)`, `Verembe(3)` → `E=[1,2,3]`, `n=3`. `Verembe(4)` → **NincsHelyKivetel**.
`Verembol()` → 3, `Verembol()` → 2, `Felso()` → 1 (bent marad).

### 3.2 TombSor – FIFO (First In, First Out: aki előbb jött, előbb megy), körkörös tömb

**Ötlet:** ha mindig a 0. indexről vennénk ki, az összes elemet tolni kellene. Helyette két mutató:
- `e` = az **első** elem indexe (innen veszünk ki)
- `u` = az **utolsó utáni** szabad hely (ide teszünk be)
- `n` = darabszám (ebből tudjuk, hogy üres vagy tele)

Ha egy mutató a tömb végére ér, **visszaugrik az elejére**: `(index + 1) % E.Length`.
```csharp
public void Sorba(T ertek)
{
    if (n >= E.Length) throw new NincsHelyKivetel();
    E[u] = ertek; u = (u + 1) % E.Length; n++;
}
public T Sorbol()
{
    if (Ures) throw new NincsElemKivetel();
    T ertek = E[e]; E[e] = default(T)!; e = (e + 1) % E.Length; n--; return ertek;
}
```
**Példa** (méret 3):
| Művelet | E | e | u | n | Eredmény |
|---|---|---|---|---|---|
| kezdet | `[_,_,_]` | 0 | 0 | 0 | |
| Sorba(A) | `[A,_,_]` | 0 | 1 | 1 | |
| Sorba(B) | `[A,B,_]` | 0 | 2 | 2 | |
| Sorba(C) | `[A,B,C]` | 0 | **0** (körbeért) | 3 | |
| Sorbol() | `[_,B,C]` | 1 | 0 | 2 | A |
| Sorba(D) | `[D,B,C]` | 1 | 1 | 3 | |
| Sorbol() | `[D,_,C]` | 2 | 1 | 2 | B |
| Sorbol() | `[D,_,_]` | **0** | 1 | 1 | C |

Miért kell az `n`? Mert `e == u` **üres** és **tele** sornál is előfordul, és a kettőt csak a darabszám különbözteti meg.

### 3.3 TombLista – dinamikusan növő tömb, 0-tól indexelve

**Ötlet:** a lista bárhova enged beszúrni, és nincs felső korlátja. Ha a tömb betelik, csinálunk egy **kétszer
akkora** új tömböt, és átmásoljuk bele az elemeket.
```csharp
private void Noveles()
{
    if (n < E.Length) return;                       // van még hely
    T[] ujTomb = new T[E.Length * 2];
    for (int i = 0; i < n; i++) ujTomb[i] = E[i];
    E = ujTomb;
}
```
**Beszúrás** – hátulról előre tolunk, hogy ne írjunk felül semmit:
```csharp
public void Beszur(int index, T ertek)
{
    if (index < 0 || index > n) throw new HibasIndexKivetel();   // index == n is jó (= a végére)
    Noveles();
    for (int i = n; i > index; i--) E[i] = E[i - 1];
    E[index] = ertek; n++;
}
```
Példa: `[a,b,c]`, `Beszur(1, X)` → `E[3]=c`, `E[2]=b` → `[a,b,b,c]` → `E[1]=X` → `[a,X,b,c]`.

**Törlés érték alapján** – az **összes** előfordulást törli. Egy menetben „összetömörítjük” a megtartott elemeket
a tömb elejére (`j` = hova írjuk a következő megtartott elemet):
```csharp
int j = 0;
for (int i = 0; i < n; i++)
    if (!object.Equals(E[i], ertek)) { E[j] = E[i]; j++; }   // megtartjuk → előre másoljuk
n = j;                                                     // ennyi maradt
```
Példa: `[a,X,b,X]`, `X` törlése: i=0 → `E[0]=a`, j=1; i=1 X kimarad; i=2 → `E[1]=b`, j=2; i=3 kimarad → `n=2`, `[a,b]`.
`object.Equals` azért kell, mert generikus `T`-n az `==` nem mindig használható.

**Indexhatárok (ZH-n sokan elrontják!):**
| Művelet | Érvényes index |
|---|---|
| `Kiolvas`, `Modosit` | `0 .. n-1` |
| `Beszur` | `0 .. n` (az `n` a végére fűzést jelenti) |

### Mire figyelj
- Üres szerkezetből kivétel → `NincsElemKivetel`; tele → `NincsHelyKivetel`; rossz index → `HibasIndexKivetel`.
- A `TombListaBejaro` ugyanaz, mint az 1. heti bejáró, csak `E`-vel.

---

## 4. hét – Láncolt implementációk
📁 `ALGA/Adatszerkezetek/04_LancoltImplementacio.cs` ⭐ **ZH 2. feladat ebben a fájlban van!**

### Mit kért a feladat?
Ugyanaz a verem, sor és lista, de **láncolt elemekkel** tömb helyett.

### Az ötlet
Minden elem egy kis doboz: **adat + mutató a következőre**. A szerkezet csak az első elemet (`fej`) ismeri.
```
fej → [10 | •]→[20 | •]→[30 | null]
```
Előny: nincs méretkorlát, a beszúrás nem tologat. Hátrány: az i. elemhez el kell lépkedni (i lépés).

```csharp
public class LancElem<T>
{
    public T tart;              // az adat
    public LancElem<T> kov;     // a következő elem (null = ez az utolsó)
    public LancElem(T tart, LancElem<T> kov) { this.tart = tart; this.kov = kov; }
}
```

### 4.1 LancoltVerem – minden a fejnél történik
```csharp
public void Verembe(T ertek) { fej = new LancElem<T>(ertek, fej); }  // az új elem a régi fejre mutat
public T Verembol()
{
    if (Ures) throw new NincsElemKivetel();
    T ertek = fej.tart; fej = fej.kov; return ertek;                  // a fejet továbbléptetjük
}
public bool Ures => fej == null;
```
Példa: `Verembe(1)`: `fej→[1]`; `Verembe(2)`: `fej→[2]→[1]`; `Verembol()` → 2, `fej→[1]`.

### 4.2 LancoltSor – `fej` és `vege`
A végére teszünk (ezért kell a `vege` mutató, különben minden beszúrásnál végig kellene menni), és a fejtől veszünk ki.
```csharp
public void Sorba(T ertek)
{
    LancElem<T> ujElem = new LancElem<T>(ertek, null);
    if (Ures) { fej = ujElem; vege = ujElem; }          // üres sor: mindkettő az új elemre mutat
    else { vege.kov = ujElem; vege = ujElem; }          // a régi utolsó után fűzzük
}
public T Sorbol()
{
    if (Ures) throw new NincsElemKivetel();
    T ertek = fej.tart; fej = fej.kov;
    if (fej == null) vege = null;                       // ⚠️ kiürült: a vege se mutasson a régi elemre!
    return ertek;
}
```

### 4.3 LancoltLista
**Segédfüggvény** – az index. elemhez lépked:
```csharp
private LancElem<T> ElemKeres(int index)
{
    if (index < 0 || index >= Elemszam) throw new HibasIndexKivetel();
    LancElem<T> p = fej;
    for (int i = 0; i < index; i++) p = p.kov;
    return p;
}
```
**Beszúrás:**
```csharp
public void Beszur(int index, T ertek)
{
    if (index < 0 || index > Elemszam) throw new HibasIndexKivetel();
    if (index == 0) fej = new LancElem<T>(ertek, fej);                 // új első elem
    else
    {
        LancElem<T> elozo = ElemKeres(index - 1);                       // az ELŐTTE lévő elem kell
        elozo.kov = new LancElem<T>(ertek, elozo.kov);                  // beékeljük mögé
    }
    Elemszam++;
}
public void Hozzafuz(T ertek) { Beszur(Elemszam, ertek); }              // a végére = Elemszam. helyre
```
Példa: `fej→[a]→[c]`, `Beszur(1, b)`: `elozo = [a]`; új elem `[b]→[c]`; `[a].kov = [b]` → `fej→[a]→[b]→[c]`.

**Törlés** – két mutatóval (`p` = aktuális, `e` = előző):
```csharp
LancElem<T> p = fej, e = null;
while (p != null)
{
    if (object.Equals(p.tart, ertek))
    {
        if (e == null) fej = p.kov;   // az elsőt töröljük → a fej lép tovább
        else e.kov = p.kov;           // az előző "átugorja" p-t
        Elemszam--;
    }
    else e = p;                       // csak akkor lép az előző, ha NEM töröltünk
    p = p.kov;
}
```
Rajzban: `[a]→[X]→[c]`, `X` törlése: `e=[a]`, `p=[X]` → `[a].kov = [c]` → `[a]→[c]`.

**Bejar** – végiglépked, és mindegyikre meghívja a műveletet:
```csharp
LancElem<T> p = fej;
while (p != null) { muvelet(p.tart); p = p.kov; }
```

### Mire figyelj (ZH!)
- ✅ **Előre felkészítve:** a láncolt osztályokban a `fej`/`vege` már `protected`, a módosító metódusok (`Beszur`, `Hozzafuz`, `Modosit`, `Torol`, `Kiolvas`, `Verembe`, `Verembol`, `Sorba`, `Sorbol`…) már **`virtual`**-ok, és az `ElemKeres` is `protected`. ZH-n így azonnal írhatsz `override`-ot, nem kell az őst módosítani.
- Üres szerkezet ellenőrzése: `if (fej == null) throw new NincsElemKivetel();` – így a fordító is tudja, hogy utána a `fej` nem null.
- Láncolt szerkezetben mindig gondold végig: **üres**, **első elem**, **utolsó elem** esetek.

---

## 5. hét – Bináris keresőfa (halmaz)
📁 `ALGA/Adatszerkezetek/05_BinarisKeresoFa.cs` ⭐ **ZH 1. feladat ebben a fájlban van!**

### Mit kért a feladat?
Egy **halmazt** (minden elem legfeljebb egyszer szerepel) bináris keresőfával: beszúrás, keresés, törlés és háromféle bejárás.

### Az ötlet
Minden csúcsra igaz: **bal részfában minden kisebb, jobb részfában minden nagyobb**. Így keresésnél minden lépésben
eldönthető, merre menjünk, és nem kell az egész fát átnézni.

Példa fa (beszúrási sorrend: 50, 30, 70, 20, 40, 60, 80):
```
          50
        /    \
      30      70
     /  \    /  \
   20   40  60   80
```
`T : IComparable` kell, hogy össze tudjuk hasonlítani: `a.CompareTo(b)` → **negatív** ha a<b, **0** ha egyenlő, **pozitív** ha a>b.
A kódodban `p.tart.CompareTo(ertek)` → `> 0`: a csúcs nagyobb → **balra** megyünk; `< 0` → **jobbra**.

### A rekurzív minta (ezt értsd meg!)
Minden művelet két részből áll: egy publikus „indító” és egy statikus rekurzív „munkás”, ami egy **részfát** kap,
és a **módosított részfa gyökerét adja vissza**:
```csharp
public void Beszur(T ertek) { gyoker = ReszfabaBeszur(gyoker, ertek); }

protected static FaElem<T> ReszfabaBeszur(FaElem<T> p, T ertek)
{
    if (p == null) return new FaElem<T>(ertek, null, null);        // üres helyre érkeztünk → új levél
    int cmp = p.tart.CompareTo(ertek);
    if (cmp > 0)      p.bal  = ReszfabaBeszur(p.bal, ertek);         // balra szúrjuk be
    else if (cmp < 0) p.jobb = ReszfabaBeszur(p.jobb, ertek);        // jobbra
    // cmp == 0: már bent van → nem csinálunk semmit (ZH-n itt lesz a darab++!)
    return p;
}
```
Miért adja vissza a gyökeret? Mert ha `p == null`, egy **új** csúcs keletkezik, és ezt a szülő `bal`/`jobb`
mezőjébe be kell írni. A `p.bal = Reszfaba...(p.bal, ...)` pont ezt csinálja.

**Példa:** 45 beszúrása a fenti fába: 50 (45<50, balra) → 30 (45>30, jobbra) → 40 (45>40, jobbra) → `null` → új levél,
és `40.jobb = [45]`.

### Keresés (Eleme + ReszfaKeres)
Ugyanez az útvonal, csak a végén megtaláljuk a csúcsot, vagy `null`-ba érünk. A kódodban van egy segédfüggvény,
ami **magát a csúcsot** adja vissza (ciklussal, rekurzió nélkül):
```csharp
protected static FaElem<T>? ReszfaKeres(FaElem<T>? p, T ertek)
{
    while (p != null)
    {
        int cmp = p.tart.CompareTo(ertek);
        if (cmp > 0) p = p.bal; else if (cmp < 0) p = p.jobb; else return p;
    }
    return null;
}
protected static bool ReszfaEleme(FaElem<T>? p, T ertek) => ReszfaKeres(p, ertek) != null;
```
✅ ZH-n ez nagyon jól jön: ha egy csúcs valamelyik mezőjére van szükség (pl. `darab`), csak meghívod a `ReszfaKeres(gyoker, ertek)`-et.

### Törlés – a nehéz rész
Először megkeressük a törlendő csúcsot (`ReszfabolTorol`), aztán **3 eset**:

| Eset | Mit csinálunk | Példa a fenti fán |
|---|---|---|
| Nincs bal gyereke | a helyére a jobb részfa lép: `p = p.jobb` | 20 törlése → `null` lép a helyére |
| Nincs jobb gyereke | a helyére a bal részfa lép: `p = p.bal` | |
| Két gyereke van | a **bal részfa legnagyobb** elemét (legjobboldalibb) felhozzuk a helyére | 50 törlése → 40 kerül a gyökérbe |

```csharp
protected static FaElem<T> KetGyerekesTorles(FaElem<T> e, FaElem<T> p)
{
    if (p.jobb != null)                       // még van jobbra → megyünk tovább jobbra
    {
        p.jobb = KetGyerekesTorles(e, p.jobb);
        return p;
    }
    else                                      // p a legjobboldalibb
    {
        e.tart = p.tart;                      // a tartalmát átmásoljuk a törlendő csúcsba
        return p.bal;                         // p-t kivágjuk (a bal részfája lép a helyére)
    }
}
```
50 törlése: `KetGyerekesTorles([50], [30])` → 30-nak van jobb gyereke (40) → 40-nek nincs → `[50].tart = 40`,
és a 40-es csúcs helyére `null` kerül:
```
          40
        /    \
      30      70
     /       /  \
   20       60   80
```
Nem létező elem törlése → `NincsElemKivetel`.

### Bejárások
| Bejárás | Sorrend | Eredmény a fenti (eredeti) fán |
|---|---|---|
| PreOrder | gyökér, bal, jobb | 50 30 20 40 70 60 80 |
| **InOrder** | bal, gyökér, jobb | **20 30 40 50 60 70 80 (rendezett!)** |
| PostOrder | bal, jobb, gyökér | 20 40 30 60 80 70 50 |

A `Bejar` (interfész) a PreOrdert hívja.

### Mire figyelj (ZH!)
- A ZH-ban: `FaElem`-be `darab = 1` mező; beszúrásnál `cmp == 0` → `p.darab++`; törlésnél `darab--`, és csak 0-nál
  tényleges törlés; `KetGyerekesTorles`-ben **`e.darab = p.darab`** is kell!
- Mindig a `CompareTo`-t használd, ne `<`/`>`-t (generikus T-n azok nem működnek).
- Rekurzió alapesete: `p == null`.

---

## 6. hét – Szótár hasítótáblával
📁 `ALGA/Adatszerkezetek/06_Szotar.cs`

### Mit kért a feladat?
Egy **szótárat** (kulcs → érték párok, mint egy telefonkönyv), ami egy tömbben tárol, a hely kiszámításához egy
**hasítófüggvényt** használ, és ha a hely foglalt, az elemet egy külön **túlcsordulási listába** teszi.

### Az ötlet
A kulcsból kiszámoljuk, hányadik tömbhelyen legyen: `h(kulcs)`. Így keresésnél nem kell mindent átnézni, csak
egy helyet. Ha két kulcs ugyanoda esik (**ütközés**), a második a láncolt listába kerül (`U`).

```csharp
private SzotarElem<K, T>[] E;          // a fő tömb (null = üres hely)
private Func<K, int> h;                // kulcs → index
private Lista<SzotarElem<K, T>> U;     // túlcsordulási terület (a TE LancoltListád!)
```

**Konstruktorok:**
```csharp
public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
{
    E = new SzotarElem<K, T>[meret];
    U = new LancoltLista<SzotarElem<K, T>>();
    h = x => Math.Abs(hasitoFuggveny(x)) % E.Length;   // biztosan 0..meret-1 közé esik
}
public HasitoSzotarTulcsordulasiTerulettel(int meret) : this(meret, x => x.GetHashCode()) { }
```
- `% E.Length`: maradékos osztás, hogy ne címezzünk túl a tömbön.
- `Math.Abs`: a `GetHashCode` lehet negatív, és negatív szám maradéka is negatív lenne.
- `: this(...)`: a másik konstruktort hívja (konstruktor-láncolás).

**KulcsKeres** – először a tömbben, aztán a listában:
```csharp
int index = h(kulcs);
if (E[index] != null && object.Equals(E[index].kulcs, kulcs)) return E[index];
SzotarElem<K, T> talalat = null;
U.Bejar(elem => { if (object.Equals(elem.kulcs, kulcs)) talalat = elem; });   // lambda a bejáráshoz
return talalat;    // null, ha sehol nincs
```

**Beir** – ha van ilyen kulcs, felülírja; ha nincs, új elem → tömb, vagy ha foglalt, a lista.
**Kiolvas / Torol** – ha nincs ilyen kulcs → `HibasKulcsKivetel`. A `Torol` is a `KulcsKeres`-t használja, így nincs kétszer megírva a keresés:
```csharp
SzotarElem<K, T>? torlendo = KulcsKeres(kulcs);
if (torlendo == null) throw new HibasKulcsKivetel();
if (E[h(kulcs)] == torlendo) E[h(kulcs)] = null;   // a tömbben volt
else U.Torol(torlendo);                            // a listában volt
```

### Példa (méret 5, `h(x) = x % 5`)
| Művelet | h | Hova kerül | Állapot |
|---|---|---|---|
| Beir(12, "a") | 2 | E[2] üres → oda | `E=[_,_,12a,_,_]`, `U=[]` |
| Beir(7, "b") | 2 | E[2] foglalt → U | `U=[7b]` |
| Beir(3, "c") | 3 | E[3] | `E=[_,_,12a,3c,_]` |
| Beir(7, "B") | 2 | KulcsKeres megtalálja U-ban → felülírja | `U=[7B]` |
| Kiolvas(7) | 2 | E[2] kulcsa 12 ≠ 7 → U-ban keres | "B" |
| Kiolvas(8) | 3 | E[3] kulcsa 3 ≠ 8, U-ban sincs | **HibasKulcsKivetel** |
| Torol(12) | 2 | E[2] = null | |

### Mire figyelj
- Itt használod a **saját** láncolt listádat (ZH-n is így kell: beépített gyűjtemény tilos).
- A `Bejar` + lambda a listában való kereséshez: a lambda „látja” a külső `talalat` változót, és írni is tudja (ez a closure).

---

## 7. hét – Optimalizálás: nyers erő
📁 `ALGA/Optimalizalas/07_NyersEro.cs` · névtér: `OE.ALGA.Optimalizalas`

### A probléma: 0-1 hátizsák
Van `n` tárgy, mindnek van **súlya** (`w[i]`) és **értéke** (`p[i]`), a hátizsák **`Wmax`** súlyt bír el.
Melyik tárgyakat tegyük bele, hogy az összérték maximális legyen? Minden tárgy vagy bent van, vagy nincs → egy
pakolás egy `bool[]` tömb.

A teszt („jegyzet”) példája: `w = [2,1,1,1,3,2]`, `p = [4,3,2,8,7,5]`, `Wmax = 4` → az optimum **16**
(a 2., 4. és 6. tárgy: súly 1+1+2=4, érték 3+8+5=16).

### Mit kért a feladat?
1. `HatizsakProblema`: tárolja az adatokat, és tud `OsszSuly`, `OsszErtek`, `Ervenyes` (súly ≤ Wmax) számítást.
2. `NyersEro<T>`: **általános** kereső: kipróbálja mind az `m` lehetséges megoldást, és a legjobbat adja vissza.
3. `NyersEroHatizsakPakolas`: összeköti a kettőt.

### Az ötlet
A nyers erő = **mindent kipróbálunk**. `n` tárgynál 2ⁿ pakolás van (minden tárgy: be/ki). A `NyersEro` nem tudja,
hogy hátizsákról van szó, csak két függvényt kap:
- `generator(i)` → legyártja az i. megoldást (i = 1..m)
- `josag(x)` → megmondja, mennyire jó

```csharp
public T OptimalisMegoldas()
{
    T o = generator(1); float maxJosag = josag(o);    // az első az eddigi legjobb
    for (int i = 2; i <= m; i++)
    {
        T x = generator(i); float xJosag = josag(x); LepesSzam++;
        if (xJosag > maxJosag) { o = x; maxJosag = xJosag; }   // jobbat találtunk
    }
    return o;
}
```

**A generátor – binárisan számol:** az `i-1` szám bitjei adják a pakolást (j. bit = j. tárgy bent van-e):
```csharp
int szam = i - 1;
for (int j = 0; j < problema.n; j++) { K[j] = (szam % 2) == 1; szam /= 2; }
```
Példa 3 tárgyra:
| i | i-1 binárisan | pakolás `[t0,t1,t2]` |
|---|---|---|
| 1 | 000 | `[0,0,0]` |
| 2 | 001 | `[1,0,0]` |
| 3 | 010 | `[0,1,0]` |
| 4 | 011 | `[1,1,0]` |
| 5 | 100 | `[0,0,1]` |
| … | … | … |
| 8 | 111 | `[1,1,1]` |

**A jóság:** érvénytelen (túl nehéz) pakolás → **-1** (így biztosan nem lesz a legjobb), egyébként az összérték.

`m = 1 << problema.n` → ez 2ⁿ (bitléptetés).

### Mire figyelj
- A generátor **1-től** számoz (a feladat így kérte), ezért `i - 1`.
- `LepesSzam` = az összehasonlítások száma (m-1).
- A metóduscsoport átadható függvényként: `new NyersEro<bool[]>(m, Generator, Josag)` – nincs zárójel a nevek után!

---

## 8. hét – Optimalizálás: dinamikus programozás
📁 `ALGA/Optimalizalas/08_DinamikusProgramozas.cs`

### Mit kért a feladat?
Ugyanaz a hátizsák, de **táblázattal**: sokkal gyorsabb, mint 2ⁿ próbálkozás.

### Az ötlet
`F[t, h]` = **a legjobb elérhető érték, ha csak az első `t` tárgyból választhatunk, és `h` a kapacitás.**
A `t`. tárgynál két lehetőség van:
- **nem tesszük be** → ugyanaz, mint `t-1` tárggyal: `F[t-1, h]`
- **betesszük** (ha befér) → a maradék helyen `t-1` tárggyal elérhető legjobb + a tárgy értéke: `F[t-1, h - w_t] + p_t`

A kettő közül a nagyobbat vesszük. Ha `t = 0` (nincs tárgy) vagy `h = 0` (nincs hely), az érték 0.

```csharp
double[,] F = new double[n + 1, Wmax + 1];           // +1, mert 0 is lehet t és h; minden elem eleve 0
for (int t = 1; t <= n; t++)                         // a 0. sor és oszlop már kész (0), ezért 1-től
  for (int h = 1; h <= Wmax; h++)
  {
      if (h < problema.w[t - 1]) F[t, h] = F[t - 1, h];          // nem fér be
      else
      {
          double v1 = F[t - 1, h];                                       // nem tesszük be
          double v2 = F[t - 1, h - problema.w[t - 1]] + problema.p[t - 1]; // betesszük
          F[t, h] = v1 > v2 ? v1 : v2;                                   // a nagyobbik
      }
  }
```
⚠️ **Indexelés:** a táblázatban a tárgyak 1-től számozódnak (`t = 1..n`), a `w`/`p` tömbök 0-tól → `w[t - 1]`.

### Példa: a jegyzet adataival (`w=[2,1,1,1,3,2]`, `p=[4,3,2,8,7,5]`, `Wmax=4`)
| t \ h | 0 | 1 | 2 | 3 | 4 |
|---|---|---|---|---|---|
| 0 | 0 | 0 | 0 | 0 | 0 |
| 1 (w=2,p=4) | 0 | 0 | 4 | 4 | 4 |
| 2 (w=1,p=3) | 0 | 3 | 4 | 7 | 7 |
| 3 (w=1,p=2) | 0 | 3 | 5 | 7 | 9 |
| 4 (w=1,p=8) | 0 | 8 | 11 | 13 | 15 |
| 5 (w=3,p=7) | 0 | 8 | 11 | 13 | 15 |
| 6 (w=2,p=5) | 0 | 8 | 11 | 13 | **16** |

Egy cella kiszámolása, pl. `F[2, 3]`: nem tesszük be → `F[1,3] = 4`; betesszük → `F[1, 3-1] + 3 = 4 + 3 = 7` → **7**.

Az **optimális érték** a jobb alsó sarok: `F[6, 4] = 16`.

### A megoldás visszafejtése (OptimalisMegoldas)
Alulról felfelé: ha `F[t, h] != F[t-1, h]`, akkor a t. tárgyat **betettük** (különben nem változott volna), és `h -= w[t-1]`.
- t=6, h=4: 16 ≠ 15 → **bent**, h = 4-2 = 2
- t=5, h=2: 11 = 11 → nincs bent
- t=4, h=2: 11 ≠ 5 → **bent**, h = 1
- t=3, h=1: 3 = 3 → nincs
- t=2, h=1: 3 ≠ 0 → **bent**, h = 0
- t=1, h=0: 0 = 0 → nincs
→ pakolás: `[false, true, false, true, false, true]` ✔️

### Mire figyelj
- A táblázat mérete `(n+1) × (Wmax+1)`.
- Lépésszám: a nem triviális cellák száma (`n · Wmax`) – jóval kevesebb, mint 2ⁿ.

---

## 9. hét – Optimalizálás: visszalépéses keresés (+ szétválasztás és korlátozás)
📁 `ALGA/Optimalizalas/09_VisszalepesesKereses.cs`

> ℹ️ A 4 piros teszt (62 / 618 lépés) a hibás GitHubos ellenőrző miatt van, a megoldásod jó.

### Mit kért a feladat?
1. `VisszalepesesOptimalizacio<T>`: **általános** visszalépéses kereső.
2. `VisszalepesesHatizsakPakolas`: ezzel megoldani a hátizsákot.
3. `SzetvalasztasEsKorlatozasOptimalizacio<T>`: leszármazott, ami **felső becsléssel** levágja a reménytelen ágakat.
4. `SzetvalasztasEsKorlatozasHatizsakPakolas`: leszármazott, ami ezt használja.

### Az ötlet
A megoldást **szintenként** építjük fel (hátizsáknál szint = tárgy, választás = be/ki). Ez egy döntési fa:
```
                  (start)
           be /           \ ki         ← 0. tárgy
         be/  \ki        be/  \ki      ← 1. tárgy
         ...                ...
```
A nyers erővel ellentétben **nem megyünk tovább** olyan ágon, ami már biztosan rossz (pl. túl nehéz). Ilyenkor
**visszalépünk**, és a következő választást próbáljuk.

**A mezők jelentése:**
| Mező | Jelentés | Hátizsáknál |
|---|---|---|
| `n` | szintek száma | tárgyak száma |
| `M[szint]` | hány választás van az adott szinten | mindig 2 |
| `R[szint, i]` | az i. választás | `R[s,0]=true` (be), `R[s,1]=false` (ki) |
| `ft(szint, r)` | önmagában választható-e | mindig `true` |
| `fk(szint, r, E)` | az eddigiekkel (`E`) együtt választható-e | nem lépi túl a súlyt |
| `josag(E)` | egy teljes megoldás értéke | összérték |

**Backtrack:**
```csharp
protected virtual void Backtrack(int szint, T[] E, ref bool van, ref T[] O)
{
    int i = 0;
    while (i < M[szint])                                   // minden választást kipróbálunk
    {
        T r = R[szint, i]; LepesSzam++;
        if (ft(szint, r) && fk(szint, r, E))               // választható?
        {
            E[szint] = r;                                  // választjuk
            if (szint == n - 1)                            // utolsó szint → teljes megoldás
            {
                if (!van || josag(E) > josag(O))           // jobb az eddigi legjobbnál?
                { van = true; /* O = E másolata */ }
            }
            else Backtrack(szint + 1, E, ref van, ref O);  // következő szint
        }
        i++;                                               // visszalépés után: következő választás
    }
}
```
- `E` = az aktuálisan épülő megoldás, `O` = az eddigi legjobb, `van` = találtunk-e már bármit.
- `ref`: a rekurzív hívásban módosított `van` és `O` a hívónál is megváltozik.
- Az `O`-ba **másolni** kell (`O[j] = E[j]`), nem `O = E`-t írni, mert az `E` tovább változik!

**Szétválasztás és korlátozás** – az `override Backtrack` egyetlen különbsége:
```csharp
else if (!van || josag(E) + fb(szint, E) > josag(O))      // érdemes még tovább menni?
    Backtrack(szint + 1, E, ref van, ref O);
```
`fb` = **felső becslés**: legfeljebb mennyi értéket hozhat még a hátralévő tárgyak. Ha a jelenlegi érték + a
legjobb esetben elérhető maradék sem több az eddigi legjobbnál, akkor felesleges tovább keresni → az ág **levágható**.

### Mire figyelj
- Ez a feladat **öröklésre** is példa: `virtual Backtrack` az ősben, `override` a leszármazottban; a mezők `protected`-ek, hogy a leszármazott lássa őket; a `SzetvalasztasEsKorlatozasHatizsakPakolas` az `OptimalisMegoldas`-t írja felül (`virtual`/`override`).
- Lépésszám: visszalépéses < nyers erő; szétválasztás és korlátozás < visszalépéses.

---

## 10. hét – Súlyozatlan gráf, szélességi és mélységi bejárás
📁 `ALGA/Adatszerkezetek/10_SulyozatlanGraf.cs`

### Mit kért a feladat?
1. `EgeszGrafEl`: egy él (`Honnan` → `Hova`), ami **összehasonlítható**.
2. `CsucsmatrixSulyozatlanEgeszGraf`: irányított gráf csúcsmátrixban tárolva.
3. `GrafBejarasok`: szélességi (BFS) és mélységi (DFS) bejárás.

### Az ötlet: csúcsmátrix
A csúcsok `0..n-1` egész számok. `M[i, j] == true` ⟺ van él `i`-ből `j`-be.

Példa gráf: élek `0→1, 0→2, 1→3, 2→3, 3→4`
```
      0
     / \
    1   2          M:    0 1 2 3 4
     \ /             0 [ . X X . . ]
      3              1 [ . . . X . ]
      |              2 [ . . . X . ]
      4              3 [ . . . . X ]
                     4 [ . . . . . ]
```
- `UjEl(i, j)` → `M[i, j] = true`
- `VezetEl(i, j)` → `return M[i, j]`
- `Szomszedai(i)` → az `i`. **sor** `true` oszlopai (egy `FaHalmaz<int>`-ba gyűjtve)
- `ElekSzama` → a `true` cellák száma; `Elek` → minden `true` cellából egy `EgeszGrafEl`

**Miért kell az élnek `IComparable`?** Mert az `Elek` egy `FaHalmaz<EgeszGrafEl>`, a keresőfának pedig össze kell
tudnia hasonlítani az elemeket. A sorrend: először `Honnan`, egyenlőség esetén `Hova` szerint.
```csharp
public int CompareTo(object obj)
{
    if (obj is EgeszGrafEl masik)                         // típusellenőrzés + átalakítás egyben
    {
        if (Honnan != masik.Honnan) return Honnan.CompareTo(masik.Honnan);
        return Hova.CompareTo(masik.Hova);
    }
    throw new ArgumentException();
}
```

### Szélességi bejárás (BFS) – „rétegenként”, SOR-ral
```csharp
Sor<V> S = new LancoltSor<V>(); S.Sorba(start);
Halmaz<V> F = new FaHalmaz<V>(); F.Beszur(start);     // F = már látott csúcsok
while (!S.Ures)
{
    V k = S.Sorbol(); muvelet(k);                       // feldolgozás
    g.Szomszedai(k).Bejar(x =>
    {
        if (!F.Eleme(x)) { S.Sorba(x); F.Beszur(x); }   // új csúcs → sorba + megjelöl
    });
}
return F;
```
**Példa (start = 0):**
| Lépés | Kivett | Sor utána | F |
|---|---|---|---|
| 1 | 0 | 1, 2 | {0,1,2} |
| 2 | 1 | 2, 3 | {0,1,2,3} |
| 3 | 2 | 3 (a 3 már látott) | |
| 4 | 3 | 4 | {0,1,2,3,4} |
| 5 | 4 | – | |
Sorrend: **0, 1, 2, 3, 4** (előbb a közeli csúcsok).

### Mélységi bejárás (DFS) – „amíg lehet, mélyre”, REKURZIÓVAL
```csharp
public static void MelysegiBejarasRekurzio<V, E>(Graf<V, E> g, V k, Halmaz<V> F, Action<V> muvelet)
{
    F.Beszur(k); muvelet(k);
    g.Szomszedai(k).Bejar(x =>
    {
        if (!F.Eleme(x)) MelysegiBejarasRekurzio(g, x, F, muvelet);   // azonnal lemegy
    });
}
```
**Példa (start = 0):** 0 → 1 → 3 → 4 → (vissza 3-ba, 1-be, 0-ba) → 2 (a 3 már látott).
Sorrend: **0, 1, 3, 4, 2**.

| | BFS | DFS |
|---|---|---|
| Segéd adatszerkezet | **sor** (FIFO) | **rekurzió** (= hívási verem, LIFO) |
| Sorrend | távolság szerint, rétegenként | egy ág végéig, aztán vissza |

### Mire figyelj
- A metódusok generikusak: `SzelessegiBejaras<V, E>(...) where V : IComparable` – a megszorítás a `FaHalmaz<V>` miatt kell.
- Itt is a **saját** `LancoltSor` és `FaHalmaz` szerepel, nem beépített gyűjtemény.
- Lehetséges ZH-bővítések: `KiFok`/`BeFok` (egy sor/oszlop `true` értékeinek száma), `ElTorol` (`M[i,j] = false`), két csúcs közötti út létezése (BFS-sel).

---

## (Nem ZH-anyag) 11. hét – Kupac, 12–13. hét – Súlyozott gráf
Csak röviden, ha egyszer újra kell:
- **Kupac:** tömbben tárolt fa, a szülő mindig nagyobb prioritású a gyerekeinél. 0-tól indexelve `Bal = 2i+1`, `Jobb = 2i+2`, `Szulo = (i-1)/2`. `Kupacol` = lefelé billegtetés, `KulcsotFelvisz` = felfelé. Erre épül a kupacrendezés és a prioritásos sor.
- **Súlyozott gráf:** a mátrixban `float` súly van, `NaN` = nincs él. **Dijkstra** = legrövidebb utak egy pontból; **Prim** és **Kruskal** = minimális feszítőfa.
