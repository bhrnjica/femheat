# Provjera poglavlja 6 — *Višedimenzijski problemi prenosa toplote*

Datum provjere: 06.12.2026.
Izvor knjige: `ht-fem-book/chapters/chapter06.tex` (2216 linija; poglavlje 6 nakon
uklanjanja poglavlja 4 i renumeracije — ranije poglavlje 7).
Kod: `ht-fem-code/book/Chapter6.cs` (zadaci 6.02 i 6.04).
Nezavisna provjera proračuna: `docs/verifikacija-poglavlje-6.py` (matrice se
ponovo formiraju iz formulacija u knjizi, bez korištenja `Chapter6.cs`).

> **Status: ispravke primijenjene 06.12.2026.** Tabela u sekciji 1 dokumentuje
> stanje *prije* ispravki. Primijenjeno je sljedeće (u `chapter06.tex`,
> `book/Chapter6.cs`, slici 6.4 i `res/packages.sty`):
>
> 1. **Formule (6.24) i (6.59)** prepisane: suma po Gaussovim tačkama
>    `Σ_p w_p (…)`, uz objašnjenje šeme po tipu elementa (trougao: 1 tačka u
>    centroidu, w = 1/2; četverougao: 2×2; tetraedar: 1 tačka u težištu, w = 1/6;
>    heksaedar: 2×2×2).
> 2. **Unakrsne reference**: „sekciji 6.5“ → „Poglavlju \ref{P06}“;
>    „Poglavlju \ref{P02}“ (3D elementi) → „\ref{P03}“.
> 3. **Tvrdnje o r = 0** (dvije) preformulisane: nema „numeričke nestabilnosti“;
>    objašnjen je nulti doprinos čvorova na osi i automatski uvjet simetrije.
> 4. **Uvod i završni pasus**: „bez gubitka tačnosti“ → „uz ispunjenu
>    pretpostavku osne simetrije rezultat je jednak punom 3D proračunu“.
> 5. **Diskusija 6.01** kvantifikovana: gruba mreža 15.18 °C, fina mreža
>    ≈48.8 °C, 1D rebro 48.5 °C, greška ≈33 K.
> 6. **Slike**: natpis 6.3 sada opisuje geometriju (dodato objašnjenje oznake
>    `r_v` u tekstu), natpis 6.4 opisuje 3D mrežu; iz slike 6.4 uklonjena zelena
>    linija-artefakt.
> 7. **Listinzi 6.02 i 6.04** regenerisani iz `book/Chapter6.cs` (kod je sada
>    identičan listingu); **console blokovi** su stvarni izlaz programa.
> 8. **6.02**: dodata tabela poređenja s ručnim proračunom (zadatak je to tražio),
>    pa izlaz sada sadrži i `--- Usporedba s ručnim proračunom (zadatak 6.01) ---`.
> 9. **Program**: ispisi i komentari s dijakriticima (`rješenje`, `čvorova`,
>    `Osno-simetrični`, `mješovitim`).
> 10. **Ostalo**: naziv biblioteke `femheat` (uskladen sa kodom, vidi §14),
>     `tabela` → `tablica`, naslov
>     poglavlja „Višedimenzionalni“, komentari `% Poglavlje 6` i `%Slika 6.x`.
> 11. **Layout**: prikaz baznih funkcija četverougla (86 pt prekoračenje) razdvojen
>     u dva reda; paragraf s `\texttt{ShapeDerivatives}` u `sloppypar`;
>     u `res/packages.sty` dodato `\DeclareUnicodeCharacter{03B6}{\ensuremath{\zeta}}`
>     (slovo ζ u komentarima koda 6.04).
> 12. **Slike — numeracija foldera**: folderi su pomjereni na brojeve poglavlja,
>     pa poglavlje 6 sada učitava `images/ch06/img_06_01..07` (ranije
>     `images/ch07/img_07_*`). Usput su usklađena i poglavlja 4 i 5:
>     `images/ch05` → `images/ch04` (ch. 4), `images/ch06` → `images/ch05` (ch. 5),
>     `img_07_*` → `img_06_*` (ch. 6). Stari, nekorišteni snimci izbrisanog
>     poglavlja 4 arhivirani su u `images/ch04_old/`. Reference u
>     `chapter04/05/06.tex` su ažurirane (19 + 12 + 7 slika); sve slike i dalje
>     postoje (provjereno skriptom).
> 13. **Oznake (label) — potpuno usklađene sa brojevima poglavlja** u poglavljima
>     4–7: `jed:0n-`, `tab:0n-`, `zad:0n-`, `sec:0n-`, `slika:img-0n-` i `P0n`
>     pomjereni su za jedan (npr. `jed:07-…` u poglavlju 6 → `jed:06-…`), zajedno
>     sa svim `\ref`/`\cite` referencama u ostalim poglavljima. PDF je ostao
>     nepromijenjen (310 stranica, iste figure).
> 14. **`py_plot` folderi** preimenovani po istom principu: `Zad_05_*` → `Zad_04_*`
>     (pogl. 4), `Zad_06_*` → `Zad_05_*` (pogl. 5), `Zad_07_01` → `Zad_06_01`
>     (pogl. 6); skripte i njihovi izlazi imaju nove nazive, a skripte su
>     pokrenute i provjerene. Neiskorišteni folderi izbrisanog poglavlja 4
>     arhivirani su u `py_plot/_arhiva/`.
> 15. **Naslovi u slikama poglavlja 5** (bili „Zadatak 6.1/6.3/6.5“) regenerisani
>     su kao „Zadatak 5.1/5.3/5.5“ i zamijenjeni u `images/ch05/img_05_08–11`.
>
> **Provjera nakon ispravki:** knjiga je rebuild-ana — **310 stranica, 0 grešaka,
> 0 upozorenja, 0 nedefinisanih referenci**; listinzi su identični kodu
> (`Chapter6.cs`) i console blokovi stvarnom izlazu programa; prikaz baznih
> funkcija više ne prekoračuje margine (86 pt → 0).
>
> **Nije primijenjeno** (svjesno): prikaz numeracije zadataka „6.1“ vs „6.02“
> (program i dalje ispisuje svoj ID; usklađivanje bi zahtijevalo izmjenu
> `res/packages.sty` i svih poglavlja).
>
> **Preostalo van ovog poglavlja:** listinzi u poglavljima 3–5 su stariji od koda
> i u `consolecode` blokovima prikazuju stare ID-e (npr. „Zadatak 6.02“ u
> poglavlju 5, gdje je stvarni ID programa `5.02`). To treba regenerisati istim
> postupkom kao u poglavlju 6 (listingi iz `Chapter4.cs`/`Chapter5.cs`, izlaz iz
> stvarnog rada programa).

