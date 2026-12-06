# Literatura u poglavlju 7 — tabela citata i provjera izvora

Datum provjere: 06.12.2026.
Poglavlje: `ht-fem-book/chapters/chapter07.tex` (poglavlje 7 nakon renumeracije).
Bibliografija: `ht-fem-book/references.bib`.

Cilj provjere: za svaki citat utvrditi (a) na koju tvrdnju u poglavlju se odnosi,
(b) da li citirani izvor zaista obrađuje tu temu i (c) gdje se u izvoru to nalazi
(poglavlje / odjeljak / stranica / jednačina).

> **Status: ispravke primijenjene 06.12.2026.** Tabela u sekciji 3 dokumentuje
> stanje *prije* ispravki. Primijenjeno je sljedeće:
>
> 1. **α(θ) model (bivša linija 1840)** — uklonjena atribucija radu
>    Hrnjica & Behrem (2022); model je sada označen kao pojednostavljeni
>    ilustrativni model, bez citata.
> 2. **Tvrdnja o mreži (sada linija 2117)** — citat H&B zamijenjen sa
>    `\cite{Ozisik1993}` (sekcije 12-3 i 12-4) i
>    `\cite{NithiarasuLewisSeetharamuLewis2016}` (sekcija 14.5).
> 3. **`references.bib`** — Holman (2010, New York, `edition = {Tenth edition}`),
>    Lapidus (1999, Wiley-Interscience), Nithiarasu (uklonjen dupli autor),
>    Iserles (ISBN 0-521-55376-8), Taler (`editor = {R.B. Hetnarski}` i `note` sa
>    naslovom enciklopedije); **uklonjen `Johnson1987`** (bio je greškom pripisan
>    Morton & Mayers; to je knjiga C. Johnsona) — bibliografija ima 95 zapisa.
> 4. Knjiga je rebuild-ana (`latexmk -pdf main.tex`): 308 stranica, **0 grešaka,
>    0 upozorenja**, 95 `\bibitem`-a.
>
> Poslije ispravki poglavlje 7 ima **28 citata i 8 izvora** (H&B samo na liniji
> 1787, gdje tvrdnja jeste tačna); Nithiarasu 8, Taler 8, Morton 4, Lapidus 2,
> Özışık 2, Iserles 2, Holman 1.

---

## 1. Metod provjere

1. Iz `chapter07.tex` izvučeni su svi `\cite{...}` (skriptom, po linijama) — **28
   pojavljivanja, 8 različitih izvora**.
2. Za svaki izvor provjereni su **bibliografski podaci** preko Crossref API-ja,
   OpenLibrary i izdavačkih PDF-ova sa sadržajem (Wiley, Cambridge University Press).
3. Za **sadržaj** su korišteni puni tekstovi gdje su bili dostupni:
   - Nithiarasu i sar. (2016): službeni PDF sadržaja 2. izdanja (Wiley);
   - Morton & Mayers (2005): službeni PDF sadržaja 2. izdanja (CUP);
   - Iserles (1996): službeni PDF sadržaja (CUP);
   - Özışık (1993): kompletan sken 2. izdanja (sadržaj + poglavlje 12);
   - Holman (2010): kompletan sken 10. izdanja (sadržaj + §4-2);
   - Hrnjica & Behrem (2022): kompletan PDF rada (APEM 17(1), 16–32).
4. Za Taler & Ocłoń (2014) i Lapidus & Pinder (1999) puni tekst nije bio dostupan
   (Springer redirect na prijavu; Internet Archive primjerak pod ključem), pa je
   provjera za njih **na nivou naslova/sadržaja iz izdavačkih metapodataka**, što je
   u tabeli eksplicitno označeno.

Izvori provjere (URL-ovi):

- Crossref: `https://api.crossref.org/works/10.1007/978-94-007-2739-7_897`,
  `https://api.crossref.org/works/10.14743/apem2022.1.418`
