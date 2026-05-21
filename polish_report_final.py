from pathlib import Path
import re
from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_COLOR_INDEX
from docx.enum.section import WD_SECTION_START
from docx.shared import Pt, Cm
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

src = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_structura_ca_modelul.docx')
out = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_verificat_formatat.docx')
doc = Document(str(src))

# Page setup according to the structure file from the teacher: A4,
# left 20 mm, right 10 mm, top/bottom 20 mm.
for section in doc.sections:
    section.page_width = Cm(21)
    section.page_height = Cm(29.7)
    section.left_margin = Cm(2)
    section.right_margin = Cm(1)
    section.top_margin = Cm(2)
    section.bottom_margin = Cm(2)

# Basic helpers.
def set_run_font(run, size=12, bold=None, italic=None, font='Times New Roman'):
    run.font.name = font
    run._element.rPr.rFonts.set(qn('w:eastAsia'), font)
    run.font.size = Pt(size)
    if bold is not None:
        run.bold = bold
    if italic is not None:
        run.italic = italic

def set_text(paragraph, text):
    paragraph.text = text
    return paragraph

def maybe_undouble(text):
    text = text.strip()
    if len(text) % 2 == 0:
        half = len(text) // 2
        if text[:half] == text[half:]:
            return text[:half]
    # Captions produced as repeated strings are sometimes not exactly half due to spacing.
    m = re.match(r'^(Figura\s+\d+\.\d+\s*[–-].+?)(Figura\s+\d+\.\d+\s*[–-].+)$', text)
    if m and m.group(1).strip() == m.group(2).strip():
        return m.group(1).strip()
    return text

def is_main_chapter(text):
    t = text.strip()
    if t in {'REZUMAT', 'INTRODUCERE', 'CONCLUZII', 'BIBLIOGRAFIE', 'ANEXA A'}:
        return True
    return bool(re.match(r'^\d+\s+[^.]', t))

def is_subchapter(text):
    return bool(re.match(r'^\d+\.\d+\s+', text.strip()))

def is_figure_caption(text):
    return bool(re.match(r'^Figura\s+\d+\.\d+\s*[–-]\s+', text.strip()))

def is_placeholder(text):
    return text.strip().startswith('[Loc pentru')

def is_code_placeholder(text):
    return text.strip().startswith('[Loc pentru secvența de cod')

def format_main_chapter(p):
    p.style = doc.styles['Heading 1']
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(12)
    p.paragraph_format.page_break_before = True
    for r in p.runs:
        set_run_font(r, size=13, bold=True)

def format_subchapter(p):
    p.style = doc.styles['Heading 1']
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after = Pt(6)
    p.paragraph_format.page_break_before = False
    for r in p.runs:
        set_run_font(r, size=12, bold=True)

def format_text(p):
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p.paragraph_format.first_line_indent = Cm(1.25)
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(6)
    p.paragraph_format.page_break_before = False
    for r in p.runs:
        set_run_font(r, size=12, bold=False, font='Times New Roman')

def format_subtitle(p):
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after = Pt(6)
    p.paragraph_format.page_break_before = False
    for r in p.runs:
        set_run_font(r, size=12, bold=True)

def format_caption(p):
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(8)
    p.paragraph_format.page_break_before = False
    for r in p.runs:
        set_run_font(r, size=12, bold=True)

def format_placeholder(p, code=False):
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after = Pt(3)
    p.paragraph_format.page_break_before = False
    for r in p.runs:
        set_run_font(r, size=10 if code else 12, bold=True, font='Courier New' if code else 'Times New Roman')
        r.font.highlight_color = WD_COLOR_INDEX.YELLOW

