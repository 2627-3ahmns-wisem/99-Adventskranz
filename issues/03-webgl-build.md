# Build: Web-Build erstellen und im Browser prüfen

**Labels:** `webgl`

## Aufgabe
Baue die Szene als Web-Build und prüfe sie im Browser.

1. Prüfe, ob **Test Datum** in der gespeicherten Szene leer ist. Öffne **File → Build Profiles**.
2. Wähle links **Web** und klicke **Switch Platform**. Fehlt **Web**, prüfe in Unity Hub das Modul **Web Build Support** für die verwendete Editor-Version.
3. Die Szene `Assets/MyGame/Scenes/Adventkranz.unity` ist schon in der Szenenliste eingetragen.
4. Klicke **Build And Run**. Lege im Projektordner einen Ordner `Builds/WebGL` an und wähle ihn aus. Git ignoriert diesen Ordner.
5. Nach dem Build öffnet sich der Browser. Prüfe das angezeigte Datum und zähle die Flammen.
6. Schreibe als **Kommentar in dieses Issue**:
   - Browser und Version
   - angezeigtes Datum
   - erwartete Anzahl laut README
   - tatsächlich sichtbare Anzahl
7. Schließe das Issue, wenn dein Browser-Test abgeschlossen ist.

## Hinweis
Ein Doppelklick auf `index.html` funktioniert nicht, der Browser blockiert dann das Laden. Starte den Build mit **Build And Run** oder über einen lokalen Webserver.

## Akzeptanzkriterien
- [ ] Der Build läuft ohne Fehler in der Console durch.
- [ ] Der Kranz erscheint im Browser mit dem richtigen Datum.
- [ ] Der Kommentar enthält Browser, Datum, erwartete und sichtbare Anzahl.
- [ ] `git status` zeigt den Ordner `Builds` nicht an.
- [ ] Das Issue ist geschlossen.
