# DSO Sharp (Adapted v41 Fork)

Diese Version basiert auf `dso-sharp` und wurde erweitert, um moderne Torque/Torque2D-DSO-Dateien mit **Version 41** zu dekompilieren.

## Was diese Fork kann

- DSO v41 wird direkt unterstuetzt (`-g t41`)
- robuste Best-Effort-Dekompilierung bei teilweise kaputten oder unbekannten Bytecode-Stellen
- deutlich weniger Abbrueche bei grossen Script-Sammlungen
- partielles Output-Fallback statt kompletter Fehlermeldung bei einzelnen AST/Codegen-Problemen

## Unterschied zum Original

Die wichtigsten Unterschiede sind in `CHANGES_FROM_ORIGINAL.md` dokumentiert.

Kurzfassung:

- neuer Game-Mode `t41` (Torque/Torque2D DSO v41)
- v41-Opcodes und DOCBLOCK-Handling
- robustere Bytecode-, CFG- und AST-Verarbeitung
- bessere Fehlerbehandlung bei Script-Generierung

## Nutzung

CLI:

```bash
dso-sharp <path1[, path2[, ...]]> [-h] [-q] [-g game] [-d | -D] [-X]
```

Beispiel fuer v41:

```bash
dso-sharp "Z:\DSO\spaz\game" -X -g t41
```

### Flags

| Flag | Beschreibung |
|:-----|:-------------|
| `-h` | Hilfe anzeigen |
| `-q` | Ausgabe reduzieren |
| `-g` | Game/Format explizit waehlen |
| `-d` | zusaetzlich `.disasm` schreiben |
| `-D` | nur Disassembly schreiben |
| `-X` | non-interactive CLI-Modus |

### Unterstuetzte Game-IDs

| Wert | Engine/Game |
|:-----|:------------|
| `auto` | automatische Erkennung |
| `tge10` | Torque Game Engine 1.0-1.3 |
| `tge14` | Torque Game Engine 1.4 |
| `t2` | Tribes 2 |
| `tfd` | The Forgettable Dungeon |
| `blv1` | Blockland v1 |
| `blv20` | Blockland v20 |
| `blv21` | Blockland v21 |
| `t41` | Torque/Torque2D (DSO v41) |

## Build

### Windows (.NET 8 SDK)

```bash
dotnet build -c Release
```

Self-contained Publish (optional):

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

## Git-Upload (sauber)

1. `dotnet clean`
2. pruefen, dass keine grossen Artefakte committet werden (`bin/`, `obj/` sind per `.gitignore` ausgeschlossen)
3. README + `CHANGES_FROM_ORIGINAL.md` committen
4. Tag setzen (z.B. `v41-adapted-1.0.0`)

## Hinweise

- Diese Fork priorisiert **Erfolg bei grossen Mengen realer Dateien** vor strengem Abbruch bei jedem inkonsistenten Bytecode.
- Bei seltenen Problemdateien kann ein partielles Script erzeugt werden; das wird in der Ausgabe als Warning angezeigt.