# Text corrections and citation insertion.
replacements = {
    'ANALIZA DOMENIULUI DE STUDIU': '1 ANALIZA DOMENIULUI DE STUDIU',
    '2 MODELAREA SISTEMUL INFORMATIC': '2 MODELAREA SISTEMULUI INFORMATIC',
    '1.4 Proiectarea interfetei aplicatiei': '1.4 Proiectarea interfeței aplicației',
    'Figura 1.4 – Pagina de inregistrare': 'Figura 1.4 – Pagina de înregistrare',
    'Figura 1.5 – Pagina principala': 'Figura 1.5 – Pagina principală',
    'Figura 1.6 – Pagina productiei': 'Figura 1.6 – Pagina producției',
    'Figura 1.7 – Pagina de gestionare a tratamente': 'Figura 1.7 – Pagina de gestionare a tratamentelor',
    'Figura 1.8 – Pagina gestionare a utilizatorilor': 'Figura 1.8 – Pagina de gestionare a utilizatorilor',
    'Figura 1.9 – Pagina de setari': 'Figura 1.9 – Pagina de setări',
    'Figura 2.1-Diagrama Use-Case a aplicației AgriManager': 'Figura 2.1 – Diagrama Use-Case a aplicației AgriManager',
    'Figura 2.5 - Diagrama de secvență adăugarea unui animal': 'Figura 2.4 – Diagrama de secvență pentru adăugarea unui animal',
}

for p in doc.paragraphs:
    txt = p.text.strip()
    if not txt:
        continue
    cleaned = maybe_undouble(txt)
    if cleaned != txt:
        set_text(p, cleaned)
        txt = cleaned
    if txt in replacements:
        set_text(p, replacements[txt])
        txt = replacements[txt]

# Insert numeric references in the order of first use.
for p in doc.paragraphs:
    t = p.text
    nt = t
    if 'FarmOS este' in nt and 'FarmOS[1]' not in nt:
        nt = nt.replace('FarmOS este', 'FarmOS[1] este')
    if 'LivestockCity este' in nt and 'LivestockCity[2]' not in nt:
        nt = nt.replace('LivestockCity este', 'LivestockCity[2] este')
    if 'Agrimaster este' in nt and 'Agrimaster[3]' not in nt:
        nt = nt.replace('Agrimaster este', 'Agrimaster[3] este')
    if 'UML (Unified Modeling Language)' in nt and 'UML[4]' not in nt:
        nt = nt.replace('UML (Unified Modeling Language)', 'UML[4] (Unified Modeling Language)')
    if 'instrumentul online draw.io' in nt and 'draw.io[5]' not in nt:
        nt = nt.replace('instrumentul online draw.io', 'instrumentul online draw.io[5]')
    if 'Windows Forms pentru construirea interfeței desktop' in nt and 'Windows Forms[6]' not in nt:
        nt = nt.replace('Windows Forms pentru construirea interfeței desktop', 'Windows Forms[6] pentru construirea interfeței desktop')
    if 'MySQL pentru stocarea informațiilor' in nt and 'MySQL[7]' not in nt:
        nt = nt.replace('MySQL pentru stocarea informațiilor', 'MySQL[7] pentru stocarea informațiilor')
    if 'MySQL Server instalat local' in nt and 'MySQL Server[7]' not in nt:
        nt = nt.replace('MySQL Server instalat local', 'MySQL Server[7] instalat local')
    if 'Microsoft .NET Framework 4.8' in nt and 'Microsoft .NET Framework 4.8[8]' not in nt:
        nt = nt.replace('Microsoft .NET Framework 4.8', 'Microsoft .NET Framework 4.8[8]')
    if nt != t:
        set_text(p, nt)

# Remove old bibliography content between BIBLIOGRAFIE and ANEXA A, then insert formatted entries.
body = doc._body._element
paras = doc.paragraphs
bib_p = None
annex_p = None
for p in paras:
    if p.text.strip() == 'BIBLIOGRAFIE':
        bib_p = p._p
    if p.text.strip() == 'ANEXA A':
        annex_p = p._p
        break
if bib_p is not None and annex_p is not None:
    children = list(body)
    bi = children.index(bib_p)
    ai = children.index(annex_p)
    for child in children[bi+1:ai]:
        body.remove(child)

annex_anchor = None
for p in doc.paragraphs:
    if p.text.strip() == 'ANEXA A':
        annex_anchor = p
        break

