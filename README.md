# Adventskranz · erster Unity-Web-Build

Du testest eine vorbereitete Unity-Szene und erstellst daraus einen Web-Build.
Der Kranz ist bereits in der Szene sichtbar. Im Play-Modus und im Browser zeigt
er an, wie viele Kerzen zum angezeigten Datum brennen.

## So startest du

1. Nimm die GitHub-Einladung für dein persönliches Klassen-Repo an,
   z. B. `01-Adventskranz`. Klone dein Repo auf deinen Rechner.
2. Verwende **Unity 6000.3.24f1**. Für den Browser-Build brauchst du das Modul
   **Web Build Support** für diese Version. Prüfe das im Unity Hub unter
   **Installs → Zahnrad bei der Editor-Version → Add modules**.
3. Öffne in GitHub **Issues** und bearbeite die vier Aufgaben in dieser
   Reihenfolge. Die genauen Schritte und Akzeptanzkriterien stehen in den Issues.

| Aufgabe | Ergebnis |
| --- | --- |
| Setup | Szene im Unity-Editor starten, **Product Name** setzen und die Änderung pushen |
| Test | Flammen mit Testdaten zählen, Ergebnisse im Issue kommentieren und Testdatum zurücksetzen |
| Build | Mit **Build And Run** nach `Builds/WebGL` bauen, Browser-Ergebnis prüfen und im Issue dokumentieren |
| Abgabe | Gesamten Inhalt von `Builds/WebGL` als `NN-WebGL.zip` in Teams einreichen und das Abgabe-Issue schließen |

Die Szene, die Datumsberechnung und die Flammensteuerung sind bereits vorhanden.
Für diesen Auftrag bearbeitest du die Projekteinstellungen und führst die
vorgegebenen Tests durch.

## Erwartetes Ergebnis für 2026

| Zeitraum | Brennende Kerzen |
| --- | ---: |
| Bis 28. November | 0 |
| 29. November bis 5. Dezember | 1 |
| 6. bis 12. Dezember | 2 |
| 13. bis 19. Dezember | 3 |
| 20. bis 24. Dezember | 4 |
| Ab 25. Dezember | 0 |

Für ein Testdatum wählst du in der **Hierarchy** das Objekt **Adventkranz**.
Trage vor **Play** im Inspector bei **Test Datum** z. B. `2026-12-13` ein.
Für den Web-Build muss das Feld wieder leer sein. Dann gilt das lokale Datum
des Browsers. Im **Scene**-Fenster kannst du den ausgewählten Kranz mit **F**
in den Bildausschnitt holen.

## Abgabe in Teams

Zippe den **gesamten Inhalt** von `Builds/WebGL`, damit `index.html`,
`Build/` und `TemplateData/` direkt in der ZIP-Datei liegen.
Ersetze `NN` im Dateinamen durch deine zweistellige Klassenlistennummer,
z. B. `01-WebGL.zip`. Lade die ZIP in der Teams-Aufgabe hoch und klicke
**Abgeben**. GitHub enthält deine Projektänderung und die Issue-Kommentare.
Der Build und seine ZIP bleiben im von Git ignorierten Ordner `Builds`.

## Wo liegt was?

- Szene: `Assets/MyGame/Scenes/Adventkranz.unity`
- Datum und Flammen: `Assets/MyGame/Scripts`
- Anbindung an das Browser-Datum: `Assets/MyGame/Plugins/WebGL`
