# Metoda konačnih elemenata kod prelaza toplote

Ovaj repozitorij predstavlja implementaciju metode konačnih elemenata za različite
probleme prelaza toplote kondukcijom. Knjiga je podijeljena po poglavljima, a svaki zadatak iz
knjige može se pokrenuti iz jedne konzolne aplikacije.

## Sadržaj repozitorija

| Putanja | Projekat | Opis |
|---|---|---|
| `src/femheat.csproj` | `femheat` | Biblioteka `femheat` — jezgro MKE (mreže, bazne funkcije, Jacobian, Gaussova integracija, MKE solver ) |
| `book/Book.csproj` | `Book` | Konzolna aplikacija sa zadacima iz poglavlja 3, 4, 5, 6 i 7 i interaktivnim menijem |
| `Lib/Flee/src/Flee/Flee.csproj` | `Flee` | Third-party biblioteka *Flee* (Fast Lightweight Expression Evaluator), MIT licenca |
| `Lib/Flee/test/Flee.Test/Flee.Test.csproj` | `Flee.Test` | Testovi third-party biblioteke *Flee* (NUnit) |
| `ht-fem-code.slnx` | — | Solucijska datoteka --- povezuje sve navedene projekte |

Zavisnosti između projekata:

```
Book  ──►  femheat  ──►  Flee
```

## Zahtjevi

Program radi na **Windowsu, macOS-u i Linuxu**. Potrebno je instalirati samo .NET SDK:

- **.NET SDK 10.0 ili noviji** (projekat `Book` targetira `net10.0`).
- Internet konekcija pri prvom pokretanju, da se preuzmu NuGet paketi
  (`dotnet restore`). Nakon toga program radi i offline.
- Opciono: Visual Studio 2026, novije verzije Riddera ili VS Code sa C# Dev Kit
  za rad u IDE-u. Sam `.slnx` format podržava .NET SDK 9.0.200+ (`dotnet` CLI),
  Visual Studio 2022 17.13+ (preview) i noviji alati; starije verzije IDE-a
  mogu otvoriti pojedinačne projekte (`book/Book.csproj`).

Provjera instalacije:

```bash
dotnet --version
```

Ako se ispiše `10.x` ili novija verzija, primjeri su spremni za pokretanje.

### Instalacija .NET SDK

**Windows** (PowerShell):

```powershell
winget install Microsoft.DotNet.SDK.10
```

ili preuzmite instalaciju sa <https://dotnet.microsoft.com/download>.

**macOS**:

```bash
brew install --cask dotnet-sdk
```

ili preuzmite instalaciju sa <https://dotnet.microsoft.com/download>.

**Linux** (npr. Ubuntu/Debian, preporučeni `dotnet-install` skript):

```bash
curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 10.0
export PATH="$HOME/.dotnet:$PATH"
```

Detaljne instrukcije za pojedine distribucije:
<https://learn.microsoft.com/dotnet/core/install/linux>.

## Pokretanje

Iz foldera ht-fem-code potreno je pokrenuti:

```bash
# 1. Preuzimanje NuGet paketa (radi se samo prvi put, ili kada se promijene zavisnosti)
dotnet restore ht-fem-code.slnx

# 2. Kompajliranje svih projekata
dotnet build ht-fem-code.slnx

# 3. Pokretanje aplikacije sa zadacima
dotnet run --project book
```

Nakon pokretanja ispisuje se meni sa svim zadacima, a program čeka da upišete broj
zadatka. Kada upišete npr. `4.02`, prikazuje se rezultat tog zadatka, a zatim se
vraćate u meni gdje možete izabrati novi zadatak.

Aplikaciju možete pokrenuti i iz foldera `book`:

```bash
cd book
dotnet run
```

### Unos u meniju

| Unos | Efekat |
|---|---|
| `4.02`, `4,02`, `4 02`, `4.2`, `402` | pokreće zadatak 4.02 |
| `4` | pokreće sve zadatke iz poglavlja 4 |
| `sve` ili `all` | pokreće sve zadatke iz svih poglavlja |
| `p` ili `?` | ponovo ispisuje meni i uputstvo |
| `q` | izlaz iz programa |

