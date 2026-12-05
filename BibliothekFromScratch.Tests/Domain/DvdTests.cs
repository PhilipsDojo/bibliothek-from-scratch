using BibliothekFromScratch.Domain;
using BibliothekFromScratch.Speicher;

namespace BibliothekFromScratch.Tests.Domain;

public class DvdTests {
    private readonly Bibliothek _bibo;
    private readonly Dvd _dvd;
    private readonly Mitglied _mitglied;

    public DvdTests() {
        _bibo = new Bibliothek(new InMemoryMediumSpeicher(), new InMemoryMitgliederSpeicher());
        _dvd = new Dvd("Dvd-Titel", Genre.Dokumentation);
        _mitglied = _bibo.MitgliedHinzufuegen("Xunit", "Testuser");
        _bibo.MediumHinzufuegen(_dvd);
    }

    [Fact]
    public void BerechneGebuehr_Nach14Tagen_Ergibt0Euro() {
        var ausleihDatum = DateTime.Now.AddDays(-14);
        _dvd.Ausleihen(_mitglied, ausleihDatum);
        var gebuehr = _dvd.CalcGesamtGebuehr(DateTime.Now);

        Assert.Equal(0m, gebuehr);
    }

    [Fact]
    public void BerechneGebuehr_Nach15Tagen_Ergibt1Euro() {

        var ausleihDatum = DateTime.Now.AddDays(-15);
        _dvd.Ausleihen(_mitglied, ausleihDatum);

        var gebuehr = _dvd.CalcGesamtGebuehr(DateTime.Now);

        Assert.Equal(1m, gebuehr);
    }
    [Fact]
    public void BerechneGebuehr_Nach20Tagen_Ergibt6Euro() {
        var ausleihDatum = DateTime.Now.AddDays(-20);
        _dvd.Ausleihen(_mitglied, ausleihDatum);

        var gebuehr = _dvd.CalcGesamtGebuehr(DateTime.Now);

        Assert.Equal(6m, gebuehr);
    }

    [Fact]
    public void Konstruktor_UngueltigesGenre_WirftArgumentException() {

        Action action = () => new Dvd("TitelA", (Genre) 99);
         Assert.Throws<ArgumentException>(action);
    }

}
