# ZH – hogyan használd a féléves jegyzetet (aa.pdf)

> A kódban minden fontos osztály/metódus fölött van egy `// JEGYZET: ...` sor.
> Ebből látod, **melyik algoritmus** (pl. „6.8. Algoritmus”) és **melyik PDF-oldal** tartozik hozzá.
> A Sandbox/Program.cs tippelt ZH-megoldásainál is ott vannak ezek a sorok.

---

## 1. Gyors keresési trükkök

| Trükk | Hogyan |
|---|---|
| **Algoritmus szám alapján** | Ctrl+F → `6.8. Algoritmus` (ponttal, szóközzel, pontosan így szerepel a jegyzetben) |
| **Oldalszám** | **PDF-oldal = nyomtatott oldalszám + 7.** A `// JEGYZET` sorokban mindig a **PDF-oldal** szerepel (a nézegető oldalszám-mezőjébe ezt írd). |
| **Tartalomjegyzék** | A PDF elején, a fejezetcímek kattinthatók (ha a nézegető engedi) |
| **Kulcsszó** | Ékezettel keress! pl. `Törlés`, `Beszúrás`, `túlcsordulási`, `szélességi`, `hátizsák` |
| **ZH feladat szövege → jegyzet** | A ZH feladat igéjét keresd (pl. „rendezett … beszúrás”, „legkisebb”, „törlés”) – az algoritmusok címei pont ilyen szavakból állnak |
| **Kódból jegyzetbe** | A saját kódodban Ctrl+F → `JEGYZET` → onnan kimásolod az algoritmus számát |

**Tipp:** a ZH előtt tegyél **könyvjelzőt** (PDF nézegetőben) az alábbi oldalakra, hogy egy kattintás legyen.

---

## 2. Gyors index: téma → algoritmus → PDF oldal

### Az 1–10. feladat (ZH anyag)
| Hét / téma | Mit keress | PDF old. |
|---|---|---|
| 1. Öröklés, polimorfizmus | `1.4.4` Öröklés, `1.4.5` Polimorfizmus | 29–30 |
| 1. Generikusok, megszorítás | `1.5` Generikusok, `IÖsszehasonlítható` | 34–36 |
| 1. Bejáró | `IBejáró` / `IBejárható` | 39–40 |
| 2. Függvényreferencia, lambda | `2.4.3`, `2.4.4`, `2.16. Algoritmus` | 59–61 |
| 3. Tömbös verem | `4.5`–`4.7. Algoritmus` | 81–83 |
| 3. Tömbös (körkörös) sor | `4.11`–`4.13. Algoritmus`, képlet (4.1) | 86–89 |
| 3. Tömbös lista | `4.16`–`4.23. Algoritmus` (kapacitásnövelés: 4.16) | 91–96 |
| 4. Láncolt lista | `5.3`–`5.8. Algoritmus` (Beszúrás 5.3/5.4, Törlés 5.8) | 101–112 |
| 4. Láncolt verem | `5.11`–`5.13. Algoritmus` | 115–118 |
| 4. Láncolt sor | `5.16`–`5.18. Algoritmus` | 119–121 |
| 5. Bináris keresőfa | Beszúrás `6.8`, Keresés `6.5/6.6`, Törlés `6.9/6.10` | 155–163 |
| 5. Fabejárások | pre `6.1`, in `6.2`, post `6.3` | 146–154 |
| 6. Szótár (túlcsordulási terület) | `7.11`–`7.14. Algoritmus` | 186–190 |
| 7. Nyers erő | `8.1`–`8.5. Algoritmus` | 198–204 |
| 8. Dinamikus programozás | `9.6`, `9.7. Algoritmus` | 222–234 |
| 9. Visszalépéses keresés | `10.10`, `10.11`, `10.13`, `10.14. Algoritmus` | 258–267 |
| 10. Gráf, BFS, DFS | `12.1. Algoritmus` (szélességi), `12.2. Algoritmus` (mélységi) | 303–313 |

### Bónusz fejezetek, amik ZH-variációkhoz jók
| ZH-ötlet | Mit keress | PDF old. |
|---|---|---|
| Rendezett lista (beszúrás a helyére) | `5.20`, `5.21. Algoritmus` | 125–127 |
| Prioritásos sor láncolva | `5.5` Prioritásos sor … láncolt | 123 |
| Mutatott elem elé beszúrás / törlése | `5.23`, `5.24. Algoritmus` | 131–133 |
| Strázsa, kétirányú, ciklikus lista | `5.6.1`, `5.6.2`, `5.6.4` | 131–136 |
| Fa min / max (legkisebb/legnagyobb) | `14.8`, `14.9. Algoritmus` (B-fán, de az ötlet ugyanaz: mindig balra / jobbra) | 378 |
| Fa fogalmak (magasság, levél) | `6.1.1` Alapvető fogalmak | 138 |
| Nyílt címzéses szótár | `7.15`–`7.18. Algoritmus` | 192–194 |

