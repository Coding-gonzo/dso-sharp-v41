# Changes From Original

Diese Datei beschreibt die Anpassungen dieser Fork gegenueber dem urspruenglichen `dso-sharp`.

## Ziel der Fork

- Unterstuetzung fuer Torque/Torque2D **DSO Version 41**
- moeglichst hohe Erfolgsquote auf realen Script-Bestaenden

## Funktionale Aenderungen

1. Neue v41-Identifikation und CLI-Option
- neuer Versionswert `41`
- neuer Identifier `Torque41`
- neue CLI-Game-ID: `t41`

2. v41-Opcodes und Mapping
- neues Opcode-Profil unter `Versions/Torque41/`
- `OP_DOCBLOCK_STR` eingefuehrt
- v41-Offsets fuer `LOADIMMED_IDENT`, `CALLFUNC`, `PUSH`, `BREAK` usw. abgebildet

3. Loader/Reader-Anpassungen
- v41 nutzt Constructor-Loader-Reihenfolge (String/String/Float/Float Tabellen)
- robustere Behandlung unbekannter Opcodes (Best-Effort statt Hard-Fail)
- Float-Immediate-Fallback: out-of-range Float-Tabellenindex wird als inline float32 interpretiert

4. Disassembler-Validierung entschaerft
- unplausible Function-End- oder Branch-Grenzen fuehren nicht mehr zwangslaeufig zum Abbruch
- stattdessen Weiterverarbeitung im Best-Effort-Modus

5. Control-Flow/AST-Robustheit
- Null-/Bounds-Schutz im `ControlFlowAnalyzer`
- zusaetzliche Schutzpfade in `AST\Builder`
- If->Ternary-Konvertierung faellt bei Fehlern auf If-Node zurueck statt Exception
- Rekursionsschutz in Parse-Ranges gegen tiefe/zyklische Muster

6. Output/Fehlerbehandlung
- Script-Write-Fehler zaehlen korrekt als Fehler
- Fallback fuer Codegen: wenn Gesamt-Generierung scheitert, wird node-weise partieller Output geschrieben (mit Warning)

## Ergebnis

- Deutlich hoehere Erfolgsquote auf v41-Dateien
- Vollstaendige Durchlaeufe auf grossen Ordnern ohne Prozessabsturz
- Restprobleme werden, falls moeglich, als partieller Output statt als Totalausfall behandelt

## Betroffene Hauptdateien

- `Constants.cs`
- `Versions/GameVersion.cs`
- `Util/CommandLineParser.cs`
- `Opcodes/Ops.cs`
- `Versions/Torque41/Ops.cs` (neu)
- `Disassembler/BytecodeReader.cs`
- `Disassembler/Disassembler.cs`
- `ControlFlow/ControlFlowAnalyzer.cs`
- `AST/Builder.cs`
- `Decompiler.cs`
