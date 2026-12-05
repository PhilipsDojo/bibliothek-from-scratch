using BibliothekFromScratch.Domain;

namespace BibliothekFromScratch.Speicher;

public class InMemoryMediumSpeicher : IMediumSpeicher {
    private readonly List<Medium> _medienliste = new List<Medium>();

    public IReadOnlyList<Medium> GetAllMedien() {
       return _medienliste;
    }

    public void AddMedium(Medium medium) {
        _medienliste.Add(medium);
    }
}