bibliography = [
    '[1]\t„farmOS”. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://farmos.org/',
    '[2]\t„LivestockCity | The smart farmer\'s all-in-one toolkit”. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://www.livestockcity.com/services/',
    '[3]\t„Agrimaster: Farm Financial Management Software”. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://www.agrimaster.com.au/',
    '[4]\t„Unified Modeling Language”, Wikipedia. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://en.wikipedia.org/wiki/Unified_Modeling_Language',
    '[5]\t„Flowchart Maker and Online Diagram Software”, draw.io. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://draw.io/',
    '[6]\t„Create a Windows Forms app tutorial - Windows Forms”, Microsoft Learn. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://learn.microsoft.com/en-us/dotnet/desktop/winforms/get-started/create-app-visual-studio',
    '[7]\t„MySQL Community Server”, MySQL. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://dev.mysql.com/downloads/mysql/',
    '[8]\t„Download .NET Framework 4.8”, Microsoft .NET. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://dotnet.microsoft.com/en-US/download/dotnet-framework/net48',
]
if annex_anchor is not None:
    for entry in reversed(bibliography):
        p = annex_anchor.insert_paragraph_before(entry)
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.first_line_indent = None
        p.paragraph_format.left_indent = Cm(0)
        p.paragraph_format.line_spacing = 1
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(3)
        # Tab stop after the reference number, matching the example layout.
        p.paragraph_format.tab_stops.add_tab_stop(Cm(1.25))
        for r in p.runs:
            set_run_font(r, size=12, bold=False)

# Format all paragraphs from REZUMAT onward, preserving title page as much as possible.
start_format = False
subtitle_labels = {
    'Modulul de conexiune la baza de date', 'Modulul de înregistrare', 'Modulul de autentificare',
    'Modulul principal și gestionarea rolurilor', 'Modulul Dashboard', 'Modulul de gestionare a animalelor',
    'Modulul de căutare și filtrare', 'Modulul de tratamente', 'Modulul de producție',
    'Modulul de gestionare a utilizatorilor', 'Modulul Setări și tema dark/light'
}
for p in doc.paragraphs:
    txt = p.text.strip()
    if txt == 'REZUMAT':
        start_format = True
    if not start_format or not txt:
        continue
    if is_main_chapter(txt):
        format_main_chapter(p)
    elif is_subchapter(txt):
        format_subchapter(p)
    elif txt in subtitle_labels:
        format_subtitle(p)
    elif is_figure_caption(txt):
        format_caption(p)
    elif is_placeholder(txt):
        format_placeholder(p, code=is_code_placeholder(txt))
    elif re.match(r'^\[\d+\]\t', txt):
        # Bibliography entry.
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.first_line_indent = None
        p.paragraph_format.line_spacing = 1
        p.paragraph_format.space_before = Pt(0)
        p.paragraph_format.space_after = Pt(3)
        for r in p.runs:
            set_run_font(r, size=12, bold=False)
    else:
        format_text(p)

# REZUMAT should not force a blank page if it is already placed after the title; keep page-break behavior only for core chapters.
for p in doc.paragraphs:
    txt = p.text.strip()
    if txt == 'REZUMAT':
        p.paragraph_format.page_break_before = False
    if txt == 'ANEXA A':
        p.paragraph_format.page_break_before = True

# Add centered page number in the footer after the first section, keeping title/front matter unnumbered where possible.
def add_page_number(paragraph):
    paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = paragraph.add_run()
    fld_begin = OxmlElement('w:fldChar')
    fld_begin.set(qn('w:fldCharType'), 'begin')
    instr = OxmlElement('w:instrText')
    instr.set(qn('xml:space'), 'preserve')
    instr.text = 'PAGE'
    fld_sep = OxmlElement('w:fldChar')
    fld_sep.set(qn('w:fldCharType'), 'separate')
    fld_end = OxmlElement('w:fldChar')
    fld_end.set(qn('w:fldCharType'), 'end')
    run._r.append(fld_begin)
    run._r.append(instr)
    run._r.append(fld_sep)
    run._r.append(fld_end)
    set_run_font(run, size=12)

for idx, section in enumerate(doc.sections):
    if idx == 0:
        continue
    section.footer.is_linked_to_previous = False
    f = section.footer.paragraphs[0]
    f.clear()
    add_page_number(f)

# Last sanity pass: remove any remaining exact doubled paragraph text.
for p in doc.paragraphs:
    txt = p.text.strip()
    cleaned = maybe_undouble(txt)
    if cleaned != txt:
        set_text(p, cleaned)
        if is_figure_caption(cleaned):
            format_caption(p)
        elif cleaned in subtitle_labels:
            format_subtitle(p)
        elif is_placeholder(cleaned):
            format_placeholder(p, code=is_code_placeholder(cleaned))

# Save final document.
doc.save(out)
print(out)