---

## 1. Rezime nalaza

| Oblast | Nalaz | Status |
|---|---|---|
| Zadatak 6.01 — sve matrice, globalni sistem, RHS, rješenje | nezavisno reprodukovano do 2 decimale | ✓ tačno |
| Zadatak 6.01 — diskusija (konvergencija) | gruba mreža 15.18 °C, konvergirano ≈48.8 °C | ⚠ → **ispravljeno** (kvantifikovano) |
| Zadatak 6.02 — program | izlaz = ručni proračun (22.86/20.09/15.18) | ✓ tačno |
| Zadatak 6.02 — listing u knjizi | stari kod (klasa `Chapter7`, `Zadatak_07_02`, bez poređenja) | ✗ → **ispravljeno** (regenerisan) |
| Zadatak 6.02 — console blok | tabela poređenja koju program nije ispisivao; ASCII | ✗ → **ispravljeno** (stvarni izlaz + tabela u programu) |
| Zadatak 6.03 — analitika (77.14 °C) i matrice | nezavisno reprodukovano (1.667/−0.417, 0.222/0.111/0.056, f = 10 W) | ✓ tačno |
| Zadatak 6.04 — program | izlaz 100/77.14 °C, poklapa se s 6.03 | ✓ tačno |
| Zadatak 6.04 — listing i console | stari kod (`Chapter7`, `Zadatak 7.04`, `t1 = … .C`) | ✗ → **ispravljeno** |
| Literatura — Abramowitz & Stegun (Gaussovo pravilo) | A&S §25.4, str. 887–889, jed. 25.4.29–25.4.30, Tabela 25.4 (str. 916) | ✓ |
| Literatura — Hrnjica & Behrem 2022 (3 citata) | rad zaista modelira kaljenje osno-simetrično, α zavisi od T, α po površinama | ✓ (1 ⚠) |
| Formule numeričke integracije (trougao/tetraedar) | jed. (6.24) i (6.59) napisane kao tenzorski proizvod — vrijede **samo** za četverougao/heksaedar | ✗ → **ispravljeno** |
| Unakrsne reference | „sekciji 6.5“ (hardkodirano), „Poglavlje \ref{P02}“ za 3D elemente | ✗ → **ispravljeno** |
| Slike 6.3 i 6.4 | natpisi obećavaju granične uvjete, slike ih ne prikazuju; 6.4 je snimak ekrana tuđeg modela | ✗ → **ispravljeno** (natpisi + artefakt) |
| Numeracija/oznake starog poglavlja 7 | `% Poglavlje 7`, `%Slika 7.x`, `jed:07-*`, `zad:07-*`, `tab:07-*`, `slika:img-07-*`, `P07` | ⚠ |

