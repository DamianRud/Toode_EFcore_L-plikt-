# Ühiktestid C#-is

## Töö kirjeldus

Selle töö eesmärk oli õppida C# ühiktestide kirjutamist ja kontrollida erinevate meetodite tööd. Kasutasin Visual Studiot, .NET 10, xUnit testimisraamistikku, Moq teeki ja Entity Framework Core InMemory andmebaasi.

## Tehtud ülesanded

**Harjutus 1 – Hinnakalkulaatori piirid**

Kirjutasin testid, mis kontrollivad vigaseid sisendandmeid ja nullhinnaga toote lubamist. Kasutasin `[Theory]` ja `[Fact]` atribuute.

**Harjutus 2 – Käibemaksu arvutamine**

Lisasin meetodi `LisaKaibemaks`, mis arvutab käibemaksuga lõpphinna ja ümardab tulemuse kahe komakohani. Kontrollisin erinevaid maksumäärasid ja vigaseid väärtusi.

**Harjutus 3 – Tellimuse kinnitamine**

Lõin `IEpostiTeenus` liidese ja `TellimuseTeenus` klassi. Kasutasin Moq teeki, et kontrollida, kas positiivse summaga tellimuse korral saadetakse kinnituskiri ja nullsumma korral mitte.

**Harjutus 4 – Toote kustutamine**

Lisasin `TooteTeenus` klassi meetodi `KustutaAsync`, mis kustutab toote andmebaasist. Kasutasin EF Core InMemory andmebaasi ning kontrollisin edukat kustutamist ja olematu toote kustutamisel tekkivat erindit.

**Harjutus 5 – Oma projekt**

Lisasin oma poeprojekti `HinnaKalkulaator` klassi ja meetodi `ArvutaSumma`, mis arvutab toodete kogumaksumuse. Muutsin `Ostukorv.cs` faili, et kasutada uut meetodit, ning kirjutasin sellele kolm ühiktesti.

## Testimise tulemused

Testid käivitasin Visual Studio Test Exploreris.

- **Pood.Tests:** 11 testi läbitud.
- **Toode_EFcore.Tests:** 3 testi läbitud.
- **Kokku:** 14 testi läbitud, 0 ebaõnnestunud.

## Kokkuvõte

Kõik viis harjutust on tehtud ja kõik 14 ühiktesti läbisid kontrolli edukalt. Töö käigus õppisin kasutama xUnit, Moq ja EF Core InMemory võimalusi ning kontrollima meetodite tööd erinevates olukordades.
