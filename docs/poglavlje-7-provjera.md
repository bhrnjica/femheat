# Provjera zadataka iz poglavlja 7 (`book/Chapter7.cs`)

Datum provjere: 06.12.2026.
Izvor knjige: `ht-fem-book/chapters/chapter07.tex` (poglavlje 7 nakon uklanjanja
poglavlja 4 i renumeracije fajlova).

> **Napomena o numeraciji.** Knjiga i kod su renumerisani (chapter08 → chapter07,
> `Chapter8.cs` → `Chapter7.cs`), pa su u ovom dokumentu zadaci označeni novim
> brojevima 7.02–7.05.

## Primijenjene ispravke (06.12.2026)

Sve preporuke iz ovog izvještaja su primijenjene na `chapters/chapter07.tex`,
`book/Chapter7.cs` i `py_plot` skripte:

- **Listinzi** su sada generisani iz `book/Chapter7.cs` (metoda po metoda);
  7.03 je prikazan kompletno (a–c), a ne kao isječak.
- **Izlazi** u `consolecode` blokovima su stvarni ispisi programa (proizvoljno
  više nema ručno prepisanih vrijednosti).
- **7.02:** izlaz usklađen, slika 0–150 s iz CSV-a programa.
- **7.03:** tačne vrijednosti (363.29/363.94 °C, odstupanje 0.65 °C); slika
  0–300 s.
- **7.04:** simulacija produžena na 200 000 s (`nSteps = 4000`), ispis pomjeren
  ispred ažuriranja, novi izlaz i diskusija; slika 0–200 000 s iz CSV-a.
- **7.05:** konzistentan 2πr kapacitet i površine; novi izlaz i diskusija;
  slika 0–60 s iz CSV-a.
- **Slike** se generišu iz podataka programa: `dotnet run --project book --
  <zadatak> --csv <folder>` zapisuje `zad_07_XX.csv`, a `py_plot` skripte samo
  crtaju te podatke.
- `.C` → `°C` i `nodes[..].X` → `.x` u svim blokovima.
- **Svojstvene vrijednosti:** oznaka je ujednačena na $\lambda_s$ (u 7.01 je ranije
  korištena negativna svojstvena vrijednost $\lambda=-K_{22}/C_{22}$, u odjeljku 5.3
  $\omega^2$, a u izrazu 7.24 $\kappa$); $\lambda_s$, $\lambda_{s,i}$ i
  $\lambda_{s,\text{max}}$ i $\lambda_i$ (svojstvene vrijednosti matrice prelaza)
  su dodati u `common/variable_list.tex`.

## Metodologija

Za svaki zadatak urađeno je sljedeće:

1. program je pokrenut iz repozitorija `ht-fem-code`:
   `dotnet run --project book -- 7.02` (analogno za 7.03, 7.04, 7.05);
2. iz `chapter07.tex` su izdvojeni blokovi `csharpcode` (listing) i `consolecode` (izlaz);
3. kod je upoređen nakon uklanjanja komentara i bjelina (da se vide samo stvarne razlike);
4. izlaz programa je upoređen red po red sa blokom u knjizi;
5. analizirani su `py_plot` skriptovi i PDF slike (`py_plot/Zad_07_0x/`).

## Rezime (stanje prije ispravki)

| Zadatak | Listing u knjizi vs `Chapter7.cs` | Izlaz u knjizi vs program | Slika |
|---|---|---|---|
| 7.02 | isti algoritam; u repou su nedostajala 2 ispisa i analitička usporedba (ispravljeno) | identičan (osim `.C` → `°C` i naslova 7.02 vs 8.02) | model ispravan; vremenska osa 300 s vs 150 s u kodu |
| 7.03 | u knjizi samo isječak (c), u repou kompletno rješenje (a)–(c) | **različit** na t = 100/200/300 s | model ispravan; osa 600 s vs 300 s u kodu |
| 7.04 | kozmetičke razlike + **ispis pomjeren iza ažuriranja** | **potpuno različit** (knjiga: 41.02 °C, program: 22.88 °C) | **greška u [K] (dijeljenje sa 4)**; osa ne dostiže stacionarno stanje |
| 7.05 | knjiga: stara [C] bez 2πr i pogrešne površine; repo: ispravljeno | **potpuno različit** (knjiga je fizički nemoguća) | **drugi model** (3-čvorni lumped), ne MKE |

