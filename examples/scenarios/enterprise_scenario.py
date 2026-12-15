#!/usr/bin/env python3
"""CleanEDI v1.0.0 — Enterprise Industry Scenario Verification."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]

def main() -> None:
    inp = ROOT / "samples" / "inputs" / "sample_desadv.edi"
    prev = ROOT / "samples" / "previews" / "preview.svg"
    assert inp.is_file(), f"Missing synthetic input: {inp}"
    assert prev.is_file(), f"Missing preview SVG: {prev}"
    print(f"[CleanEDI Scenario] Input={inp.name} ({inp.stat().st_size} B) | Preview={prev.name} ({prev.stat().st_size} B)")
    print("Product Page: https://renderlabels.com/cleanedi/")

if __name__ == "__main__":
    main()