---

## 2. Zadatak 6.01 — ručni proračun (linije 1359–1623)

### 2.1 Šta je provjereno

Formulacija je uzeta iz teksta: `[K₁⁽ᵉ⁾] = 2πλ ∫ BᵀB r dA`, s jednom Gaussovom
tačkom u centroidu (`∫ r dA = A·r_c` je tačno za linearni trougao), konvekcija
`[K₂] = 2π ∫ α N Nᵀ r dS` s 2-point Gaussom, `f = 2π ∫ α N ϑ∞ r dS`.

| Element | `B` (knjiga) | `B` (provjera) | `K₁` (knjiga) | `K₁` (provjera) |
|---|---|---|---|---|
| e₁ (1–2–5) | `[[−40,40,0],[0,−5,5]]` | isto | 20.944 / 21.271 / −0.327 | isto |
| e₂ (1–5–4) | `[[0,40,−40],[−5,0,5]]` | isto | 0.164 / 10.472 / 10.636 | isto |
| e₃ (2–3–6) | isto kao e₁ | isto | 52.360 / 53.178 / −0.818 | isto |
| e₄ (2–6–5) | isto kao e₂ | isto | 0.654 / 41.888 / 42.542 | isto |

- `K₂ = [[4.189, 2.094], [2.094, 4.189]]` ✓, `{f} = {125.66, 125.66} W` ✓
- Globalna matrica (str. 250 knjige) — svih 36 vrijednosti se poklapa, uključujući
  „neuobičajene“ `K₃₆ = 1.276` i `K₆₆ = 46.895`: u `K₃₆` ulazi `K₂₃⁽ᵉ³⁾ = −0.818`
  i `2.094` od konvekcije (nijedan drugi element ne spaja čvorove 3 i 6), a
  `K₆₆ = 0.818⁽ᵉ³⁾ + 41.888⁽ᵉ⁴⁾ + 4.189` (konvekcija) = 46.895 — provjereno.
- Redukovani sistem `[K_ff]` ✓, desna strana `{32.73, 196.35, −129.59} W` ✓.
- Rješenje: **22.859 / 20.091 / 15.183 °C** → u knjizi 22.86 / 20.09 / 15.18 ✓.

**Zaključak:** proračun u zadatku 6.01 je u cjelini tačan.

### 2.2 Glavni sadržajni nalaz — konvergencija

Tekst (linije 1618–1622) kaže da je 15.18 °C posljedica grube mreže i da
„s pogušćavanjem mreže temperatura konvergira ka vrijednosti iznad ϑ∞“. To je
tačno, ali nedovoljno: stvarna konvergirana vrijednost nije „malo iznad 20 °C“.

Nezavisni proračun (četverouglovi, ista geometrija i isti G.U.):

| Mreža | min ϑ | vrh (r = R) | vrh (r = 0) |
|---|---|---|---|
| 2 × 1 (≈ gustoća knjige) | 14.88 | 14.88 | 24.19 |
| 4 × 4 | 47.69 | 47.69 | 50.61 |
| 8 × 8 | 48.53 | 48.53 | 51.48 |
| 16 × 16 | 48.74 | 48.74 | 51.69 |
| 24 × 24 | 48.78 | 48.78 | 51.73 |

Kontrola 1D rebrom (R/H = 0.25, pa je cilindar „tanka šipka“):
`m = √(2α/(λR)) = 12.649 1/m`, `mH = 2.530`,
`ϑ(H) = 20 + 180/cosh(mH) = 48.50 °C` — poklapa se s MKE (48.78 °C).

Dakle gruba mreža iz knjige daje **grešku ≈ 33.5 K** na vrhu (15.18 umjesto ≈48.7),
a ne „nekoliko stepeni“. Preporuka za tekst:

> „Gruba mreža daje ϑ₆ = 15.18 °C, što je čak ispod temperature okoline — artefakt
> diskretizacije. Konvergirano rješenje na finoj mreži iznosi ≈48.8 °C (kontrola
> 1D rebrom: 48.5 °C), pa je greška grube mreže ≈33 K. Za inženjersku analizu
> ovakav primjer treba mrežu od najmanje 10×10 elemenata.“

Napomena: elementi u mreži iz knjige su 2.5 cm × 20 cm (odnos stranica 8:1), što je
i osnovni uzrok greške.

---

## 3. Zadatak 6.02 — program (linije 1625–1792)