Detalji po zadacima slijede.

---

## 1. Zadatak 7.02 — 1D nestacionarni štap, θ-metoda

**Lokacije u knjizi:** listing 1182–1313, izlaz 1317–1355, slika 1370
(`py_plot/Zad_07_02/zad_07_02_sheme.pdf`).

### Kod

Listing u knjizi i metoda `Zadatak_08_02()` sada imaju isti algoritam. Prije ove
provjere repo se razlikovao na štetu programa:

- nije ispisivao `Reducirani sistem: C22 = 2000, K22 = 20, R = 2200`,
- nije ispisivao `Kriticni korak (eksplicitna shema): dt_kr = 200 s`,
- eksplicitna i Crank-Nicolsonova petlja su izvršavale **još jedan korak** na
  `step == nSteps`, pa su završne vrijednosti bile za t = 155 s, a ne 150 s
  (91.6484 / 90.9039 umjesto 90.6825 / 89.9246),
- umjesto analitičkog rješenja u t = 150 s (`89.9183 °C`) ispisivao je
  „Stacionarno analiticki: 110.00 °C“, što nije analitičko rješenje u toj tački.

Navedeno je ispravljeno u `book/Chapter7.cs`, tako da sada program ispisuje isto
što i knjiga.

Preostale razlike (ne utiču na rezultat):

| Knjiga | Repo |
|---|---|
| `rho_c` | `rho_cp` |
| `var (K_static, _) = mesh.Assemble();` | `var (K_static, F_static) = ...` (`F_static` se ne koristi) |
| `.C` u ispisima | `°C` |

### Izlaz

Program sada daje identične brojeve kao blok u knjizi:

```
  Reducirani sistem: C22 = 2000, K22 = 20, R = 2200
  Kriticni korak (eksplicitna shema): dt_kr = 200 s
  dt = 5 s, nSteps = 30
  ...
  Eksplicitni Euler: theta2 = 90.6825 °C
  Crank-Nicolson:    theta2 = 89.9246 °C
  Analiticko:        theta2 = 89.9183 °C
```

Jedina razlika je `.C` u knjizi prema `°C` u programu.

### Slika

Model na slici je isti kao u kodu (`K22 = 20`, `C22 = 2000`, `R = 2200`), pa su
krive numerički ispravne. Nedostaci:

1. **Vremenska osa:** slika pokriva 0–300 s (`nSteps = 60` u
   `plot_zad_08_02.py`), a program računa 0–150 s (`nSteps = 30`). Čitaoc ne može
   da poveže tabelu (do 150 s) sa slikom (do 300 s).
2. **Nema analitičke krive** `ϑ₂(t) = 110 − 90·e^(−t/100)`, iako tekst poredi
   numeriku sa analitikom u t = 150 s (89.9183 °C). Prikazana je samo
   horizontalna linija stacionarnog stanja 110 °C.
3. Nema oznake tačke t = 150 s u kojoj se vrši poređenje.

**Šta promijeniti:** produžiti program na `nSteps = 60` (ili skratiti sliku na
150 s), dodati analitičku krivu i vertikalnu oznaku t = 150 s.

---

## 2. Zadatak 7.03 — koncentrisani kapacitet, čelična kugla

**Lokacije u knjizi:** listing 1450–1471 (samo dio (c)), izlaz 1475–1485,
slika 1495 (`py_plot/Zad_07_03/zad_07_03_kugla.pdf`).

### Kod

