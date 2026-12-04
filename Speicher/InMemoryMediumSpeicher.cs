using BibliothekFromScratch.Domain;

namespace BibliothekFromScratch.Speicher;

public class InMemoryMediumSpeicher : IMediumSpeicher {
    private readonly List<Medium> _medienliste = new List<Medium>();

    public IReadOnlyList<Medium> GetAllMedium() {
       return _medienliste;
    }

    public void MediumHinzufuegen(Medium medium) {
        _medienliste.Add(medium);
    }
}