- Wiley sadržaj: `https://media.wiley.com/product_data/excerpt/5X/04707562/047075625X-3.pdf`
- CUP sadržaj (Morton & Mayers): `https://www.gbv.de/dms/hebis-darmstadt/toc/128087498.pdf`
- CUP sadržaj (Iserles): `https://assets.cambridge.org/97805215/56552/toc/9780521556552_toc.pdf`
- Özışık (sken): `https://sina.sharif.ir/~moosavi/Ozisik%20Heat%20Conduction%20(ISBN%200471532568).pdf`
- Holman (sken): `http://sitlib.sethu.ac.in/e-books/Civil%20Engineering/Heat%20Tranfer%20%20JP%20Holman.pdf`
- APEM rad: `http://apem-journal.org/Archives/2022/APEM17-1_016-032.pdf`
- Lapidus & Pinder (1999, meki uvez): CiNii `https://ci.nii.ac.jp/ncid/BA43921404`

---

## 2. Bibliografski podaci — nalazi

| Ključ | Podaci u `references.bib` | Provjereno | Status |
|---|---|---|---|
| `NithiarasuLewisSeetharamuLewis2016` | Wiley, 2016, 2. izd. | ISBN 978-1-118-53543-1, 464 str., jan. 2016 | ⚠ → **ispravljeno** (dupli autor uklonjen) |
| `TalerOclon2014` | Springer, Encyclopedia of Thermal Stresses, str. 1604–1633, 2014 | Crossref: naslov, str. 1604–1633, 2014, tip `book-chapter` | ✓ (dodan `editor = {R.B. Hetnarski}`) |
| `Holman2010` | "Heat Transfer, Tenth edition", **2014**, `address = Dordrecht` | ISBN 9780073529363 = 10. izd., **2010**, McGraw-Hill, New York; LC `QC320.H64 2010` | ✗ → **ispravljeno**: 2010, New York, `edition = {Tenth edition}` |
| `Morton2005` | CUP, 2005, ISBN 0-521-60793-0 | ISBN odgovara 2. izd. (2005), 278 str. | ✓ |
| `Lapidus1999` | Wiley, **2003**, ISBN 0-471-35944-0 | ISBN 0-471-35944-0 = Wiley-Interscience meki uvez, **c1999** (xiv+677); original 1982 | ✗ → **ispravljeno**: 1999, Wiley-Interscience |
| `Ozisik1993` | Wiley, 1993, 2. izd. | ISBN 978-0-471-53256-9, 1993, 692 str., Wiley-Interscience | ✓ |
| `Iserles1996` | CUP, 1996, ISBN `0-521-55376` | ISBN 0-521-55376-8, 1996, 378 str. | ⚠ → **ispravljeno**: ISBN 0-521-55376-8 |
| `HrnjicaBehrem2022` | APEM 17(1):16–32, 2022 | Crossref: vol. 17, br. 1, str. 16–32, 15.03.2022. | ✓ |

---

## 3. Tabela citata (pojavljivanje po pojavljivanje)

Oznake: ✓ — izvor stvarno obrađuje tvrdnju (provjereno u tekstu izvora);
✓* — tema je nesumnjivo u domenu izvora, ali puni tekst nije bio dostupan pa
stranica nije provjerena (Taler & Ocłoń 2014); ⚠ — provjereno samo na nivou knjige
/ djelimično (Lapidus & Pinder; Nithiarasu za matricu [A]); ✗ — izvor ne sadrži
tvrdnju.