U knjizi je prikazan samo isječak numeričkog dijela (c), sa hardkodiranim
`tau = 888.9`, dok `book/Chapter7.cs` sadrži kompletno rješenje:

- (a) Biotov broj (`Lc`, `Bi`),
- (b) `V`, `A`, `tau`,
- (c) eksplicitni Euler sa kolonom apsolutne greške.

Isječak iz knjige nije samostalan program (nema `Main`, nema proračuna `tau`,
nema ispisa (a) i (b)).

### Izlaz

Izlaz u knjizi **ne odgovara** ni isječku iz knjige. Egzaktne vrijednosti za
`tau = 888.9 s`, `dt = 10 s` su:

| t [s] | num (egzaktno) | an (egzaktno) | num (knjiga) | an (knjiga) |
|---|---|---|---|---|
| 0 | 500.00 | 500.00 | 500.00 | 500.00 |
| 10 | 494.66 | 494.69 | 494.66 | 494.68 |
| 20 | 489.37 | 489.43 | 489.37 | 489.42 |
| 30 | 484.15 | 484.24 | 484.14 | 484.21 |
| 100 | 449.19 | 449.46 | **449.62** | **449.92** |
| 200 | 403.81 | 404.30 | **404.20** | **404.73** |
| 300 | 363.29 | 363.94 | 363.20 | 363.91 |

Odstupanje u t = 100 s je 0.43 °C (num) i 0.46 °C (an), u t = 200 s 0.39/0.43 °C.
Tekst ispod tabele tvrdi odstupanje od 0.71 °C (0.2 %), dok je tačno 0.65 °C
(0.18 %).

### Slika

Model je ispravan (`tau = 888.9`, `dt = 10`), ali:

1. **Vremenska osa:** slika 0–600 s (`nSteps = 60`), program 0–300 s
   (`nSteps = 30`).
2. Numeričke tačke se crtaju svakih 50 s, a tabela ispisuje 0/10/20/30/100/200/300 s.
3. Nema oznake tačke t = 300 s (363.29 prema 363.94 °C), koju tekst komentariše.

**Šta promijeniti:** uskladiti osu sa programom (ili proširiti program na 600 s),
označiti t = 300 s i uskladiti markere sa vremenima iz tabele.

---

## 3. Zadatak 7.04 — 2D nestacionarna ploča

**Lokacije u knjizi:** listing 1530–1667, izlaz 1671–1697, slika 1710
(`py_plot/Zad_07_04/zad_07_04_ploca.pdf`).

### Kod

Algoritam je isti, ali listing u knjizi ima dvije greške:

1. **Ispis je iza ažuriranja.** U knjizi `Console.WriteLine` stoji na kraju
   petlje, pa red označen sa `t = 0` prikazuje temperaturu poslije prvog koraka
   (t = 50 s); svi redovi su pomjereni za jedan korak. U repou se ispisuje prije
   ažuriranja, što je ispravno — knjigu treba uskladiti sa repoom.
2. **Skup redova ne odgovara uslovu ispisa.** Uslov u listingu je
   `step <= 5 || step % 20 == 0`, što daje redove 0, 50, 100, 150, 200, 250,
   1000, 2000, 3000, 4000, 5000 s, a izlaz u knjizi sadrži i red **500 s** —
   dakle izlaz nije nastao iz prikazanog listinga.

Ostale razlike su kozmetičke: `A_e`/`Ae`, komentari, `.C`/`°C`.

### Izlaz — knjiga nije fizički konzistentna

Knjiga: `23.889 @ 50 s`, `27.259 @ 100 s`, …, `41.016 @ 2000–5000 s`, a zatim
„Krajnja temperatura: 41.02 °C“ i „Stacionarno MKE: 40.00 °C“.

Program (ispravno): `20.031 @ 50 s`, …, `22.883 @ 5000 s`.

Provjera sa bibliotekom (`Mesh2D`):

