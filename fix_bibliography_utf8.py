from pathlib import Path
from docx import Document
from docx.shared import Pt, Cm
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn

path = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_verificat_formatat.docx')
doc = Document(str(path))

def set_run_font(run, size=12, font='Times New Roman'):
    run.font.name = font
    run._element.rPr.rFonts.set(qn('w:eastAsia'), font)
    run.font.size = Pt(size)

body = doc._body._element
bib = None
annex = None
for para in doc.paragraphs:
    if para.text.strip() == 'BIBLIOGRAFIE':
        bib = para._p
    if para.text.strip() == 'ANEXA A':
        annex = para._p
        break
children = list(body)
bi = children.index(bib)
ai = children.index(annex)
for child in children[bi+1:ai]:
    body.remove(child)

anchor = None
for para in doc.paragraphs:
    if para.text.strip() == 'ANEXA A':
        anchor = para
        break

entries = [
    '[1]\t„farmOS”. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://farmos.org/',
    '[2]\t„LivestockCity | The smart farmer\'s all-in-one toolkit”. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://www.livestockcity.com/services/',
    '[3]\t„Agrimaster: Farm Financial Management Software”. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://www.agrimaster.com.au/',
    '[4]\t„Unified Modeling Language”, Wikipedia. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://en.wikipedia.org/wiki/Unified_Modeling_Language',
    '[5]\t„Flowchart Maker and Online Diagram Software”, draw.io. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://draw.io/',
    '[6]\t„Create a Windows Forms app tutorial - Windows Forms”, Microsoft Learn. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://learn.microsoft.com/en-us/dotnet/desktop/winforms/get-started/create-app-visual-studio',
    '[7]\t„MySQL Community Server”, MySQL. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://dev.mysql.com/downloads/mysql/',
    '[8]\t„Download .NET Framework 4.8”, Microsoft .NET. Data accesării: 20 mai 2026. [Online]. Disponibil la: https://dotnet.microsoft.com/en-US/download/dotnet-framework/net48',
]
for entry in entries:
    para = anchor.insert_paragraph_before(entry)
    para.alignment = WD_ALIGN_PARAGRAPH.LEFT
    para.paragraph_format.left_indent = Cm(1.25)
    para.paragraph_format.first_line_indent = Cm(-1.25)
    para.paragraph_format.line_spacing = 1
    para.paragraph_format.space_before = Pt(0)
    para.paragraph_format.space_after = Pt(3)
    para.paragraph_format.tab_stops.add_tab_stop(Cm(1.25))
    for run in para.runs:
        set_run_font(run)

doc.save(str(path))
print(path)
