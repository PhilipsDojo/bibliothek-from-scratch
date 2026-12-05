using BibliothekFromScratch.Konsole;
using BibliothekFromScratch.Domain;
using BibliothekFromScratch.Speicher;

namespace BibliothekFromScratch;

internal class Program {
    static void Main(string[] args) {

        var bibo = new Bibliothek(new InMemoryMediumSpeicher(), new InMemoryMitgliederSpeicher());

        var buch1 = new Buch("Buch 1", "AutorA");
        var buch2 = new Buch("Buch 2", "AutorB");
        var buch3 = new Buch("Buch 3", "AutorC");
        var buch4 = new Buch("Buch 4", "AutorA");

        var dvd1 = new Dvd("DVD 1", Genre.Spielfilm);
        var dvd2 = new Dvd("DVD 2", Genre.Serie);
        var dvd3 = new Dvd("DVD 3", Genre.Lernmaterial);
        var dvd4 = new Dvd("DVD 4", Genre.Dokumentation);

        bibo.MediumHinzufuegen(buch1, buch2, buch3, buch4, dvd1, dvd2, dvd3, dvd4);

        var mitglied1 = bibo.MitgliedHinzufuegen("philip", "schacht");
        var mitglied2 = bibo.MitgliedHinzufuegen("Levi", "Finn");
        var mitglied3 = bibo.MitgliedHinzufuegen("Jacky", "Zant");

        bibo.Ausleihen(mitglied1,buch1, DateTime.Now.AddDays(-20));
        bibo.Ausleihen(mitglied1,buch2, DateTime.Now.AddDays(-3));

        Konsolenausgabe.StarteMenue(bibo);
    }

}
