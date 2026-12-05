# bibliothek-from-scratch

Eine kleine Bibliotheksverwaltung in C#, die Schritt für Schritt **von null aufgebaut** wird: erst als Konsolen-App ganz ohne Frameworks, später mit Blazor-Frontend und Datenbank.

## Warum dieses Projekt?

Im Arbeitsalltag mit .NET, Blazor, EF Core und Dependency Injection passiert vieles unsichtbar: Frameworks erzeugen Objekte, rufen Konstruktoren auf und verbinden Abhängigkeiten. Dieses Projekt baut das Fundament bewusst selbst, um zu verstehen, **was** dabei passiert und **warum**.

Die Commit-Historie zeigt den Weg: von der ersten Klasse bis zur fertigen Anwendung.

## Aktueller Stand

Konsolen-App mit Menü:

- Alle Medien anzeigen
- Anzahl verfügbarer Medien anzeigen
- 2 Arten von Medien sind verfügbar Bücher & DVD mit Genre und Titel
- Bücher nach Autor suchen
- Medium nach Titel suchen und ausleihen
- Medium zurückgeben, mit Anzeige fälliger Gebühren
- Mitglieder mit automatischer Nummer
- Maximales Ausleihlimit von 3 Medien pro Mitglied
- Ausgeliehene Medien eines Mitglieds anzeigen
- Leihfrist von 14 Tagen, danach 0,50 € Gebühr pro Tag für Bücher & 1,00€ pro Tag für Dvd´s
- Liste aller überfälligen Medien mit Ausleiher, Tagen und Gebühr

## Klassendiagramm
![Klassendiagramm](docs/Klassendiagramm.png)

## Architektur-Entscheidungen

**Logik und Anzeige sind getrennt.**
Die Logik liegt im Namespace `Domain`. Alle Ein- und Ausgaben liegen im Namespace `Konsole`. Die Abhängigkeit zeigt nur in eine Richtung: Die `Konsole` benutzt die `Domain`, die `Domain` kennt die `Konsole` nicht. Dadurch kann die Logik später unverändert in ein Blazor-Frontend übernommen werden.

**Kapselung der Medienliste.**
Die Bibliothek hält ihre Medien in einem privaten Feld (`List<Medium>`) und gibt sie nach außen nur als `IReadOnlyList<Medium>` heraus. Medien können so nur über die Methoden der Bibliothek hinzugefügt werden, nicht an ihr vorbei.

**Unveränderliche Eigenschaften.**
Titel, Autor, Leihfrist und Gebühr pro Tag sind get-only Properties. Ausleiher und Ausleihdatum haben ein `private set` und ändern sich nur über `Ausleihen()` und `Zurueckgeben()`. `IstAusgeliehen` speichert nichts selbst, sondern wird aus dem Ausleiher berechnet.

**Berechnen statt speichern.**
Ob ein Medium überfällig ist und wie hoch die Gebühr ist, hängt vom Stichtag ab. Diese Werte werden deshalb bei jeder Abfrage neu berechnet und nie gespeichert, sonst würden sie veralten. Die gemeinsame Tagesrechnung steht in einer einzigen Hilfsmethode.

**Das Datum kommt von außen.**
`Medium` und `Bibliothek` rufen nie selbst `DateTime.Now` auf, sondern bekommen das Datum als Parameter. Nur das Menü in der `Konsole` bestimmt, was „heute“ ist. So lassen sich verspätete Rückgaben testen, ohne wirklich 14 Tage zu warten.

**Rückgabewerte statt Exceptions für normale Fälle.**
Ein bereits ausgeliehenes Medium, ein erreichtes Ausleihlimit oder eine Suche ohne Treffer sind keine Fehler, sondern normale Situationen. `Ausleihen()` gibt deshalb `true` oder `false` zurück, und Suchen liefern eine leere Liste oder `null`.

**Mitglieder nur über die Bibliothek anlegen.**
Neue Mitglieder werden nur über `Bibliothek.MitgliedHinzufuegen()` angelegt, nie direkt mit `new Mitglied(...)`. So vergibt die Bibliothek die Mitgliedsnummer automatisch und eindeutig.

**Single Source of Truth.**
Nur das Medium weiß, wer es ausgeliehen hat (`Ausleiher`). Mitglieder haben keine eigene Medienliste. Welche Medien ein Mitglied hat, ermittelt die Bibliothek mit `MedienVon()`. So kann die Information nie an zwei Stellen auseinanderlaufen.

**Basisklasse Medium.**
`MaximalAusleihTage` sowie `VerspaetungGebuehrProTag` sind abstrakte Properties und werden pro Kindklasse selbst definiert. Methoden `Ausleihen` `Zurueckgeben` `IstUeberfaellig` `CalcGesamtGebuehr` `CalcOverDueDays` stammen ebenfalls aus der Basisklasse und gelten für alle Kindklassen.
Dadurch rechnet CalcGesamtGebuehr() automatisch mit dem Wert der jeweiligen Medienart (Polymorphie). Eine neue Medienart braucht nur ihre eigenen Werte, die Logik erbt sie.

**Validierung mit Exceptions für echte Fehler.**
Ungültige Eingaben wie ein leerer Titel, ein ungültiges Genre oder `null` statt eines Mitglieds sind keine normalen Situationen, sondern Programmierfehler. 
Konstruktoren und Methoden prüfen ihre Parameter deshalb gleich zu Beginn und werfen eine Exception (**Fail Fast**): lieber laut scheitern als leise ein falsches Ergebnis liefern. 
Die `Konsole` prüft Benutzereingaben vorher selbst und fängt unerwartete Fehler zentral im Menü ab, damit das Programm weiterläuft.

**Speicher über Interfaces.**
Die `Bibliothek` speichert Medien und Mitglieder nicht selbst. Sie bekommt zwei Speicher über den Konstruktor (**Constructor Injection**) und kennt davon nur die Verträge `IMediumSpeicher` und `IMitgliederSpeicher`.
Die Regeln, also Prüfungen, Ausleihlimit, Nummernvergabe und Suchen, bleiben in der Bibliothek. 
Der Speicher legt nur ab und gibt heraus. Welche Umsetzung benutzt wird, entscheidet allein `Program.cs`. Aktuell speichern `InMemoryMediumSpeicher` und `InMemoryMitgliederSpeicher` im Arbeitsspeicher. 
Für die Datenbank kommt später eine weitere Umsetzung dazu, ohne dass sich die Bibliothek oder die Tests ändern.

## Fahrplan

- [x] Klasse `Buch`, Liste und Schleifen
- [x] Ausleihen mit Prüfung
- [x] Suchen und Zählen
- [x] Menü mit Ausleihen und Zurückgeben
- [x] Mitglieder und Ausleihlimits
- [x] Gebühren bei verspäteter Rückgabe
- [x] Unit-Tests
- [x] Vererbung
- [x] Interfaces 
- [x] Exceptions für echte Fehlerfälle 
- [ ] Datenbank mit EF Core
- [ ] Blazor-Frontend
- [ ] CSV-Import mit Prüfung jeder Zeile

## Starten

Voraussetzung: [.NET SDK](https://dotnet.microsoft.com/download)

```
git clone https://github.com/PhilipsDojo/bibliothek-from-scratch.git
cd bibliothek-from-scratch
dotnet run
```

## Technik

C# · .NET · Konsolen-App (später Blazor, EF Core)