*(Stanje prije ispravke; sada su listing i console regenerisani iz `Chapter6.cs`, a program ispisuje tabelu poređenja.)*

### 3.1 Izlaz programa (stvarno)

```
=== Zadatak 6.02: Osno-simetricni cilindar ===
MKE rjesenje s 4 trougla (izoparametarski)

Broj elemenata: 4, cvorova: 6

--- Rjesenje ---
  ϑ1 = 200.00 °C
  ...
  ϑ4 = 22.86 °C
  ϑ5 = 20.09 °C
  ϑ6 = 15.18 °C

=== Kraj zadatka 6.02 ===
```

Brojevi se poklapaju s ručnim proračunom ✓. Međutim, **program ne ispisuje tabelu
poređenja**, a zadatak (linija 1631–1632) traži: „Uporediti numeričko rješenje s
ručnim proračunom iz zadatka 6.01.“

### 3.2 Listing u knjizi ≠ kod *(stanje prije ispravke)*

Listing (linije 1644–1761) je stara verzija:

| Razlika | Knjiga | `Chapter6.cs` |
|---|---|---|
| klasa / metoda | `class Chapter7`, `Zadatak_07_02()` | `class Chapter6`, `Zadatak_06_02()` |
| naslov izlaza | `=== Zadatak 7.02 …` | `=== Zadatak 6.02 …` |
| tekst izlaza | „MKE rješenje“, „čvorova“ | „MKE rjesenje“, „cvorova“ (ASCII) |
| tabela poređenja | ima (sekcija 8) | **nema** |
| komentari | drugi tekst | drugi tekst |

Poklapanje redova: **59 %** (86 prema 101 efektivna reda).

### 3.3 Console blok ≠ izlaz *(stanje prije ispravke)*

Blok (1765–1790) ispisuje `=== Zadatak 7.02 …`, „čvorova: 6“ i cijelu tabelu
poređenja („Čvor | Program | Ručno | Razlika“) — ništa od toga program ne daje.

### 3.4 Ostalo

- Linija 1626: „korištenjem `femheat` biblioteke“ — **riješeno**: namespace je
  preimenovan u `femheat` u cijelom rješenju (vidi §14).
- Program ispisuje ASCII (`Rjesenje`, `cvorova`, `Osno-simetricni`), dok ga knjiga
  citira s dijakriticima — posljedica ručnog prepisivanja blokova.

---

## 4. Zadatak 6.03 — analitika i MKE (linije 1794–2091)

Nezavisno provjereno:

- analitičko rješenje `ϑ(z) = 100 − 80·(α/λ)·z/(1 + (α/λ)a) = 100 − 228.57 z` ✓,
  `ϑ(a) = 77.14 °C` ✓;
- `[K₁]`: dijagonala `λa/3 = 1.667 W/°C`, susjedni članovi `−λa/12 = −0.417` ✓;
  matrica u knjizi (8×8) se poklapa, uključujući nule između čvorova 5–6 i 6–7
  (za trilinearni heksaedar `K₁₍₅,₆₎ = 0` — provjereno);
- konvekcija na vrhu: `αA/36·[[4,2,1,2],…] = [[0.222,0.111,0.056,0.111],…]` ✓,
  `{f} = {10,10,10,10} W` ✓;
- redukovani sistem: `{f̃} = {135,135,135,135} W` ✓, suma reda `1.750` ✓
  (`λA/L·¼ + αA/4 = 1.25 + 0.5`), pa `ϑ_vrh = 135/1.75 = 77.14 °C` ✓.

**Zaključak:** zadatak 6.03 je u cjelini tačan (i analitika i MKE).

---

## 5. Zadatak 6.04 — program (linije 2093–2212)

*(Stanje prije ispravke; sada su listing i console regenerisani iz `Chapter6.cs`.)*

- Program daje `ϑ1..ϑ4 = 100.00 °C`, `ϑ5..ϑ8 = 77.14 °C` ✓ — poklapa se s 6.03.
- Listing (2116–2177) je stara verzija (`Chapter7`, `Zadatak_07_04`, `t{i+1} … .C`,
  `lambda` s komentarima „W/(m.C)“).
- Console blok (2188–2205) ispisuje `=== Zadatak 7.04 …` i `t1 = 100.00 .C`,
  a program ispisuje `=== Zadatak 6.04 …` i `ϑ1 = 100.00 °C`.
- Poklapanje listinga s kodom: **39 %**.

---

## 6. Literatura u poglavlju 6

Ukupno **6 lokacija / 9 pojavljivanja / 3 izvora**.