- `K[4,4] = 5.6`, `C[4] = 180 000 J/K` → `τ = C/K = 32 143 s`,
- stacionarno stanje za date granične uslove: **tačno 40.00 °C**,
- u t = 5000 s: `20 + 20·(1 − e^(−5000/32143)) = 22.883 °C` ✓.

Dakle: knjiga prikazuje temperaturu **iznad** stacionarne (41.02 > 40.00), što je
nemoguće za ovaj model, a objašnjenje u tekstu („razlika potiče od grube mreže“)
nije tačno — gruba mreža od 8 trouglova daje tačno 40.00 °C u stacionarnom stanju.

Takođe, zadatak traži praćenje „do približnog dostizanja stacionarnog stanja“, a
5000 s je samo ≈ 0.16 τ. Za dostizanje stacionarnog stanja potrebno je ~200 000 s
(`dt = 50 s` je stabilno; granica stabilnosti je `2C/K ≈ 64 286 s`).

Predlog produžene tabele (`nSteps = 4000`, tj. 200 000 s):

| t [s] | 0 | 5 000 | 10 000 | 25 000 | 50 000 | 75 000 | 100 000 | 125 000 | 150 000 | 200 000 |
|---|---|---|---|---|---|---|---|---|---|---|
| θ₅ [°C] | 20.000 | 22.883 | 25.351 | 30.817 | 35.784 | 38.064 | 39.111 | 39.592 | 39.813 | 39.960 |

### Slika — greška u matrici [K]

`plot_zad_08_04.py` sama sklapa [K] i pri tome dijeli sa dodatnim faktorom 4:

```python
coeff = lam*d/(2*Jdet)
K[idxs[a], idxs[b]] += coeff*(bs[a]*bs[b] + cs[a]*cs[b])/4.0   # <-- greška
```

Za linearni trougao je `K_ij = λd/(2|J|)·(b_i b_j + c_i c_j)` — bez dijeljenja sa 4.
Zbog toga je u slici `K[4,4] = 1.4` umjesto `5.6`, vrijeme relaksacije je
`128 571 s` umjesto `32 143 s`, a kriva u t = 10 000 s pokazuje **21.50 °C**
umjesto **25.35 °C**.

Dodatno: osa ide do 10 000 s, pa se nacrtana linija stacionarnog stanja (40 °C)
ne dostiže — slika prividno protivrječi i tabeli i tekstu.

**Šta promijeniti:**

- ukloniti `/4.0` u `plot_zad_08_04.py` (ili koristiti [K] iz `Mesh2D`),
- produžiti osu na ~200 000 s (uz `nSteps = 4000`) da se vidi dostizanje 40 °C,
- generisati sliku iz izlaza programa.

---

## 4. Zadatak 7.05 — kaljenje čeličnog cilindra

**Lokacije u knjizi:** listing 1812–2009, izlaz 2013–2036, slika 2072
(`py_plot/Zad_07_05/zad_07_05_kaljenje.pdf`).

### Kod

Listing u knjizi je stara verzija: koncentrisana matrica kapaciteta **nema faktor
2πr**, a površine konvekcije koriste punu dužinu ivice po čvoru (1.5× veća
površina). U repou je to ispravljeno (vidi prethodnu analizu):

- `C_i = ρ·c_p·2π·A_e/12·(r_i + 3·r̄_e)` → `C_ukupno = 95.72 J/K = ρc_pV`,
- konzistentne površine ivica → `A_ukupno = 4.9087·10⁻³ m² = 2πRH + 2πR²`.

Uz to, listing u knjizi koristi `nodes[si].X`, a `Node` u biblioteci ima
property `x` — listing se ne može kompajlirati.

### Izlaz

Tabela u knjizi je fizički nemoguća: površina bi po njoj morala da odvede
**118 kJ** do 60 s, a uzorak iznad vode ukupno sadrži **79 kJ**. Ispravan program
daje:

