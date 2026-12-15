<p align="right">
  <strong>🇺🇸 English</strong> · <a href="./README.de.md">🇩🇪 Deutsch</a>
</p>

# CleanEDI (`v1.0.0`) — Official Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/cleanedi/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/cleanedi/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/cleanedi-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Zero-Dependency Rust UN/EDIFACT (ISO 9735) & OpenPeppol BIS 3.0 Offline EDI SDK**
>
> 🌐 **Product Page:** https://renderlabels.com/cleanedi/ · 📖 **Manual:** https://renderlabels.com/cleanedi/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/cleanedi/#playground

![CleanEDI Preview](./samples/previews/preview.svg)

## Overview & Core Capabilities

- UN/EDIFACT (ISO 9735) parser, validator, and structured JSON/CleanInvoice mapper
- OpenPeppol BIS 3.0 UBL validation (INVOICE, ORDER T01, DESADV T16)
- Automated CONTRL and APERAK acknowledgment generation
- German energy structural EDIFACT syntax and MaLo/MeLo check-digit validation

- **Supported Platforms:** `win-x64, linux-x64, linux-x86, linux-arm64, linux-armhf, wasm32`
- **Language Bindings:** `C, C++, C#/.NET, Go, Python, Node.js/WASM, PHP, Java, Rust`
- **Offline Licensing:** RFC 8032 Ed25519 (`CLEANEDI1.0-1....`) — zero phone-home, zero telemetry, 100% air-gap ready.

## Industry Use Cases & Enterprise Scenarios

| Industry / Use Case | Typical Production Workflow |
|---|---|
| **Retail & Wholesale EDI** | Parse & generate UN/EDIFACT ORDERS, DESADV & INVOIC messages |
| **OpenPeppol BIS 3.0** | Offline UBL validation verified against official Peppol XSLT suites |
| **ERP Integration** | Lossless bidirectional UN/EDIFACT ↔ structured JSON transformation |
| **Acknowledgements** | Automated CONTRL & APERAK syntax/application acknowledgement generation |

## 60-Second Quickstart

```bash
# 1. Clone this showcase repository
git clone https://github.com/inetconnector/cleanedi-showcase.git
cd cleanedi-showcase

# 2. Download the official multi-architecture SDK archive from renderlabels.com
#    https://renderlabels.com/cleanedi/cleanedi-sdk-1.0.0.zip

# 3. Run the Python quickstart
python examples/python/quickstart.py

# 4. Run the enterprise scenario demo
python examples/scenarios/enterprise_scenario.py
```

## Integration Architecture

```mermaid
flowchart LR
  In["Synthetic Input<br/>samples/inputs/sample_desadv.edi"] --> App["Host Application<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stable C-ABI / WASM-ABI<br/>CleanEDI v1.0.0"]
  ABI --> Out["Deterministic Output<br/>SVG / PDF / JSON / Validation"]
```

See [docs/ARCHITECTURE.md](./docs/ARCHITECTURE.md) for integration details.

## Verified Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Interface | p50 | p95 | Throughput |
|---|---|---:|---:|---:|
| Parse + Validate EDIFACT INVOIC D96A | `Python ctypes -> cleanedi_ffi.dll` | 51.4 µs | 54.3 µs | **19,240.8 ops/s** |
| Map EDIFACT INVOIC -> CleanInvoice JSON | `Python ctypes -> cleanedi_ffi.dll` | 46.2 µs | 48.6 µs | **21,505.2 ops/s** |
| Validate OpenPeppol BIS 3.0 UBL Invoice | `Python ctypes -> cleanedi_ffi.dll` | 89.2 µs | 153.4 µs | **10,508.2 ops/s** |

## Standards, Conformance & Scope Boundaries

| Standard / Specification | Status |
|---|---|
| `ISO 9735 (UN/EDIFACT)` | Implemented / Profile Verified |
| `OpenPeppol BIS 3.0` | Implemented / Profile Verified |
| `EN 16931 UBL` | Implemented / Profile Verified |
| `CONTRL / APERAK` | Implemented / Profile Verified |

**Transparent Scope Boundaries:**
- Offline validator, mapper, and translator only — NOT an accredited live Peppol AS4 Access Point (BLK-EDI-PEPPOL-AP).
- German energy profiles include structural EDIFACT syntax and MaLo/MeLo check-digit validation; proprietary licensed edi@energy BDEW AHB condition tables are excluded (BLK-EDI-BDEW).
- No macOS .dylib binary shipped.

## Licensing, 14-Day Trial Key & Official Links

- **Showcase Demo Code in this Repo:** MIT License ([LICENSE](./LICENSE))
- **Commercial SDK Binaries & 14-Day Trial Key:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/cleanedi-1.0.0.cdx.json
- **Umbrella Suite Hub (All 12 SDKs):** https://github.com/inetconnector/renderlabels-suite-showcase