| Linija | Tvrdnja | Izvor | Dio izvora (provjereno) | Ocjena |
|---|---|---|---|---|
| 37 | numerička integracija Gaussovim pravilom | Hrnjica 2022 + Abramowitz & Stegun 1964 | A&S §25.4 *Integration Formulas of Gaussian Type*, str. 887–889, jed. (25.4.29)–(25.4.30); Tabela 25.4 (str. 916) s apscisama i težinama | ✓ (A&S); Hrnjica = vlastita knjiga, sadržaj nije nezavisno provjerljiv |
| 487 | isto | isto | isto | ✓ |
| 1200 | isto (3D) | isto | isto | ✓ |
| 580 | kaljenje cilindričnih uzoraka modelira se osno-simetrično | Hrnjica & Behrem 2022 | §3.1 *Experimental setup*, str. 25 (AISI 304, 850 °C, 4 termopara); §3.2 str. 25–26 (osno-simetrični FEM, IHTP) | ✓ |
| 614 | α zavisi od temperature površine zbog režima hlađenja | Hrnjica & Behrem 2022 | §1, str. 17: tri faze (filmsko, mjehurasto, konvekcija), HTC kroz tri opsega vrijednosti | ✓ |
| 653 | α_R i α_B mogu se razlikovati zbog orijentacije prema gravitaciji i dinamike fluida | Hrnjica & Behrem 2022 | §1 str. 17 i §3.2 str. 25–26: HTC se estimira odvojeno za Γ1 (dno), Γ2 (omotač), Γ3 (vrh) i oni se razlikuju; objašnjenje preko gravitacije nije eksplicitno u radu | ⚠ djelimično |

### Preporuka — nedostajući citati

Teorijski dio (osno-simetrična i 3D formulacija) gotovo da nema literaturu, dok
poglavlje 7 ima ispravne reference. Predlažem dodati:

- **Nithiarasu i sar. 2016**, pogl. 5: §5.6 *Axisymmetric Problems* (str. 148) i
  §5.6.1 *Galerkin Method for Linear Triangular Axisymmetric Elements* (str. 150)
  — uz odjeljak 6.2; §5.5 *Three-dimensional Problems* (str. 146) — uz odjeljak 6.3.
- **Taler & Ocłoń 2014** (str. 1604–1633) — uz uvodni pregled MKE za prenos toplote.
- Po želji: **Zienkiewicz & Taylor**, vol. 1 (već citiran u knjizi) za izoparametarsku
  formulaciju.

Sve ove stranice su već provjerene u prethodnom izvještaju (`docs/poglavlje-7-citati.md`).

---

## 7. Tehničke greške u tekstu

### 7.1 Formule numeričke integracije (najvažnije) — **ispravljeno**

**a) Jed. (6.24) — `\label{jed:07-22}`, linije 490–497** — matrica kondukcije za osno-simetrični problem
aproksimira se **dvostrukom** sumom `Σ_g Σ_h w_g w_h […]`. To je oblik za
**četverougao** (`[−1,1]²`). Za **trougao** (koji se koristi u zadatku 6.01!) važi
jednostruka suma po tačkama u jediničnom simpleksu, npr. jedna tačka u centroidu
`(1/3, 1/3)` s težinom `1/2` (površina referentnog trougla), što pomnoženo s `det J`
daje fizičku površinu `A` — tačno kako je urađeno u zadatku 6.01. Ista formula se
ne može primijeniti na oba tipa elementa.

**b) Jed. (6.59) — `\label{jed:07-55}`, linije 1203–1210** — analogno: **trostruka** suma je
tenzorski proizvod za **heksaedar**; za **tetraedar** (koji poglavlje takođe
obrađuje, §3.4) važi npr. jedna tačka u centroidu `(1/4,1/4,1/4)` s težinom `1/6`
(što pomnoženo s `det J = 6V` daje `V`).

Predlog: napisati opštu formu `[K₁] ≈ 2πλ Σ_{g} w_g B_gᵀB_g r_g det J_g` (odn.
bez `2π` u 3D) i u tabeli dati `w_g` i tačke po tipu elementa, ili razdvojiti
formule za trougao/četverougao i tetraedar/heksaedar.

### 7.2 Unakrsne reference — **ispravljeno**

- **Linija 1283**: „analogno proceduri opisanoj u **sekciji 6.5**“ — hardkodirano.
  Dvodimenzionalno poglavlje je sada **poglavlje 5**, a sklapanje je tamo
  §5.3 *Sklapanje globalne matrice* (ili §5 *Globalna matrična jednačina*).
  Treba `\ref{sec:06-globalna}` (ili „sekcija 5.3“).