| # | Linija | Sekcija / mjesto | Tvrdnja u poglavlju | Izvor | Dio izvora (provjereno) | Ocjena |
|---|---|---|---|---|---|---|
| 1 | 36 | Uvod | Standardna literatura MKE za prenos toplote; "sveobuhvatne reference za nestacionarnu toplotnu analizu" | Nithiarasu i sar. 2016 | Pogl. 6 *Transient Heat Conduction Analysis*, str. 157–173 (cijelo poglavlje) | ✓ |
| 2 | 37 | Uvod | isto | Taler & Ocłoń 2014 | Enciklopedija, natuknica "Finite Element Method in Steady-State and Transient Heat Conduction", str. 1604–1633 | ✓* (provjereni naslov i obim) |
| 3 | 53 | 2.1 Sistem sa koncentrisanim kapacitetom | Kriterij primjenjivosti preko Biotovog broja, Bi = αL_c/λ ≪ 0.1 | Holman 2010 | Pogl. 4 *Unsteady-State Conduction* (str. 139–214); §4-2 *Lumped-Heat-Capacity System*, str. 141–143: Bi = h(V/A)/k, jed. (4-6), provjera "< 0.1" u primjeru na str. 142 | ✓ |
| 4 | 189 | 3.2 Polu-diskretna matrična jednačina | Suština polu-diskretizacije (razdvojena prostorna i vremenska diskretizacija) | Nithiarasu i sar. 2016 | §6.3 *Numerical Solution*, str. 159–162; §6.3.2 *Galerkin Method*, str. 160 | ✓ |
| 5 | 189 | isto | isto | Taler & Ocłoń 2014 | isto kao #2 | ✓* |
| 6 | 206 | 3.2 Polu-diskretna matrična jednačina | Matrica kapaciteta C_ij = ∫ ρc N_i N_j dΩ | Nithiarasu i sar. 2016 | §6.3.2, str. 160–162; §15.2.6 *Mass Matrix and Mass Lumping*, str. 412 | ✓ |
| 7 | 511 | 5.1 Kriterij stabilnosti za eksplicitnu shemu | Uvjet stabilnosti ograničava veličinu vremenskog koraka | Taler & Ocłoń 2014 | natuknica o nestacionarnoj MKE (stabilnost shema) | ✓* |
| 8 | 511 | isto | isto | Nithiarasu i sar. 2016 | §6.5 *Stability*, str. 169; §6.4.1 *Time Discretization – FDM*, str. 163 | ✓ |
| 9 | 513 | 5.1 | Uvjet se izvodi analizom svojstvenih vrijednosti sistema | Morton & Mayers 2005 | §2.7 *Fourier analysis of the error*, str. 19; §5.5–§5.6, str. 157–166 (analiza stabilnosti) | ✓ (uz napomenu: Morton koristi Fourier/von Neumann, ne "svojstvene vrijednosti") |
| 10 | 513 | isto | isto | Lapidus & Pinder 1999 | poglavlja o rješavanju paraboličkih JDP i analizi stabilnosti (provjereno na nivou knjige) | ⚠ |
| 11 | 517 | 5.1 | Δt_kr ≤ (ρc/(2λ))·l² za 1D linearne elemente | Taler & Ocłoń 2014 | natuknica o eksplicitnoj shemi | ✓* |
| 12 | 526 | 5.2 | Fo = λΔt/(ρc Δx²) ≤ Fo_kr, Fo_kr = 1/2 za 1D linearne elemente | Özışık 1993 | Pogl. 12 *Finite-Difference Methods*; §12-10 *One-Dimensional Time-Dependent Heat Conduction*, str. 472–482; kriterij r = aΔt/(Δx)² ≤ 1/2, jed. (12-100), str. 472–473; Fourier (Neumann) metoda stabilnosti, str. 472–482 | ✓ **tačno** |
| 13 | 526 | isto | isto | Taler & Ocłoń 2014 | isto kao #2 | ✓* |
| 14 | 546 | 5.3 Stabilnost implicitnih shema | Eulerova implicitna (θ=1) i Crank–Nicolson (θ=1/2) su bezuvjetno stabilne za linearne probleme | Nithiarasu i sar. 2016 | §6.4.1, str. 163–168; §6.5 *Stability*, str. 169 | ✓ |
| 15 | 546 | isto | isto | Morton & Mayers 2005 | §2.10 *The weighted average or θ-method*, str. 26; §2.11 *A maximum principle and convergence for μ(1−θ) ≤ 1/2*, str. 33 | ✓ |
| 16 | 551 | 5.3 | Kod implicitnih shema moguće nefizičke oscilacije ako je Δt prevelik; CN oscilira za Δt > 2/λ_s,max | Iserles 1996 | Pogl. 13 *The diffusion equation*, str. 269; §13.2 *Order, stability and convergence*, str. 275; §13.4 *Stability analysis I: Eigenvalue techniques*, str. 287–292; (A-stabilnost: §4.2, str. 56) | ✓ |
| 17 | 551 | isto | isto | Taler & Ocłoń 2014 | isto kao #2 | ✓* |
| 18 | 567 | 5.4 Analiza stabilnosti preko svojstvenih vrijednosti | Stabilnost se ispituje svojstvenim vrijednostima diskretnog sistema | Morton & Mayers 2005 | §5.6 *Calculating stability conditions*, str. 160–166 | ✓ |
| 19 | 567 | isto | isto | Lapidus & Pinder 1999 | kao #10 | ⚠ |
| 20 | 579 | 5.4 | Matrica prelaza [A] = (C/Δt + θK)⁻¹(C/Δt − (1−θ)K) | Taler & Ocłoń 2014 | natuknica: formulacija θ-sheme u matričnom obliku | ✓* |
| 21 | 579 | isto | isto | Nithiarasu i sar. 2016 | §6.5 *Stability*, str. 169 (samo 1 str.; eksplicitni oblik [A] nije potvrđen) | ⚠ |
| 22 | 596 | 5.4 | Lax–Richtmyerov uvjet stabilnosti: ρ([A]) = max\|λ_i\| ≤ 1 | Iserles 1996 | §13.2, str. 275–282 (stabilnost i konvergencija); §13.4, str. 287 | ✓ |
| 23 | 596 | isto | isto | Morton & Mayers 2005 | §5.5 *Stability and the Lax Equivalence Theorem*, str. 157; §5.6, str. 160; §5.7 *Practical (strict or strong) stability*, str. 166 | ✓ |
| 24 | 653 | 6. Višedimenzionalni nestacionarni problemi | Detaljan tretman višedimenzionalnih nestacionarnih problema | Nithiarasu i sar. 2016 | §6.6 *Multi-dimensional Transient Heat Conduction*, str. 169–171 | ✓ |
| 25 | 653 | isto | isto | Taler & Ocłoń 2014 | isto kao #2 | ✓* |
| 26 | 1787 | 7.05 — postavka | Kaljenje je nestacionarno, α zavisi od temperature zbog režima isparavanja | Hrnjica & Behrem 2022 | §1, str. 17: "quenching process goes through three different phases: film boiling, nucleate boiling and convection … HTC passes through three different value ranges", Sl. 1 | ✓ |
| 27 | 1840 | 7.05 — model α(θ) | "Na osnovu eksperimentalnih podataka … [H&B2022], α(θ) se aproksimira modelom koji razlikuje **četiri režima**" (250 / 2000 / linearni prelazi) | Hrnjica & Behrem 2022 | U radu **nema** ove formule ni vrijednosti 250/2000/800 W/(m²·K); HTC se estimira IHTP-om po površinama (Γ1/Γ2/Γ3, §3.2) i dostiže do ~2·10⁴ W/(m²·K) (Sl. 1, str. 17); faze su **tri**, ne četiri | ✗ **pogrešna atribucija** |
| 28 | 2116 | 7.05 — diskusija | "Detaljnija analiza [mreže] data je u radu [H&B2022]" | Hrnjica & Behrem 2022 | Rad koristi fiksne mreže (660/1213/1949 čvorova, Tabela 1, str. 28), **nema** studiju pogušćavanja mreže ni poređenje grube/ fine mreže; zaključak (str. 31) govori o IHTP tačnosti | ✗ **pogrešna atribucija** |

