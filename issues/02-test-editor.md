# Test: Kerzen im Editor mit Testdatum prüfen

**Labels:** `test`

## Aufgabe
Prüfe im Editor, ob für verschiedene Tage die richtige Anzahl an Kerzen brennt.

1. Wähle in der Hierarchy das Objekt **Adventkranz**.
2. Trage außerhalb des Play-Modus im Inspector bei **Test Datum** ein Datum im Format `JJJJ-MM-TT` ein, z. B. `2026-12-13`.
3. Starte **Play** und zähle die Flammen. Beende Play wieder.
4. Wiederhole das für alle Testfälle unten.
5. Schreibe deine Ergebnisse als **Kommentar in dieses Issue**. Kopiere dazu die Tabelle und fülle die letzte Spalte aus.
6. Leere das Feld **Test Datum** außerhalb des Play-Modus, speichere die Szene und schließe das Issue.

| Test Datum | Erwartet | Sichtbar |
| --- | ---: | ---: |
| `2026-11-28` | 0 | |
| `2026-11-29` | 1 | |
| `2026-12-05` | 1 | |
| `2026-12-06` | 2 | |
| `2026-12-13` | 3 | |
| `2026-12-20` | 4 | |
| `2026-12-24` | 4 | |
| `2026-12-25` | 0 | |
| `13.12.2026` | Anzahl für das heutige Datum laut README | |

Der letzte Fall hat ein falsches Format. Dann soll das Programm das echte Datum verwenden.

## Akzeptanzkriterien
- [ ] Der Kommentar enthält alle neun Testfälle mit Ergebnis.
- [ ] Weicht ein Ergebnis ab, steht im Kommentar ein Satz dazu.
- [ ] Das Feld **Test Datum** ist wieder leer und die Szene ist gespeichert.
- [ ] Das Issue ist geschlossen.
