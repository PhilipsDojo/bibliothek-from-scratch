using BibliothekFromScratch.Domain;
using BibliothekFromScratch.Speicher;

namespace BibliothekFromScratch.Tests.Domain;

public class MediumTests {
    private readonly Bibliothek _bibo;
    private readonly Dvd _dvd;
    private readonly Mitglied _mitglied;

    public MediumTests() {
        _bibo = new Bibliothek(new InMemoryMediumSpeicher(), new InMemoryMitgliederSpeicher());
        _dvd = new Dvd("Dvd-Titel", Genre.Dokumentation);
        _mitglied = _bibo.MitgliedHinzufuegen("Xunit", "Testuser");
        _bibo.MediumHinzufuegen(_dvd);
    }

    [Fact]
    public void Konstruktor_UngueltigerTitel_WirftArgumentException() {
        Action action = () => new Dvd(" ", Genre.Lernmaterial);
        Assert.Throws<ArgumentException>(action);
    }
    [Fact]
    public void Ausleihen_NullMitglied_WirftArgumentNullException() {
        Action action = () => _dvd.Ausleihen(null!, DateTime.Now);
        Assert.Throws<ArgumentNullException>(action);
    }
    [Fact]
    public void Ausleihen_NichtDefiniertesDatum_WirftArgumentException() {
        Action action = () => _dvd.Ausleihen(_mitglied, default);
        Assert.Throws<ArgumentException>(action);

    }
    [Fact]
    public void CalcGesamtGebuehr_NichtDefiniertesDatum_WirftArgumentException() {
        var rueckGabe = DateTime.Now.AddDays(-20);
        _bibo.Ausleihen(_mitglied, _dvd, DateTime.Now);

        Action action = () => _dvd.CalcGesamtGebuehr(rueckGabe);
        Assert.Throws<ArgumentException>(action);
    }
}