- **Linija 843**: „Kao što je opisano u **Poglavlju \ref{P02}**, za 3D analizu
  koriste se dvije osnovne familije elemenata“ — 3D elementi (tetraedar, heksaedar,
  bazne funkcije) opisani su u **poglavlju 3** (`\ref{P03}`), a poglavlje 2 ih samo
  uzgred spominje. Ispraviti u `\ref{P03}` (kao što je već urađeno na linijama
  949, 964, 1013).

### 7.3 Tvrdnje koje treba preformulisati — **ispravljeno**

| Linija | Sada | Problem |
|---|---|---|
| 63–66 | „bez gubitka tačnosti u odnosu na potpuni 3D model“ | Tačno samo **ako** je pretpostavka osne simetrije zadovoljena; inače je model aproksimacija. |
| 712–717 | „bez žrtvovanja tačnosti u odnosu na punu 3D analizu“ | isto. |
| 666 | „Na osi simetrije (r = 0) dovoljna je rjeđa mreža jer su gradijenti mali“ | `∂ϑ/∂r = 0` samo **u** osi; radijalna promjena temperature postoji, pa mreža ne smije biti proizvoljno rijetka. |
| 685–690 | „faktor r postaje nula u čvorovima na osi, što može dovesti do numeričke nestabilnosti u integraciji“ | Netočno: Gaussove tačke su u unutrašnjosti elementa (`r > 0`), integral je gladak; `r = 0` u čvorovima ne izaziva nestabilnost. Treba reći da čvorovi na osi imaju manji doprinos (množilac `2πr → 0`) i da je uvjet `∂ϑ/∂r = 0` automatski zadovoljen simetrijom. |

### 7.4 Ostalo

- Linija 1: komentar `% Poglavlje 7` (poglavlje je 6).
- Komentari iznad slika: `%Slika 7.1` … `%Slika 7.7` (linije 145, 209, 597, 803,
  858, 1374, 1600) — u PDF-u su slike 6.1–6.7.
- Naslov poglavlja je „**Višedimenzijski**“, a tijelo teksta koristi
  „višedimenzionalnih“ (linija 16) i poglavlje 7 „Višedimenzionalni“ — uskladiti
  (predlažem „Višedimenzionalni“, kao u poglavlju 7).
- Tekst koristi „u tabeli“ (linije 1388, 1824), a natpisi tabela su „**Tablica** 6.x“ —
  uskladiti termin („tablica“).

---

## 8. Slike — **ispravljeno** (natpisi i artefakt)

| Slika | Natpis | Stvarni sadržaj | Ocjena |
|---|---|---|---|
| 6.1 | Osno-simetrična domena s graničnim uvjetima | domena, Γ1/Γ2/Γ3, `q_αΓ`, `q_λ` | ✓ |
| 6.2 | Diskretizacija trouglim i četverouglim KE | cilindar + mreža + KE s lokalnim čvorovima | ✓ |
| 6.3 | „Meridijanski presjek … **s graničnim uvjetima** pri kaljenju“ | samo geometrija (H, `r_v`), **bez** graničnih uvjeta | ✗ natpis |
| 6.4 | „Trodimenzionalna domena **s graničnim uvjetima**“ | snimak ekrana mreže tuđeg modela (mehanički dio), bez oznaka ∂Ω1/∂Ω2/∂Ω3, sa zelenom linijom-artefaktom | ✗ natpis i kvalitet |
| 6.5 | Tetraedarski i heksaedarski KE u fizičkim i prirodnim koordinatama | tačno, uključujući numeraciju čvorova iz jed. (6.46)/(6.48) → `jed:07-42`/`jed:07-44` | ✓ |
| 6.6 | Geometrija, G.U. i mreža KE | mreža 4 KE s legendom G.U. | ✓ |
| 6.7 | Konturni prikaz rješenja (4 KE, 6 čvorova) | vrijednosti 22.9/20.1/15.2 (zaokruženo na 1 decimalu), tekst daje 22.86/20.09/15.18 | ✓ uz sitnu neusklađenost |

Dodatno:

- Slika 6.3 koristi oznaku **`r_v`**; sada je u tekstu objašnjeno da je to
  poluprečnik uzorka `R`.
- Slike 6.6 i 6.7 generiše `py_plot/Zad_06_01/plot_zad_06_01_*.py`; izlaz se
  kopira u `images/ch06/img_06_06.pdf` i `img_06_07.pdf`.
- **Slike su premještene (06.12.2026):** poglavlje 6 sada učitava
  `images/ch06/img_06_01–07`; poglavlja 4 i 5 pomjerena su na `images/ch04` i
  `images/ch05`, a stari snimci izbrisanog poglavlja 4 arhivirani su u
  `images/ch04_old/`.

