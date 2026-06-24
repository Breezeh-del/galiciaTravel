import json
import re
import sys
from pathlib import Path

from docx import Document
from docx.table import Table
from docx.text.paragraph import Paragraph


def normalize(value):
    return " ".join(value.replace("\xa0", " ").split())


def extract(source_path):
    document = Document(source_path)
    blocks = []
    for child in document.element.body.iterchildren():
        if child.tag.endswith("}p"):
            paragraph = Paragraph(child, document)
            text = normalize(paragraph.text)
            if not text:
                continue
            style = paragraph.style.name if paragraph.style else ""
            if style.startswith("Heading"):
                match = re.search(r"(\d+)$", style)
                blocks.append({"type": "heading", "level": int(match.group(1)) if match else 2, "text": text})
            elif style.startswith("List"):
                blocks.append({"type": "listItem", "text": text})
            else:
                blocks.append({"type": "paragraph", "text": text})
        elif child.tag.endswith("}tbl"):
            table = Table(child, document)
            rows = [[normalize(cell.text) for cell in row.cells] for row in table.rows]
            blocks.append({"type": "table", "headers": rows[0], "rows": rows[1:]})

    title = blocks.pop(0)["text"]
    subtitle = blocks.pop(0)["text"]
    introduction = blocks.pop(0)["text"]
    return {"title": title, "subtitle": subtitle, "introduction": introduction, "blocks": blocks}


if __name__ == "__main__":
    if len(sys.argv) != 3:
        raise SystemExit("Uso: python tools/import_docx.py ruta/guia.docx id-del-viaje")
    source = Path(sys.argv[1])
    trip_id = sys.argv[2]
    project_root = Path(__file__).resolve().parents[1]
    destination = project_root / "Trips" / trip_id / "travel-guide.json"
    if not destination.parent.exists():
        raise SystemExit(f"Primero crea el viaje con tools/new-trip.ps1 -TripId {trip_id}")
    destination.write_text(json.dumps(extract(source), ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"Guía importada en {destination}")