**Zbir (prije ispravki):** 28 citata — 23 ✓ (od toga 8 ✓* na Tajlera), 3 ⚠
(Lapidus ×2, Nithiarasu za matricu [A]), 2 ✗ (oba Hrnjica & Behrem).

**Poslije ispravki:** 28 citata — Hrnjica & Behrem 1 (linija 1787), Özışık 2
(+ 12-3/12-4), Nithiarasu 8 (+ 14.5); nema više pogrešnih atribucija.

Napomena uz #26–28: rad je pisan za **iste** uzorke (Φ 25/50/75 mm, H 100/150/225 mm,
Tabela 1–2, str. 28–29), AISI 304, 850 °C, kupka **40 °C**, tri kalila (voda, 5 %
aquatensid, isorapid ulje). Zadatak 7.05 koristi Φ 25 mm ali H = 50 mm (upola niže),
kupku 25 °C, λ = 50 W/(m·K) (AISI 304 ima ≈ 16 W/(m·K)), a α(θ) model sa maksimumom
2000 W/(m²·K) — dakle ~10× niže od vrijednosti u radu. To je legitimna pojednostavljena
vježba, ali se ne može pripisati radu.

---

## 4. Sadržajne neusklađenosti — šta konkretno mijenjati

### 4.1 α(θ) model (linije 1839–1858) — **primijenjeno**

