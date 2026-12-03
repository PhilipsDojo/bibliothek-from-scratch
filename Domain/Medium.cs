namespace BibliothekFromScratch.Domain;

public abstract class Medium {

    public string Titel { get; }
    public Mitglied? Ausleiher { get; private set; }
    public DateTime? AusleihDatum { get; private set; }
    public bool IstAusgeliehen { get { return Ausleiher != null; } } // Computed Property sobald Ausleiher nicht null ist, ergibt die Property true
    public abstract int MaximalAusleihTage { get; }
    public abstract decimal VerspaetungGebuehrProTag { get; }


    protected Medium(string titel) {
        if(string.IsNullOrWhiteSpace(titel)) {
            throw new ArgumentException("Titel darf nicht leer sein");
        }
        this.Titel = titel;
    }

    public bool Ausleihen(Mitglied mitglied, DateTime ausleihDatum) {
        if(mitglied is null) {
            throw new ArgumentNullException(nameof(mitglied));
        }
        if(ausleihDatum == default) {
            throw new ArgumentException("Ausleihdatum muss angegeben werden.");
        }
        if(IstAusgeliehen is true) {
            return false;
        } else {
            this.Ausleiher = mitglied;
            this.AusleihDatum = ausleihDatum;
            return IstAusgeliehen;
        }
    }
    public bool Zurueckgeben() {
        if(!IstAusgeliehen) {
            return false;
        } else {
            this.Ausleiher = null;
            this.AusleihDatum = null;
            return true;
        }
    }
    public bool IstUeberfaellig(DateTime dayToCheck) {

        var duedays = CalcOverDueDays(dayToCheck);
        return (duedays > 0);
    }
    public int CalcOverDueDays(DateTime rueckgabeDatum) {

        if(this.AusleihDatum is null) {
            return 0;
        }
        if(rueckgabeDatum < this.AusleihDatum.Value) {
            throw new ArgumentException("Rückgabedatum darf nicht vor dem Ausleihdatum liegen.");
        } else {

            TimeSpan calcTotalDays = rueckgabeDatum - this.AusleihDatum.Value;
            var totalDays = calcTotalDays.Days; // gibt nur ganze Tage zurück. Passt besser erstmal.
            var dueDays = totalDays - MaximalAusleihTage;
            return dueDays;
        }
    }

    public decimal CalcGesamtGebuehr(DateTime rueckgabeDatum) {

        var dueDays = CalcOverDueDays(rueckgabeDatum);
        decimal gebuehr = dueDays * VerspaetungGebuehrProTag;
        if(gebuehr > 0) {
            return gebuehr;
        } else {
            return 0;
        }
    }
}
