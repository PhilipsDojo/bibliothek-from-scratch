

namespace BibliothekFromScratch.Domain;

public class Bibliothek {
    private List<Mitglied> _mitgliederliste = new List<Mitglied>();
    private int _naechsteMitgliedsNummer = 101;
    public int MaxMedienProMitglied { get; } = 3;
    public IReadOnlyList<Mitglied> Mitglieder { get { return _mitgliederliste; } }
    public IReadOnlyList<Medium> Medien { get { return _mediumSpeicher.GetAllMedien(); } }
    private readonly IMediumSpeicher _mediumSpeicher;



    public Bibliothek(IMediumSpeicher mediumSpeicher) {
        if(mediumSpeicher is null) {
            throw new ArgumentNullException(nameof(mediumSpeicher));
        }
        _mediumSpeicher = mediumSpeicher;  
    }



    public void MediumHinzufuegen(params Medium[] medien) {
        if(medien is null) {
            throw new ArgumentNullException(nameof(medien));
        }
        if(medien.Contains(null!)) {
            throw new ArgumentException("Die Liste enthält einen leeren Eintrag");
        }
        foreach(var medium in medien) {
            _mediumSpeicher.AddMedium(medium);
        }
    }

    public Mitglied MitgliedHinzufuegen(string vorname, string nachname) {
        var mitglied = new Mitglied(_naechsteMitgliedsNummer, vorname, nachname);
        _naechsteMitgliedsNummer += 1;
        _mitgliederliste.Add(mitglied);
        return mitglied;
    }


    public int AnzahlVerfuegbar() {
        int zaehler = 0;
        var medienListe = _mediumSpeicher.GetAllMedien();
        for(int i = 0; i < medienListe.Count; i++) {
            if(!medienListe[i].IstAusgeliehen) {
                zaehler++;
            }
        }
        return zaehler;
    }

    public IReadOnlyList<Buch> SucheNachAutor(string autor) {

        List<Buch> treffer = new List<Buch>();
        var medienListe = _mediumSpeicher.GetAllMedien();
        foreach(var medium in medienListe) {
            if(medium is Buch buch && buch.Autor == autor) {
                treffer.Add(buch);
            }
        }
        return treffer;
    }

    public Mitglied? SucheNachMitglied(int mitgliedsNummer) {
        foreach(var mitglied in _mitgliederliste) {
            if(mitglied.MitgliedsNummer == mitgliedsNummer) {
                return mitglied;
            }
        }
        return null;
    }
    public Medium? SucheNachTitel(string titel) {
        var medienListe = _mediumSpeicher.GetAllMedien();
        foreach(var medium in medienListe) {
            if(medium.Titel == titel) {
                return medium;
            }
        }
        return null;
    }

    public IReadOnlyList<Medium> SucheNachAusgeliehen() {
        List<Medium> trefferList = new List<Medium>();
        var medienListe = _mediumSpeicher.GetAllMedien();
        foreach(var medium in medienListe) {
            if(medium.IstAusgeliehen == true) {
                trefferList.Add(medium);
            }
        }
        return trefferList;
    }

    public IReadOnlyList<Medium> MedienVon(Mitglied mitglied) {
        if(mitglied is null) {
            throw new ArgumentNullException(nameof(mitglied));
        }
        List<Medium> hatAusgeliehen = new List<Medium>();
        var medienListe = _mediumSpeicher.GetAllMedien();
        foreach(var medium in medienListe) {
            if(medium.Ausleiher == mitglied) {
                hatAusgeliehen.Add(medium);
            }
        }
        return hatAusgeliehen;
    }

    public bool Ausleihen(Mitglied mitglied, Medium medium, DateTime ausleihDatum) {
        if(medium is null) {
            throw new ArgumentNullException(nameof(medium));
        }
        if(MedienVon(mitglied).Count < MaxMedienProMitglied) {
            var result = medium.Ausleihen(mitglied, ausleihDatum);
            return result;
        } else {
            return false;
        }
    }

    public IReadOnlyList<Medium> AlleUeberfaelligen(DateTime dateToCheck) {
        var alleUeberfaelligen = new List<Medium>();
        var medienListe = _mediumSpeicher.GetAllMedien();
       foreach(var medium in medienListe) {
           if(medium.IstUeberfaellig(dateToCheck)) {
                alleUeberfaelligen.Add(medium);
            }
        }
       return alleUeberfaelligen;
    }
}