Bivši tekst (prije ispravke):

> "Na osnovu eksperimentalnih podataka za kaljenje čelika u vodi
> \cite{HrnjicaBehrem2022}, koeficijent prelaza toplote aproksimira se sljedećim
> modelom koji razlikuje četiri režima: …"

Problem: izvor opisuje **tri** faze (filmsko, mjehurasto isparavanje, konvekcija),
HTC se u radu **estimira inverzno** (IHTP) po površinama i nije zadat analitičkom
formulom; vrijednosti 250/2000/800 i prelomi 100/300/500 °C u radu se ne pojavljuju.

Predlog teksta:

> "Tokom kaljenja koeficijent prelaza toplote prolazi kroz tri faze — filmsko
> isparavanje, mjehurasto isparavanje i konvekciju — pri čemu se mijenja za više
> redova veličine [HrnjicaBehrem2022, Sl. 1]. Za potrebe ove vježbe koristi se
> **pojednostavljeni četverorežimski model** (filmsko isparavanje, prelazno
> isparavanje, mjehurasto isparavanje i prirodna konvekcija): …"

i u nastavku eksplicitno: "Model je ilustrativan i ne predstavlja vrijednosti iz
citiranog rada; stvarni α(θ) za AISI 304 u vodi dostiže ~2·10⁴ W/(m²·K)."

Ako se želi zadržati veza sa radom, treba navesti da je riječ o **redukovanoj**
skali (faktor ~10) i o **četiri** režima umjesto tri faze.

### 4.2 "Detaljnija analiza … u radu" (linija 2116) — **primijenjeno**

Rad ne sadrži analizu osjetljivosti mreže. Predlog: citirati numeričku literaturu
koja to stvarno obrađuje:

- Özışık 1993, **§12-4 Changing the Mesh Size**, str. 447 (i §12-3 *Errors Involved
  in Numerical Solutions*, str. 445);
- Nithiarasu i sar. 2016, **§14.5 Simple Error Estimation and Mesh Refinement**,
  str. 393, i §14.5.1 *Heat Conduction*, str. 394.

a rečenicu preformulisati npr.:

> "Detaljnija analiza uticaja veličine mreže i vremenskog koraka data je u
> \cite{Ozisik1993} (§12-3, §12-4) i \cite{NithiarasuLewisSeetharamuLewis2016}
> (§14.5)."

### 4.3 Materijal u 7.05 — **nije mijenjano**

Ako uzorak treba da odgovara eksperimentu iz rada (AISI 304), λ = 50 W/(m·K) je
pogrešno (AISI 304 ≈ 16 W/(m·K); ρ ≈ 7900 kg/m³, c ≈ 500 J/(kg·K)). Ili promijeniti
λ na ~16, ili u tekstu reći da su uzeti parametri **generičkog** čelika, nezavisno
od citiranog eksperimenta.

### 4.4 Sitnije — **nije mijenjano**

- **Linija 513**: "analizom svojstvenih vrijednosti" — Morton & Mayers u §5.6 rade
  Fourier/von Neumann analizu; tehnika svojstvenih vrijednosti je kod Iserlesa
  (§13.4, str. 287). Predlog: dodati `\cite{Iserles1996}` ili formulisati
  "analizom stabilnosti (von Neumann)".
- **Linija 579**: eksplicitni oblik matrice prelaza [A] nije potvrđen u Nithiarasu
  §6.5 (jedna stranica). Bolje ga pripisati Morton & Mayers §5.5–§5.6 ili Özışık
  §12-10 (θ-shema, jed. 12-132, str. 482–483), a Nithiarasu zadržati za opći tretman.
