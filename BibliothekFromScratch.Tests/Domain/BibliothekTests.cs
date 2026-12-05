using BibliothekFromScratch.Domain;
using BibliothekFromScratch.Speicher;

namespace BibliothekFromScratch.Tests.Domain;

public class BibliothekTests {
    private readonly Bibliothek _bibo;

    public BibliothekTests() {
        _bibo = new Bibliothek( new InMemoryMediumSpeicher(), new InMemoryMitgliederSpeicher());
    }

    [Fact]
    public void BuchHinzufuegen_Buch_IstInMedienEnthalten() {
        var buch = new Buch("TestTitel", "TestAutor");

        _bibo.MediumHinzufuegen(buch);

        Assert.Contains(buch, _bibo.Medien);
    }
    [Fact]
    public void DvdHinzufuegen_Dvd_IstInMedienEnthalten() {
        var dvd = new Dvd("TestTitel", Genre.Spielfilm);

        _bibo.MediumHinzufuegen(dvd);

        Assert.Contains(dvd, _bibo.Medien);
    }

    [Fact]
    public void MitgliedHinzufuegen_Mitglied_IstInMitgliedernEnthalten() {

        var mitglied = _bibo.MitgliedHinzufuegen("Xunit", "TestUser");

        Assert.Contains(mitglied, _bibo.Mitglieder);
    }

    [Fact]
    public void Ausleihen_DreiMedienAusgeliehen_ViertesWirdAbgelehnt() {
        var mitglied = _bibo.MitgliedHinzufuegen("Xunit", "TestUser");
        for(var i = 1; i <= 3; i++) {
            var buch = new Buch($"Buch{i}", $"Autor{i}");
            _bibo.MediumHinzufuegen(buch);
            _bibo.Ausleihen(mitglied, buch, DateTime.Now);
        }
        var buch4 = new Buch("Buch4", "Autor4");
        _bibo.MediumHinzufuegen(buch4);

        var wurdeAusgeliehen = _bibo.Ausleihen(mitglied, buch4, DateTime.Now);

        Assert.False(wurdeAusgeliehen);
    }

    [Fact]
    public void Ausleihen_ZweiBuecherAusgeliehen_DrittesKlappt() {
        var mitglied = _bibo.MitgliedHinzufuegen("XUnit", "TestUser");
        for(var i = 1; i < 3; i++) {
            var buch = new Buch($"Buch{i}", $"Autor{i}");
            _bibo.MediumHinzufuegen(buch);
            _bibo.Ausleihen(mitglied, buch, DateTime.Now);
        }
        var buch3 = new Buch("Buch3", "Buch3");
        _bibo.MediumHinzufuegen(buch3);

        var wurdeAusgeliehen = _bibo.Ausleihen(mitglied, buch3, DateTime.Now);
        Assert.True(wurdeAusgeliehen);
    }

    [Fact]
    public void Ausleihen_DreiVerschiedenenMedienAusgeliehen_ViertesWirdAbgelehnt() {
        var mitglied = _bibo.MitgliedHinzufuegen("Xunit", "TestUser");
        var buch1 = new Buch("Buch 1", "AutorA");
        var buch2 = new Buch("Buch 2", "AutorB");
        var dvd1 = new Dvd("DVD 1", Genre.Dokumentation);
        var dvd2 = new Dvd("DVD 2", Genre.Lernmaterial);
        _bibo.MediumHinzufuegen(buch1, buch2, dvd1, dvd2);
        _bibo.Ausleihen(mitglied, buch1, DateTime.Now);
        _bibo.Ausleihen(mitglied, buch2, DateTime.Now);
        _bibo.Ausleihen(mitglied, dvd1, DateTime.Now);

        var wurdeAusgeliehen = _bibo.Ausleihen(mitglied, dvd2, DateTime.Now);

        Assert.False(wurdeAusgeliehen);
      
    }
    [Fact]
    public void Ausleihen_ZweiVerschiedeneMedienAusgeliehen_DrittesKlappt() {
        var mitglied = _bibo.MitgliedHinzufuegen("Xunit", "TestUser");
        var buch1 = new Buch("Buch 1", "AutorA");
        var buch2 = new Buch("Buch 2", "AutorB");
        var dvd1 = new Dvd("DVD 1", Genre.Dokumentation);
        _bibo.MediumHinzufuegen(buch1, buch2, dvd1);
        _bibo.Ausleihen(mitglied, buch1, DateTime.Now);
        _bibo.Ausleihen(mitglied, buch2, DateTime.Now);

        var wurdeAusgeliehen = _bibo.Ausleihen(mitglied, dvd1, DateTime.Now);

        Assert.True(wurdeAusgeliehen);
    }

