namespace BibliothekFromScratch.Domain;

public class Mitglied {

    public int MitgliedsNummer { get; }
    public string Vorname { get; } = "";
    public string Nachname { get; } = "";

    public Mitglied(int mitgliedsNummer, string vorname, string nachname) {
        if(string.IsNullOrWhiteSpace(vorname)) {
            throw new ArgumentException("Folgender Parameter darf nicht leer sein", nameof(vorname));
        }
        if(string.IsNullOrWhiteSpace(nachname)) {
            throw new ArgumentException("Folgender Parameter darf nicht leer sein",nameof(nachname));
        }
        this.MitgliedsNummer = mitgliedsNummer;
        this.Vorname = vorname;
        this.Nachname = nachname;
    }
}