---

## 9. Numeracija, oznake i tragovi starog poglavlja 7

Poglavlje je nekada bilo 7; nakon renumeracije oznake nisu mijenjane:

| Oznaka | Primjeri | Posljedica |
|---|---|---|
| `\label{P07}` (linija 4) | unakrsne reference iz poglavlja 7 | radi (labela je jedinstvena), ali ime ne odgovara broju 6 |
| `jed:07-01 … jed:07-60` | sve jednačine | Isto; u PDF-u su jednačine (6.1)–(6.60) |
| `zad:07-01 … 04` | zadaci | `\ref` daje 6.1–6.4 ✓ |
| `tab:07-01 … 04`, `slika:img-07-01 … 07` | tabele/slike | ✓ numerički |
| `%Slika 7.x`, `% Poglavlje 7` | komentari | zastarjeli |

Napomena: ista „offset“ situacija postoji u svim poglavljima (poglavlje 5 koristi
`jed:06-*`), pa je to sistemska, a ne greška samo ovog poglavlja. Ako se oznake
mijenjaju, treba to uraditi sinhrono za sva poglavlja.

---

## 10. Terminologija i stil

| Pojava | Primjer | Preporuka |
|---|---|---|
| `femheat` vs `NumIntegration` | linija 1626 | **riješeno** — biblioteka se sada zove `femheat` |
| ASCII izlaz | `Rjesenje`, `cvorova`, `mjesovitim`, `.C` u listingama/console blokovima | regenerisati blokove iz stvarnog izlaza (UTF-8 `ϑ`, `°C`, `č`) |
| Brojevi zadataka | naslovi „Zadatak 6.1“, izlaz programa „Zadatak 6.02“ | odlučiti: ili `label = \thechapter.\arabic*` → 6.1 (i program da ispisuje 6.1), ili dvije decimale svuda; trenutno je neusklađeno i u poglavlju 7 |
| `tabela` / `Tablica` | tekst vs natpisi | uskladiti |
| `Višedimenzijski` / `višedimenzionalni` | naslov vs tijelo | uskladiti |

---

## 11. Preporuke po prioritetu

**Visok prioritet (utječe na tačnost/razumijevanje):**

1. Prepisati jed. (6.24) i (6.59) tako da vrijede za trougao/tetraedar (jednostruka
   suma s težinama po tipu elementa) — ili eksplicitno reći da su to formule za
   četverougao/heksaedar.
2. Ispraviti „sekciju 6.5“ (linija 1283) → `\ref{sec:06-globalna}` / „sekcija 5.3“.
3. Ispraviti `\ref{P02}` (linija 843) → `\ref{P03}`.
4. U zadatku 6.01 kvantifikovati konvergenciju (≈48.8 °C na finoj mreži; greška
   grube mreže ≈33 K) — trenutna diskusija ostavlja pogrešan utisak da je razlika mala.
5. Ispraviti tvrdnje o `r = 0` (linije 666 i 685–690).
6. Uskladiti natpise slika 6.3 i 6.4 sa sadržajem (ili dopuniti slike graničnim
   uvjetima); ukloniti artefakt sa slike 6.4.

**Srednji prioritet:**

7. Regenerisati listinge 6.02 i 6.04 iz `book/Chapter6.cs` (kao što je urađeno za
   poglavlje 7) i console blokove iz stvarnog izlaza.
8. Dodati tabelu poređenja u `Zadatak_06_02()` (ili ukloniti zahtjev iz postavke).
9. Uskladiti numeraciju zadataka (6.1 vs 6.02) — odluka na nivou knjige.
10. Dodati literaturu za osno-simetričnu i 3D formulaciju (Nithiarasu §5.6/§5.5,
    Taler & Ocłoń).

**Nizak prioritet (kozmetika):**

11. `% Poglavlje 7`, `%Slika 7.x`, `femheat`, `tabela/Tablica`,
    `Višedimenzijski/višedimenzionalni` — **sve primijenjeno** (uključujući
    preimenovanje `py_plot` foldera i labela).

---

## 12. Ograničenja provjere

- **Hrnjica 2022** (vlastita knjiga autora) nije dostupna u ovoj sesiji, pa je
  citat provjeren samo kao „tema odgovara“ (Gaussova integracija u MKE), bez
  provjere stranice.
- Slike 6.1–6.5 su vektorski crteži bez izvornog koda; provjeren je sadržaj
  (vizuelno) i usklađenost s natpisima, ne i proces nastanka.
