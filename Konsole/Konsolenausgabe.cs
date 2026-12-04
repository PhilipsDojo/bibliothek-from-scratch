using BibliothekFromScratch.Domain;

namespace BibliothekFromScratch.Konsole;

public static class Konsolenausgabe {
    private static void AusleihenUndMelden(Bibliothek bibo, Medium medium, Mitglied mitglied, DateTime datum) {
        var wurdeAusgeliehen = bibo.Ausleihen(mitglied, medium, datum);
        var text = TextToShow(medium);
        if(wurdeAusgeliehen is true) {
            Console.WriteLine($"{text} wurde ausgeliehen");
        } else {
            Console.WriteLine($"{text} konnte nicht ausgeliehen werden");
        }
    }

    private static void ZurueckGebenUndMelden(Medium medium) {
        var wurdeZurueckGegeben = medium.Zurueckgeben();
        var text = TextToShow(medium);
        if(wurdeZurueckGegeben is true) {
            Console.WriteLine($"Das Medium {text} wurde zurückgegeben");
        } else {
            Console.WriteLine($"Das Medium {text} konnte nicht zurückgegeben werden");
        }
    }

    private static void AutorSuchenUndAnzeigen(Bibliothek bibo, string autor) {
        var result = bibo.SucheNachAutor(autor);
        if(result.Count == 0) {
            Console.WriteLine("Keine Treffer gefunden");
        } else {
            foreach(var x in result) {

                Console.WriteLine($"Titel {x.Titel} vom gesuchten Autor: {x.Autor}");
            }
        }
    }

    private static Medium? MediumSuche(Bibliothek bibo) {
        Console.WriteLine("Bitte Titel eingeben oder mit Enter suche abbrechen");
        var titelEingabe = Console.ReadLine();
        if(string.IsNullOrWhiteSpace(titelEingabe)) {
            return null;
        } else {
            var medium = bibo.SucheNachTitel(titelEingabe);
            return medium;
        }
    }

    private static Mitglied? MitgliederSuche(Bibliothek bibo) {
        Console.WriteLine("Bitte Mitgliedsnummer eingeben oder mit Enter suche abbrechen");
        var nummerEingabe = Console.ReadLine();
        if(string.IsNullOrWhiteSpace(nummerEingabe)) {
            return null;
        } else {
            if(!int.TryParse(nummerEingabe, out int number)) {
                return null;
            } else {
                var mitglied = bibo.SucheNachMitglied(number);
                return mitglied;
            }
        }
    }

