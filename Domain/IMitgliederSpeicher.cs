namespace BibliothekFromScratch.Domain;

public interface IMitgliederSpeicher {
    void AddMitglied(Mitglied mitglied);

    Mitglied? GetMitglied(int mitgliedsnummer);

    IReadOnlyList<Mitglied> GetAllMitglieder();
}
