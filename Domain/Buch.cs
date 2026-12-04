namespace BibliothekFromScratch.Domain;

public class Buch : Medium {

    public string Autor { get; }
    public override int MaximalAusleihTage { get; } = 14;
    public override decimal VerspaetungGebuehrProTag { get; } = 0.5m;


    public Buch(string titel, string autor) : base(titel) {
        if(string.IsNullOrWhiteSpace(autor)) {
            throw new ArgumentException("Autor darf nicht leer sein");
        }
        this.Autor = autor;

    }

}