- **Lax–Richtmyer**: ime teoreme potiče iz Richtmyer & Morton (1967); ako se želi
  puna referenca, dodati `RichtmyerMorton1967`.
- **Bi kriterij (linija 53)**: osim Holmana, isti kriterij je u Özışık §1-11
  *Lumped System Formulation*, str. 27 — može se dodati kao druga referenca.

---

## 5. Ispravke `references.bib` (primijenjeno)

```bibtex
@book{Holman2010,
  author    = {J.P. Holman},
  title     = {Heat Transfer},
  edition   = {Tenth edition},
  year      = {2010},
  publisher = {McGraw-Hill},
  address   = {New York},
  ISBN      = {9780073529363}
}

@book{Lapidus1999,
  author    = {L. Lapidus and G.F. Pinder},
  title     = {Numerical Solution of Partial Differential Equations in Science and Engineering},
  year      = {1999},
  publisher = {Wiley-Interscience},
  address   = {New York},
  ISBN      = {0-471-35944-0}
}

@book{NithiarasuLewisSeetharamuLewis2016,
  author    = {P. Nithiarasu and R.W. Lewis and K.N. Seetharamu},
  title     = {Fundamentals of the Finite Element Method for Heat and Mass Transfer},
  edition   = {2},
  year      = {2016},
  publisher = {John Wiley \& Sons, Ltd},
  place     = {Chichester, West Sussex},
  ISBN      = {9781118535431}
}

@book{Iserles1996,
  author    = {A. Iserles},
  title     = {A First Course in the Numerical Analysis of Differential Equations},
  year      = {1996},
  publisher = {Cambridge University Press},
  address   = {Cambridge},
  ISBN      = {0-521-55376-8}
}
```

Sve navedeno je primijenjeno, uz `editor = {R.B. Hetnarski}` u
`TalerOclon2014` i **uklanjanje `Johnson1987`** (pogrešno pripisan Morton &
Mayers; knjiga je C. Johnsona). Bibliografija: 96 → 95 zapisa.

---

## 6. Ograničenja provjere

- **Taler & Ocłoń (2014)**: puni tekst nije dostupan (Springer traži prijavu).
  Potvrđeni su naslov, obim (str. 1604–1633), godina i tip publikacije; pojedinačne
  stranice za Δt_kr, [A] i Fo nisu provjerene. Zato su svi citati na Tajlera
  označeni `✓*`, iako je tema nesumnjivo u domenu natuknice.
- **Lapidus & Pinder (1999)**: primjerak u Internet Archive je pod ključem; provjera
  je na nivou knjige (tema: numeričko rješavanje paraboličkih JDP i analiza
  stabilnosti), bez brojeva stranica.
- Sve ostale tvrdnje u tabeli potvrđene su direktno u tekstu izvora (stranica,
  odjeljak ili jednačina navedeni u tabeli).

---

## 7. Zaključak

Teorijski dio poglavlja 7 (sekcije 2–6) citira literaturu **ispravno i provjerljivo**:
svaka tvrdnja o polu-diskretizaciji, matrici kapaciteta, kriteriju stabilnosti,
θ-shemama, matrici prelaza i Lax–Richtmyerovom uvjetu može se naći na navedenim
mjestima (Nithiarasu pogl. 6; Morton & Mayers §2.7, §2.10–2.11, §5.5–5.7; Iserles
§13.2, §13.4; Özışık §12-10, jed. 12-100 (str. 472–473) i 12-132 (str. 482–483); Holman §4-2).

Uočeni problemi i njihov status (06.12.2026):

1. **dvije pogrešne atribucije radu Hrnjica & Behrem (2022)** — α(θ) formula i
   "detaljnija analiza" mreže — **ispravljeno** (citat uklonjen; mreža sada
   citira Özışık 12-3/12-4 i Nithiarasu 14.5);
2. **metapodaci** (Holman 2010, Lapidus 1999, dupli autor, ISBN) —
   **ispravljeno**; uklonjen i dupli/netačni zapis `Johnson1987`.
