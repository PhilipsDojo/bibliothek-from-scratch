namespace BibliothekFromScratch.Domain;

public interface IMediumSpeicher {
    void AddMedium(Medium medium);

    IReadOnlyList<Medium> GetAllMedien();
}