### Pokretanje bez menija

Zadatak se može pokrenuti i direktno, prosleđivanjem argumenta:

```bash
dotnet run --project book -- 5.04      # samo zadatak 5.04
dotnet run --project book -- 5         # svi zadaci poglavlja 5
dotnet run --project book -- sve       # svi zadaci
dotnet run --project book -- --list    # samo spisak zadataka
```

### Podaci za crtanje slika (CSV)

Program može, pored ispisa na konzolu, zapisati izračunate vremenske serije u
CSV datoteke. Iz tih datoteka se crtaju slike u knjizi, pa su slike uvijek u
skladu sa programom:

```bash
dotnet run --project book -- 7.05 --csv ../ht-fem-book/py_plot/Zad_07_05
dotnet run --project book -- sve  --csv results
```

## Zadaci u aplikaciji

| Zadatak | Opis |
|---|---|
| 3.01 | Izoparametarska formulacija — koordinate i Jacobian |
| 3.02 | Krivolinijski integral — dužina luka |
| 4.02 | Višeslojni zid sa tri sloja |
| 4.05 | Ravni zid sa unutrašnjim izvorom toplote |
| 4.07 | Cilindrična izolacija cijevi — dva sloja |
| 4.09 | Konusno rebro promjenjivog presjeka |
| 5.02 | Kvadratna ploča — 8 trouglova |
| 5.04 | Pravougaona ploča — 2 četvorougla |
| 5.06 | Ploča sa promjenjivom debljinom |
| 6.02 | Osno-simetrični cilindar |
| 6.04 | 3D kocka sa mješovitim graničnim uvjetima |
| 7.02 | 1D nestacionarni štap — theta-metoda |
| 7.03 | Sistem s koncentrisanim kapacitetom — čelična kugla |
| 7.04 | 2D nestacionarna ploča — 8 trouglova |
| 7.05 | Kaljenje čeličnog cilindra — osno-simetrično |


## Rješavanje problema

- **`dotnet: command not found` / `'dotnet' is not recognized`** — .NET SDK nije
  instaliran ili nije u `PATH`. Instalirajte ga prema uputstvu iznad i otvorite
  novi terminal.
- **`NETSDK1045: The current .NET SDK does not support targeting .NET 10.0`** —
  instalirana je starija verzija SDK-a. Instalirajte .NET SDK 10 ili noviji.
- **Greška pri čitanju `ht-fem-code.slnx`** — `.slnx` zahtijeva noviji SDK/IDE.
  Alternativa je pokretanje pojedinačnih projekata:
  `dotnet run --project book` (radi i bez otvaranja rješenja).
- **`NuGet` greške pri `restore`** — provjerite internet vezu, pa pokušajte:
  `dotnet nuget locals all --clear` i ponovo `dotnet restore ht-fem-code.slnx`.
- **Neispravni znakovi (č, ć, š, ž, °) na Windowsu** — program sam postavlja
  UTF-8 kodnu stranu; ako se i dalje javljaju problemi pokrenite `chcp 65001`
  u istom terminalu.
- **`dotnet run` ne pronalazi projekat** — pokrećite ga iz korijena repozitorija
  ili eksplicitno navedite projekat: `dotnet run --project book`.
- **Brojevi se ispisuju sa zarezom umjesto tačke** — aplikacija postavlja
  invarijantnu kulturu, pa se decimalna tačka ispisuje uvijek isto, neovisno o
  regionalnim postavkama sistema.

## Napomena o third-party biblioteci

`Lib/Flee` je preuzeta, neizmijenjena biblioteka *Flee* (Fast Lightweight
Expression Evaluator), licenca MIT — <https://github.com/mparlak/Flee>.
Biblioteka `femheat` je koristi u klasi `Numeric` za kompajliranje i evaluaciju
matematičkih izraza zapisanih kao tekst (npr. `"x*y + 2"`) tokom numeričke
integracije.

## Licenca

Kod zadataka i biblioteke `femheat` pripada autoru knjige. Third-party
komponenta `Flee` zadržava svoju MIT licencu.
