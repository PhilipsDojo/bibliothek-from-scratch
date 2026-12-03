namespace BibliothekFromScratch.Domain;

public class Buch : Medium {

    public string Autor { get; }
    public override int MaximalAusleihTage { get; } = 14;
    public override decimal VerspaetungGebuehrProTag { get; } = 0.5m;


    public Buch(string titel, string autor) : base(titel) {
        this.Autor = autor;

    }


}