    public static void StarteMenue(Bibliothek bibo) {
        Console.WriteLine(" === Herzlich Willkommen ===");
        string? eingabe = "a";
        while(eingabe != "q") {
            try {
                Console.WriteLine("q eingeben um Programm zu beenden");
                Console.WriteLine("1 eingeben um alle Medien anzuzeigen ");
                Console.WriteLine("2 eingeben um Anzahl der Verfügbaren Medien anzuzeigen");
                Console.WriteLine("3 eingeben um Nach Autor zu suchen");
                Console.WriteLine("4 eingeben um nach Titel zu suchen und Auszuleihen");
                Console.WriteLine("5 eingeben um Medium zurückzugeben");
                Console.WriteLine("6 eingeben um Ihre ausgeliehenen Medien einzusehen");
                Console.WriteLine("7 eingeben um Liste aller Überfälligen Medien anzuzeigen");
                eingabe = Console.ReadLine();

                if(eingabe == "1") {
                    AlleMedienAnzeigen(bibo);
                } else if(eingabe == "2") {
                    VerfuegbareAnzahlAnzeigen(bibo);
                } else if(eingabe == "3") {
                    NachAutorSuchen(bibo);
                } else if(eingabe == "4") {
                    MediumAusleihen(bibo, DateTime.Now);
                } else if(eingabe == "5") {
                    MediumZurueckgeben(bibo, DateTime.Now);
                } else if(eingabe == "6") {
                    MitgliederAusgeliehenZeigen(bibo);
                } else if(eingabe == "7") {
                    ZeigeAlleUeberfaelligen(bibo, DateTime.Now);
                } else if(eingabe == "q") {
                    Console.WriteLine("Auf Wiedersehen!");
                    Console.ReadKey();
                } else {
                    Console.WriteLine("Eingabe Ungültig");
                }

            } catch(Exception ex) {
                Console.WriteLine($"Ein unerwarteter Fehler ist aufgetreten: {ex.Message}");
            }
        }
    }
    // === User Menü Auswahl 1 ===
    private static void AlleMedienAnzeigen(Bibliothek bibo) {
        foreach(var medium in bibo.Medien) {
            var text = TextToShow(medium);
            Console.WriteLine(text);
        }
    }
    // === User Menü Auswahl 2 ===
    private static void VerfuegbareAnzahlAnzeigen(Bibliothek bibo) {
        Console.WriteLine($" Die Anzahl der verfügbaren Medien: {bibo.AnzahlVerfuegbar().ToString()}");
    }
    // === User Menü Auswahl 3 ===
    private static void NachAutorSuchen(Bibliothek bibo) {
        Console.WriteLine($"Bitte Name des Autors eingeben oder mit Enter suche abrechen");
        var autorEingabe = Console.ReadLine();
        if(string.IsNullOrWhiteSpace(autorEingabe)) {
            Console.WriteLine("Suche abgebrochen");
        } else {
            AutorSuchenUndAnzeigen(bibo, autorEingabe);
        }
    }
    // === User Menü Auswahl 4 ===
    private static void MediumAusleihen(Bibliothek bibo, DateTime datum) {
        var medium = MediumSuche(bibo);
        if(medium is null) {
            Console.WriteLine("Kein Medium gefunden oder Suche abgebrochen");
            return;
        }
        var text = TextToShow(medium);
        Console.WriteLine($"Gefunden: {text}");
        var mitglied = MitgliederSuche(bibo);
        if(mitglied is null) {
            Console.WriteLine("Kein Mitglied gefunden oder Suche abgebrochen");
            return;
        }
        Console.WriteLine($"Herzlich willkommen {mitglied.Vorname} {mitglied.Nachname}");
        Console.WriteLine("1 Eingeben um Medium auszuleihen || 2 Eingeben oder Enter drücken um Vorgang abzubrechen");
        var userEingabe = Console.ReadLine();
        if(userEingabe == "1") {
            AusleihenUndMelden(bibo, medium, mitglied, datum);
        } else {
            Console.WriteLine("Vorgang abgebrochen");
        }
    }
    // === User Menü Auswahl 5 ===
    private static void MediumZurueckgeben(Bibliothek bibo, DateTime datum) {
        var ausgeliehen = bibo.SucheNachAusgeliehen();
       
        if(ausgeliehen.Count == 0) {
            Console.WriteLine("Keine ausgeliehenen Medien gefunden");
        } else {
            Console.WriteLine($"Folgende Titel wurden ausgeliehen");
            foreach(var x in ausgeliehen) {
                var text = TextToShow(x);
                if(x.IstUeberfaellig(datum)) {
                    Console.WriteLine($"{text} --- Medium ist Überfällig");
                    Console.WriteLine($"Gebühren für verspätete Rückgabe: {x.CalcGesamtGebuehr(datum):C}");
                } else {
                    Console.WriteLine($"{text} --- Medium ist nicht Überfällig");

                }

            }
            Console.WriteLine("Titel eingeben um Medium zurückzugeben || 2 Eingeben oder Enter drücken um Vorgang abzubrechen");
            var eingabeTitel = Console.ReadLine();
            if(eingabeTitel == "2" || string.IsNullOrWhiteSpace(eingabeTitel)) {
                Console.WriteLine("Vorgang abgebrochen");
            } else {
                var medium = bibo.SucheNachTitel(eingabeTitel);
                if(medium is null) {
                    Console.WriteLine("Titel nicht gefunden");
                } else {
                    ZurueckGebenUndMelden(medium);
                }
            }

        }
    }
    // === User Menü Auswahl 6 ===

    private static void MitgliederAusgeliehenZeigen(Bibliothek bibo) {
        var mitglied = MitgliederSuche(bibo);
        if(mitglied is null) {
            Console.WriteLine("Mitgliedsnummer nicht gefunden");
        } else {
            var medienliste = bibo.MedienVon(mitglied);
            if(medienliste.Count == 0) {
                Console.WriteLine("keine ausgeliehenen Medien gefunden");
            } else {
                foreach(var medium in medienliste) {
                    var text = TextToShow(medium);
                    Console.WriteLine($"{text}");
                }
            }
        }
    }

    // === User Menü Auswahl 7 ===
    private static void ZeigeAlleUeberfaelligen(Bibliothek bibo, DateTime datum) {
        var liste = bibo.AlleUeberfaelligen(datum);
        if(liste.Count <= 0) {
            Console.WriteLine("Keine Überfälligen Medien gefunden");
        } else { 
        foreach(var medium in liste) {
            var dueDays = medium.CalcOverDueDays(datum);
                var user = medium.Ausleiher;
                if(user is null) {
                    continue;
                } 
            Console.WriteLine($"{medium.Titel} ist {dueDays} Tage Überfällig. Ausgliehen von {user.Vorname} {user.Nachname} aufgelaufene Gebühren: {medium.CalcGesamtGebuehr(datum):C}.");
        }
        }
    }

    private static string TextToShow(Medium medium) {
        return medium switch {
            Buch buch => ($"Titel: {buch.Titel} vom Autor : {buch.Autor}"),
            Dvd dvd => ($"Titel: {dvd.Titel} Genre: {dvd.Genre}"),
            _=> medium.Titel
        };
    }
}

