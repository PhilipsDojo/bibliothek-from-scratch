namespace BibliothekFromScratch.Domain;

public interface IMediumSpeicher {
    void MediumHinzufuegen(Medium medium);

    IReadOnlyList<Medium> GetAllMedium();
}