    [Fact]
    public void MitgliedHinzufuegen_ZweiMitglieder_BekommenFortlaufendeNummern() {
        var mitglied1 = _bibo.MitgliedHinzufuegen("Xunit1", "Testuser1");
        var mitglied2 = _bibo.MitgliedHinzufuegen("Xunit1", "Testuser2");

        Assert.Equal(101, mitglied1.MitgliedsNummer);
        Assert.Equal(102, mitglied2.MitgliedsNummer);
    }
    [Fact]
    public void SucheNachAutor_ZweiBuecherVomAutor_LiefertBeide() {

        var buch1 = new Buch("TitelA", "AutorA");
        var buch2 = new Buch("TitelAB", "AutorA");
        var buch3 = new Buch("TitelB", "AutorB");
        _bibo.MediumHinzufuegen(buch1);
        _bibo.MediumHinzufuegen(buch2);
        _bibo.MediumHinzufuegen(buch3);

        var autorenListe = _bibo.SucheNachAutor("AutorA");

        Assert.Equal(2, autorenListe.Count);
        Assert.Contains(buch1, autorenListe);
        Assert.Contains(buch2, autorenListe);
    }
    [Fact]
    public void SucheNachAutor_Unbekannt_Liefert_LeereListe() {
        var buch = new Buch("TitelA", "TitelB");
        _bibo.MediumHinzufuegen(buch);

        var autorenListe = _bibo.SucheNachAutor("Unknown");

        Assert.Empty(autorenListe);
    }


    [Fact]
    public void SucheNachTitel_BekannterTitel_LiefertDasMedium() {
        var buch = new Buch("TitelA", "AutorA");
        var dvd = new Dvd("TitelDvd", Genre.Dokumentation);
        _bibo.MediumHinzufuegen(buch);
        _bibo.MediumHinzufuegen(dvd);

        var gefundenBuch = _bibo.SucheNachTitel("TitelA");
        var gefundenDvd = _bibo.SucheNachTitel("TitelDvd");

        Assert.Same(buch, gefundenBuch);
        Assert.Same(dvd, gefundenDvd);

    }

    [Fact]
    public void SucheNachTitel_UnbekannterTitel_LiefertNull() {
        var buch = new Buch("TitelA", "AutorA");
        _bibo.MediumHinzufuegen(buch);

        var gefunden = _bibo.SucheNachTitel("FalscherTitel");

        Assert.Null(gefunden);
    }

    [Fact]
    public void SucheNachMitglied_BekannteNummer_LiefertDasMitglied() {
        var mitglied = _bibo.MitgliedHinzufuegen("Vorname", "Nachname");

        var gefunden = _bibo.SucheNachMitglied(mitglied.MitgliedsNummer);

        Assert.Same(mitglied, gefunden);
    }

    [Fact]
    public void SucheNachMitglied_UnbekannteNummer_LiefertNull() {
        _bibo.MitgliedHinzufuegen("Vorname", "Nachname");

        var gefunden = _bibo.SucheNachMitglied(999);

        Assert.Null(gefunden);
    }

    [Fact]
    public void MitgliedHinzufuegen_UngueltigerVorname_WirftArgumentException() {

        Action action = () => _bibo.MitgliedHinzufuegen(" ", "Nachname");

        Assert.Throws<ArgumentException>(action);
    }
    [Fact]
    public void MitgliedHinzufuegen_UngueltigerNachname_WirftArgumentException() {

        Action action = () => _bibo.MitgliedHinzufuegen("Vorname", " ");

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Ausleihen_MitNullMedium_WirftArgumentNullException() {
        var mitglied = _bibo.MitgliedHinzufuegen("Xunit", "Testuser");
        Action action = () => _bibo.Ausleihen(mitglied, null!, DateTime.Now);

        Assert.Throws<ArgumentNullException>(action);
        Assert.Empty(_bibo.Medien);

    }
    [Fact]
    public void MedienVon_MitNullMitglied_WirftArgumentNullException() {
     
        Action action = () => _bibo.MedienVon(null!);

        Assert.Throws<ArgumentNullException>(action);
        Assert.Empty(_bibo.Medien);
    }
    [Fact]
    public void MediumHinzufuegen_MitNullArray_WirftArgumentNullException() {
        
        Action actionNull = () => _bibo.MediumHinzufuegen(null!);
        

        Assert.Throws<ArgumentNullException>(actionNull);
       
        Assert.Empty(_bibo.Medien);
    }
    [Fact]
    public void MediumHinzufuegen_MitNullImArray_WirftArgumentException() {
        var dvd = new Dvd("DVD Titel", Genre.Dokumentation);
        Action action = () => _bibo.MediumHinzufuegen(dvd, null!);
        Assert.Throws<ArgumentException>(action);
        Assert.Empty(_bibo.Medien);
    }

}