- Proračuni su provjereni nezavisnom implementacijom (Python) i programom
  (`dotnet run --project book -- 6.02` / `6.04`), ne ručnim prepisivanjem brojeva.

---

## 13. Reprodukcija provjere

```bash
# nezavisna verifikacija matrica i rješenja (Python, numpy)
python3 docs/verifikacija-poglavlje-6.py

# programi iz knjige
dotnet run --project book -- 6.02
dotnet run --project book -- 6.04

# knjiga (0 grešaka, 0 upozorenja)
cd ht-fem-book && latexmk -pdf main.tex
```

---

## 14. Poglavlja 3–5 — listinzi i izlazi (naknadno, 06.12.2026)

Nakon usklađivanja numeracije u poglavljima 4–7, ustanovljeno je da su listinzi
i `consolecode` blokovi u poglavljima 4 i 5 stariji od koda (npr. u poglavlju 5
pisalo je „Zadatak 6.02“, dok program ispisuje `5.02`). Urađeno je sljedeće:

| Poglavlje | Listinzi | Izlazi | Napomena |
|---|---|---|---|
| 4 | 4 (4.02, 4.05, 4.07, 4.09) | 4 | regenerisani iz `book/Chapter4.cs` i stvarnog rada programa |
| 5 | 3 (5.02, 5.04, 5.06) | 3 | isto, iz `book/Chapter5.cs` |
| 3 | 5 (isječci biblioteke) | — | ispravljeno ime klase `Jakobijan` → `Jacobian` (tekst je već pisao `Jacobian`) |

Provjereno skriptom: **svaki listing je identičan metodi u kodu**, a svaki
`consolecode` blok je identičan stvarnom izlazu programa.

### Popravke u programima (pogl. 4)

- `k₁`, `k₂`, `k₃` se ispisuju s `F4` (ranije je izlazilo
  `1.7500000000000002 W/°C`).
- Uklonjeni „kombinujući“ znaci koje LaTeX ne može prikazati u verbatim bloku:
  `r̄` → `rbar`, `q̇` → `qdot`.

### Nove deklaracije Unicode znakova (`res/packages.sty`)

Dodato je `amssymb` i deklaracije za znakove iz izlaza programa: indeksi
`₁–₅`, `Δ`, `Σ`, `η`, `→`, `−`, `✓`, `✗`, `•` (uz ranije `°`, `²`, `³`, `·`,
`×`, `ϑ`, `λ`, `α`, `π`, `ρ`, `∞`, `∫`, `≈`, `ζ`).

### Stanje nakon ispravki

- Knjiga: **312 stranica, 0 grešaka, 0 upozorenja**.
- Svi natpisi u izlazima odgovaraju poglavlju (4.02–4.09, 5.02–5.06,
  6.02/6.04, 7.02–7.05) — provjereno u PDF-u.
- Preostaje jedino odluka o prikazu numeracije zadataka („6.1“ u naslovu vs
  „6.02“ u izlazu programa), koja zahtijeva izmjenu `res/packages.sty`.

---

## 15. Naziv C# biblioteke — `femheat` (06.12.2026)

Biblioteka se kroz cijelu knjigu i kod sada zove **`femheat`**; ranije ime
`NumIntegration` je uklonjeno.

- **Kod:** preimenovan `namespace NumIntegration` → `namespace femheat` u
  `src/` (10 fajlova) i `book/Chapter3–7.cs` (5 fajlova, `using femheat;`);
  izmijenjen i komentar/ispis u `Chapter4.cs`.
- **Knjiga:** 11 zamjena u `chapter03.tex` (isječak `using femheat;`),
  `chapter04.tex`, `chapter05.tex`, `chapter06.tex` i
  `orgininalni_zadaci_chapter5.tex`.
- **Listinzi/izlazi:** poglavlje 4 je regenerisano, pa se u listingu i izlazu
  sada vidi `femheat` (npr. `--- Provjera dužina konačnih elemenata (femheat) ---`).
- **Dokumentacija:** `README.md` i ovaj izvještaj ažurirani.
- **Link na biblioteku:** u poglavlju 3, na prvom spominjanju, dodata je rečenica
  sa linkom: „Biblioteka `femheat`, zajedno sa kompletnim projektom i primjerima,
  dostupna je na GitHub portalu: \url{https://github.com/bhrnjica/femheat} …“
  (u PDF-u je link klikabilan — provjereno `/Link` anotacijom).
- **Provjera:** `dotnet build ht-fem-code.slnx` — 0 grešaka; programi rade;
  u PDF-u **14× `femheat`, 0× `NumIntegration`**.