---

## 3. Pszeudokód → C# „szótár”

A jegyzet algoritmusai pszeudokódban vannak. Így fordítod le C#-ra:

| Jegyzet | C# | Megjegyzés |
|---|---|---|
| `x ← 5` | `x = 5;` | értékadás |
| `=` (feltételben) | `==` | összehasonlítás |
| `ø` | `null` | üres hivatkozás |
| `p.köv` / `p.tart` | `p.kov` / `p.tart` | a te mezőneveid ékezet nélkül! |
| `Létrehoz(...)` | `new Osztaly(...)` | konstruktor |
| `Felszabadít(p)` | *(elhagyható)* | C#-ban a GC takarít |
| `mod` | `%` | maradékos osztás |
| `hiba "…"` | `throw new ValamiKivetel();` | a pontos kivételnevet az ADT.cs-ből nézd |
| `vissza x` | `return x;` | |
| `ciklus i ← 1-től n-ig` | `for (int i = 0; i < n; i++)` | **a jegyzet 1-től indexel, C# 0-tól!** |
| `ciklus amíg …` | `while (…)` | |
| `függvény F(...)` | metódus visszatérési értékkel | `eljárás` → `void` metódus |
| `Bemenet: … – T` | paraméter típusa | a fejlécben mindig felsorolja a be/kimenetet |
| `IBejáró`, `Következő`, `Aktuális` | `IEnumerator<T>`, `MoveNext()`, `Current` | |

**Leggyakoribb csapda:** az 1-es kezdőindex. Ha a jegyzetben `1..n` van, nálad `0..n-1`.
A körkörös sor képleténél (4.1) is ez a különbség.

---

## 4. Stratégia a 60 percre

1. **Olvasd el mindkét feladatot (2–3 perc).** Írd fel, melyik saját fájlhoz nyúlnak (`03_…`, `04_…`, `05_…`).
2. **Azonosítsd a jegyzetbeli megfelelőt.** Pl. „rendezetten szúrja be” → 5.21; „legkisebb elem” → 14.8.
   A kódban a `// JEGYZET` sor megmondja, hol a kiindulási algoritmus.
3. **Előbb a „virtual/protected” rész!** Ha leszármazottat kell írni:
   - az ős metódusát írd át `virtual`-ra,
   - a szükséges mezőt (`fej`, `gyoker`, `E`, …) `protected`-re.
   Ez 1 perc, és utána nem lesz fordítási hiba az `override`-nál.
4. **Másold, ne találd ki.** A `Sandbox/Program.cs`-ben ott vannak a tippelt megoldások. Ha a feladat hasonló, onnan
   indulj, és nevezd át **betűre pontosan** a feladat szerint.
5. **Fordíts gyakran** (`dotnet build`). Egy kis hiba is elrontja az egész fordítást, és akkor 0 pont.
6. **A végén:** nincs `List<>`, `Dictionary<>`, LINQ; a nevek stimmelnek; a kivételek nevei pontosak.

---

## 5. Előre megcsinálható „könnyítések” (most, a ZH előtt)

- [ ] **Könyvjelzők** a PDF-ben a fenti táblázat oldalaira (vagy nyomtasd ki ezt a táblázatot).
- [ ] Gyakorold egyszer: nyisd meg a `05_BinarisKeresoFa.cs`-t → `JEGYZET` sor → ugorj a PDF 158. oldalra →
      hasonlítsd össze a pszeudokódot a kódoddal. Ha ezt 1-2 témán megcsinálod, a ZH-n gyorsan megy.
- [ ] A `Sandbox/Program.cs` megoldásait egyenként próbáld ki: kivágod a kommentből, beteszed a megfelelő osztályba,
      `dotnet build` + `dotnet test`. Ha fordul, tudod, hogy jó a minta.
- [ ] Jegyezd meg a saját mezőneveidet: `fej`, `vege`, `kov`, `tart`, `gyoker`, `bal`, `jobb`, `E`, `n`, `U`, `h`.
      A jegyzetben ezek kicsit mások (`köv`, `gyökér`), és a ZH-n a tieidet kell használni.
- [ ] Ha a ZH-n van saját gép/repó: az ősosztályokban **előre** lehet `virtual` minden publikus metódus.
      Nem rontja el a teszteket, és a ZH-n nem kell vele foglalkozni.
