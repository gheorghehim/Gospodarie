from pathlib import Path
from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_COLOR_INDEX
from docx.shared import Pt, Cm
from docx.oxml.ns import qn

path = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_verificat_formatat.docx')
out = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_verificat_formatat_fara_bold_cod.docx')
doc = Document(str(path))

stage_titles = {
    'Modulul de conexiune la baza de date',
    'Modulul de înregistrare',
    'Modulul de autentificare',
    'Modulul principal și gestionarea rolurilor',
    'Modulul Dashboard',
    'Modulul de gestionare a animalelor',
    'Modulul de căutare și filtrare',
    'Modulul de tratamente',
    'Modulul de producție',
    'Modulul de gestionare a utilizatorilor',
    'Modulul Setări și tema dark/light',
}

def set_run(run, size=12, bold=False, font='Times New Roman'):
    run.font.name = font
    run._element.rPr.rFonts.set(qn('w:eastAsia'), font)
    run.font.size = Pt(size)
    run.bold = bold

for p in doc.paragraphs:
    text = p.text.strip()
    if not text:
        continue

    # These are not official subchapters, so keep them as plain text labels.
    if text in stage_titles:
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.first_line_indent = None
        p.paragraph_format.line_spacing = 1.5
        p.paragraph_format.space_before = Pt(6)
        p.paragraph_format.space_after = Pt(3)
        p.paragraph_format.page_break_before = False
        for r in p.runs:
            set_run(r, size=12, bold=False)

    # Code placeholders must look like code text, not like bold figure descriptions.
    if text.startswith('[Loc pentru secvența de cod:'):
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.first_line_indent = None
        p.paragraph_format.line_spacing = 1
        p.paragraph_format.space_before = Pt(6)
        p.paragraph_format.space_after = Pt(3)
        for r in p.runs:
            set_run(r, size=10, bold=False, font='Courier New')
            r.font.highlight_color = WD_COLOR_INDEX.YELLOW

    # Captions attached to code snippets should not be bold.
    if 'Secvența de cod' in text:
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.first_line_indent = None
        p.paragraph_format.line_spacing = 1.5
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(8)
        for r in p.runs:
            set_run(r, size=12, bold=False)

# Save as a new copy so the previous checked version remains available.
doc.save(str(out))
print(out)
