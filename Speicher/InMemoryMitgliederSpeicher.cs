using BibliothekFromScratch.Domain;

namespace BibliothekFromScratch.Speicher;

public class InMemoryMitgliederSpeicher : IMitgliederSpeicher {

    private readonly List<Mitglied> _mitgliederliste = new List<Mitglied>();

    public void AddMitglied(Mitglied mitglied) {
        _mitgliederliste.Add(mitglied);
    }

    public Mitglied? GetMitglied(int mitgliedsnummer) {
        foreach(var mitglied in _mitgliederliste) {
            if(mitglied.MitgliedsNummer == mitgliedsnummer) {
                return mitglied;
            }
        }
        return null;
    }

    public IReadOnlyList<Mitglied> GetAllMitglieder() {
        return _mitgliederliste;
    }
}
