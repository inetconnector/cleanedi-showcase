<p align="right">
  <a href="./README.md">🇺🇸 English</a> · <strong>🇩🇪 Deutsch</strong>
</p>

# CleanEDI (`v1.0.0`) — Offizielles Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/de/cleanedi/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/de/cleanedi/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/cleanedi-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Zero-Dependency Rust UN/EDIFACT (ISO 9735) & OpenPeppol BIS 3.0 Offline EDI-SDK**
>
> 🌐 **Produktseite (DE):** https://renderlabels.com/de/cleanedi/ · 📖 **Handbuch:** https://renderlabels.com/cleanedi/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/cleanedi/#playground

![CleanEDI Preview](./samples/previews/preview.svg)

## Überblick & Kernfunktionen

- UN/EDIFACT (ISO 9735) parser, validator, and structured JSON/CleanInvoice mapper
- OpenPeppol BIS 3.0 UBL validation (INVOICE, ORDER T01, DESADV T16)
- Automated CONTRL and APERAK acknowledgment generation
- German energy structural EDIFACT syntax and MaLo/MeLo check-digit validation

- **Unterstützte Plattformen:** `win-x64, linux-x64, linux-x86, linux-arm64, linux-armhf, wasm32`
- **Sprach-Bindings:** `C, C++, C#/.NET, Go, Python, Node.js/WASM, PHP, Java, Rust`
- **Offline-Lizenzierung:** RFC 8032 Ed25519 (`CLEANEDI1.0-1....`) — kein Phone-Home, keine Telemetrie, 100 % Air-Gap-fähig.

## Branchen- & Einsatzszenarien

| Branche / Anwendungsfall | Typischer Produktions-Workflow |
|---|---|
| **Handel & Großhandel EDI** | UN/EDIFACT ORDERS, DESADV & INVOIC parsen und erzeugen |
| **OpenPeppol BIS 3.0** | Offline-UBL-Validierung geprüft gegen offizielle Peppol-XSLT-Suiten |
| **ERP-Integration** | Verlustfreie bidirektionale UN/EDIFACT ↔ JSON-Transformation |
| **Quittierungen** | Automatisierte CONTRL- & APERAK-Syntax-/Anwendungsquittungen |

## 60-Sekunden-Schnellstart

```bash
# 1. Showcase-Repository klonen
git clone https://github.com/inetconnector/cleanedi-showcase.git
cd cleanedi-showcase

# 2. Offizielles Multi-Architektur-SDK von renderlabels.com laden
#    https://renderlabels.com/cleanedi/cleanedi-sdk-1.0.0.zip

# 3. Python-Schnellstart ausführen
python examples/python/quickstart.py

# 4. Branchen-Szenario ausführen
python examples/scenarios/enterprise_scenario.py
```

## Integrationsarchitektur

```mermaid
flowchart LR
  In["Synthetischer Input<br/>samples/inputs/sample_desadv.edi"] --> App["Host-App<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stabile C-ABI / WASM-ABI<br/>CleanEDI v1.0.0"]
  ABI --> Out["Deterministischer Output<br/>SVG / PDF / JSON / Validierung"]
```

Siehe [docs/ARCHITECTURE.de.md](./docs/ARCHITECTURE.de.md) für Details.

## Verifizierte Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Schnittstelle | p50 | p95 | Durchsatz |
|---|---|---:|---:|---:|
| Parse + Validate EDIFACT INVOIC D96A | `Python ctypes -> cleanedi_ffi.dll` | 51.4 µs | 54.3 µs | **19,240.8 ops/s** |
| Map EDIFACT INVOIC -> CleanInvoice JSON | `Python ctypes -> cleanedi_ffi.dll` | 46.2 µs | 48.6 µs | **21,505.2 ops/s** |
| Validate OpenPeppol BIS 3.0 UBL Invoice | `Python ctypes -> cleanedi_ffi.dll` | 89.2 µs | 153.4 µs | **10,508.2 ops/s** |

## Standards, Konformität & Transparente Grenzen

| Standard / Spezifikation | Status |
|---|---|
| `ISO 9735 (UN/EDIFACT)` | Implemented / Profile Verified |
| `OpenPeppol BIS 3.0` | Implemented / Profile Verified |
| `EN 16931 UBL` | Implemented / Profile Verified |
| `CONTRL / APERAK` | Implemented / Profile Verified |

**Transparente Leistungsgrenzen:**
- Offline validator, mapper, and translator only — NOT an accredited live Peppol AS4 Access Point (BLK-EDI-PEPPOL-AP).
- German energy profiles include structural EDIFACT syntax and MaLo/MeLo check-digit validation; proprietary licensed edi@energy BDEW AHB condition tables are excluded (BLK-EDI-BDEW).
- No macOS .dylib binary shipped.

## Lizenzierung, 14-Tage-Testkey & Offizielle Links

- **Showcase-Code in diesem Repo:** MIT-Lizenz ([LICENSE](./LICENSE))
- **Kommerzielle SDK-Binärdateien & 14-Tage-Testkey:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/cleanedi-1.0.0.cdx.json
- **Umbrella Suite Hub (alle 12 SDKs):** https://github.com/inetconnector/renderlabels-suite-showcase