| t [s] | 0 | 6 | 12 | 18 | 24 | 30 | 36 | 42 | 48 | 54 | 60 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| θ_center | 850.0 | 795.9 | 734.8 | 680.4 | 631.2 | 586.3 | 545.0 | 506.5 | 422.0 | 269.7 | 169.5 |
| θ_mid | 850.0 | 805.9 | 754.1 | 704.0 | 656.2 | 611.2 | 569.0 | 529.7 | 482.7 | 365.2 | 228.9 |
| θ_surf | 850.0 | 772.8 | 712.3 | 658.7 | 610.5 | 566.7 | 526.6 | 486.5 | 380.6 | 223.0 | 135.5 |

Kontrola: `dt = 0.02 s` daje 169.1/228.0/135.2 °C; nezavisni model sa finom
mrežom (20×40 kontrolnih zapremina) daje 154/208/128 °C — gruba mreža od 8 KE
je ~10 % iznad.

### Slika

`plot_zad_08_05.py` uopšte ne koristi MKE: to je pojednostavljeni 3-čvorni
lumped model („approximate model“). Zbog toga se krive razlikuju od programa:

| t [s] | program (MKE) | slika (lumped model) |
|---|---|---|
| 6 | 795.9 / 805.9 / 772.8 | 797.2 / 780.6 / 758.5 |
| 60 | 169.5 / 228.9 / 135.5 | 74.1 / 68.3 / 61.5 |
| 120 | 29.8 / 30.6 / 29.1 | 26.4 / 26.3 / 26.2 |

Razlikuje se čak i raspored krivih: u MKE je najtopliji čvor „sredina“ (805.9 °C
u t = 6 s), a na slici je najtopliji centar. Slika je i vremenski duža (120 s
prema 60 s u programu).

**Šta promijeniti:** sliku generisati iz izlaza ispravljenog programa (0–60 s ili
produžiti program na 120 s), sa tri MKE krive (center/mid/surface) i linijom
ϑ∞ = 25 °C. Tekst diskusije (595/703/192 °C, gradijent > 500 K) treba zamijeniti
novim brojevima; maksimalna razlika centar–površina je ≈ 51 K (t ≈ 51.5 s), a
prelaz u mjehurasto isparavanje nastupa na ≈ 40.3 s.

---

## Zajedničke preporuke (primijenjene)

1. **Listing = kod.** Listing u knjizi generisati iz `book/Chapter7.cs` (ili
   provjeriti skriptom), da se izbjegnu ručno prepisane varijante. Trenutno se
   `7.03` prikazuje samo kao isječak, dok su `7.02`, `7.04` i `7.05` prikazani
   kao cijeli fajl — uskladiti način prikaza.
2. **`.C` → `°C`.** Program ispisuje `°C`; u svim `consolecode` blokovima
   zamijeniti `.C` sa `°C` (UTF-8 je već podržan).
3. **`nodes[...].X` → `nodes[...].x`** u listingu 7.05 (i provjeriti ostale).
4. **Slike iz programa.** `py_plot` skriptovi reimplementiraju modele i zato se
   razilaze (7.04: [K]/4; 7.05: drugi model). Preporuka: program opcionalno
   ispisuje CSV (`t, center, mid, surface`), a skripta samo crta taj CSV.
5. **Uskladiti vremenske ose** programa, tabele i slike (7.02: 150/300 s,
   7.03: 300/600 s, 7.04: 5 000/10 000/200 000 s, 7.05: 60/120 s).
6. **Provjeriti brojeve u tekstu** koji se pozivaju na tabele: 7.03 („0.71 °C“,
   „363.20/363.91“), 7.04 („41 °C“, „razlika od grube mreže“), 7.05 (cijela
   diskusija).

## Reprodukcija

```bash
dotnet build ht-fem-code.slnx
dotnet run --project book -- 7.02
dotnet run --project book -- 7.03
dotnet run --project book -- 7.04
dotnet run --project book -- 7.05
```
