namespace BibliothekFromScratch.Domain;

public class Dvd : Medium {

    public Genre Genre { get;}
    public override int MaximalAusleihTage { get; } = 14;
    public override decimal VerspaetungGebuehrProTag { get; } = 1m;

    public Dvd(string titel, Genre genre) : base(titel) {
        if(!Enum.IsDefined(typeof(Genre), genre)) {
            throw new ArgumentException("Der DVD muss ein gültiges Genre zugewiesen werden");
        }
        this.Genre = genre;
        
    }

}
 