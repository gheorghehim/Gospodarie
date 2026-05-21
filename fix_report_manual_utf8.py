from pathlib import Path
from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_COLOR_INDEX
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.shared import Pt, Cm
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

src = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final.docx')
out = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_3_2_testare_manuala_diacritice.docx')
doc = Document(src)

anchor = None
for p in doc.paragraphs:
    if p.text.strip().startswith('4 DOCUMENTAREA'):
        anchor = p
        break
if anchor is None:
    raise RuntimeError('Nu a fost găsit capitolul 4 pentru inserare.')

def apply_run_font(run, size=12, bold=None, font='Times New Roman'):
    run.font.name = font
    run._element.rPr.rFonts.set(qn('w:eastAsia'), font)
    run.font.size = Pt(size)
    if bold is not None:
        run.bold = bold

def format_paragraph(paragraph, first_line=True, spacing=1.5, justify=True):
    paragraph.paragraph_format.line_spacing = spacing
    paragraph.paragraph_format.space_after = Pt(6)
    paragraph.paragraph_format.first_line_indent = Cm(1.25) if first_line else None
    if justify:
        paragraph.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    for run in paragraph.runs:
        apply_run_font(run)

def insert_p(text='', style=None, first_line=True):
    p = anchor.insert_paragraph_before(text)
    if style:
        p.style = style
    format_paragraph(p, first_line=first_line)
    return p

def insert_heading(text):
    p = anchor.insert_paragraph_before(text)
    p.style = 'Heading 2'
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_after = Pt(6)
    for run in p.runs:
        apply_run_font(run, size=12, bold=True)
    return p

def placeholder(text, caption):
    p = anchor.insert_paragraph_before()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    r = p.add_run(text)
    apply_run_font(r, size=12, bold=True)
    r.font.highlight_color = WD_COLOR_INDEX.YELLOW

    cap = anchor.insert_paragraph_before(caption)
    cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
    cap.paragraph_format.first_line_indent = None
    cap.paragraph_format.line_spacing = 1.5
    cap.paragraph_format.space_after = Pt(8)
    for run in cap.runs:
        apply_run_font(run, size=12, bold=True)

def set_cell_shading(cell, fill):
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = tc_pr.find(qn('w:shd'))
    if shd is None:
        shd = OxmlElement('w:shd')
        tc_pr.append(shd)
    shd.set(qn('w:fill'), fill)

def set_cell(cell, text, bold=False, header=False):
    cell.text = text
    cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
    if header:
        set_cell_shading(cell, 'D9EAD3')
    for paragraph in cell.paragraphs:
        paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER if len(text) < 28 else WD_ALIGN_PARAGRAPH.LEFT
        paragraph.paragraph_format.line_spacing = 1
        paragraph.paragraph_format.space_after = Pt(0)
        for run in paragraph.runs:
            apply_run_font(run, size=10, bold=bold)

def insert_caption(text):
    p = anchor.insert_paragraph_before()
    p.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_after = Pt(4)
    r = p.add_run(text)
    apply_run_font(r, size=12, bold=True)

def insert_table(caption, headers, rows):
    insert_caption(caption)
    table = doc.add_table(rows=1, cols=len(headers))
    table.style = 'Table Grid'
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    for i, h in enumerate(headers):
        set_cell(table.rows[0].cells[i], h, bold=True, header=True)
    for row in rows:
        cells = table.add_row().cells
        for i, value in enumerate(row):
            set_cell(cells[i], value)
    anchor._p.addprevious(table._tbl)
    blank = anchor.insert_paragraph_before('')
    blank.paragraph_format.space_after = Pt(6)
    return table

insert_p('În cadrul etapei de testare a fost verificată funcționarea modulelor principale ale aplicației AgriManager. Scopul testării constă în confirmarea faptului că sistemul reacționează corect la acțiunile utilizatorului, validează datele introduse, afișează mesaje clare și execută operațiile asupra bazei de date fără erori.')
insert_p('Pentru aplicația realizată a fost aleasă testarea manuală, deoarece aceasta permite verificarea directă a fiecărui buton și a fiecărui formular din interfață. În timpul testării au fost urmărite acțiunea realizată, datele introduse, rezultatul așteptat, rezultatul primit și concluzia obținută după executarea scenariului.')

insert_heading('3.2.1 Testarea manuală a funcționalităților')
insert_p('Testarea manuală a fost realizată prin parcurgerea modulelor disponibile pentru rolul de administrator: autentificare, înregistrare, dashboard, animale, tratamente, producție, utilizatori și setări. Pentru fiecare modul au fost accesate butoanele principale și au fost completate formularele cu date de test. Conform datelor din tabelul 3.1, funcționalitățile verificate corespund cerințelor stabilite pentru aplicația desktop.')

manual_rows = [
    ('1', 'Autentificare', 'Username și parolă valide, apoi butonul Autentificare.', 'Se deschide dashboard-ul aplicației.', 'Dashboard-ul a fost afișat corect.', 'Admis'),
    ('2', 'Autentificare invalidă', 'Username corect și parolă greșită.', 'Accesul este refuzat și apare mesaj de eroare.', 'Mesajul de eroare a fost afișat.', 'Admis'),
    ('3', 'Înregistrare', 'Date complete pentru un cont nou.', 'Contul este salvat și poate fi utilizat la autentificare.', 'Contul a fost creat cu succes.', 'Admis'),
    ('4', 'Dashboard', 'Accesarea ferestrei principale după login.', 'Sunt afișate statisticile despre animale, tratamente și producție.', 'Datele au fost încărcate din baza de date.', 'Admis'),
    ('5', 'Dark/Light mode', 'Selectarea temei în Setări și apăsarea butonului Salvează.', 'Tema aleasă se aplică asupra interfeței.', 'Interfața și-a modificat culorile.', 'Admis'),
    ('6', 'Adăugare animal', 'Completarea formularului cu nume, specie, sex, dată, greutate și stare.', 'Animalul nou apare în tabel.', 'Înregistrarea a fost afișată în listă.', 'Admis'),
    ('7', 'Editare animal', 'Selectarea unui animal și modificarea greutății.', 'Datele animalului sunt actualizate.', 'Modificarea a fost salvată.', 'Admis'),
    ('8', 'Ștergere animal', 'Selectarea unui animal și apăsarea butonului Șterge.', 'Sistemul cere confirmare și șterge datele doar după accept.', 'Confirmarea a fost afișată.', 'Admis'),
    ('9', 'Căutare și filtrare', 'Introducerea unui criteriu de căutare.', 'Sunt afișate doar înregistrările potrivite.', 'Filtrarea a funcționat corect.', 'Admis'),
    ('10', 'Tratamente', 'Adăugarea unui tratament cu medicament, doză, dată și status.', 'Tratamentul este salvat în tabel.', 'Înregistrarea a fost creată.', 'Admis'),
    ('11', 'Producție', 'Introducerea cantității de lapte, carne sau ouă.', 'Datele de producție sunt salvate.', 'Datele au fost înregistrate.', 'Admis'),
    ('12', 'Utilizatori', 'Adăugarea unui utilizator cu rol selectat.', 'Utilizatorul apare în listă și are acces conform rolului.', 'Rolul a fost aplicat.', 'Admis'),
    ('13', 'Ieșire', 'Apăsarea butonului Ieșire și confirmarea acțiunii.', 'Aplicația revine la fereastra de autentificare.', 'Deconectarea a funcționat.', 'Admis'),
]
insert_table('Tabelul 3.1 - Testarea manuală a funcționalităților aplicației', ['Nr.', 'Funcționalitate', 'Date / acțiune', 'Rezultat așteptat', 'Rezultat primit', 'Concluzie'], manual_rows)

insert_heading('3.2.2 Capturi de ecran pentru testarea manuală')
insert_p('Pentru demonstrarea rezultatelor testării manuale se vor atașa capturi de ecran realizate direct din aplicație. Fiecare captură trebuie plasată după descrierea scenariului testat și trebuie să conțină denumirea figurii, după modelul utilizat în capitolele anterioare.')

figures = [
    ('[Loc pentru captura de ecran: autentificare cu date valide]', 'Figura 3.1 - Testarea autentificării cu date valide'),
    ('[Loc pentru captura de ecran: mesaj de eroare la autentificare invalidă]', 'Figura 3.2 - Mesaj afișat la introducerea datelor incorecte'),
    ('[Loc pentru captura de ecran: dashboard-ul după autentificare]', 'Figura 3.3 - Afișarea dashboard-ului aplicației AgriManager'),
    ('[Loc pentru captura de ecran: formularul Setări cu opțiunea de temă]', 'Figura 3.4 - Modulul de schimbare a temei aplicației'),
    ('[Loc pentru captura de ecran: interfața după aplicarea temei dark]', 'Figura 3.5 - Interfața aplicației în modul dark'),
    ('[Loc pentru captura de ecran: formularul de adăugare animal completat]', 'Figura 3.6 - Testarea formularului de adăugare a animalului'),
    ('[Loc pentru captura de ecran: lista animalelor după salvare]', 'Figura 3.7 - Afișarea animalului adăugat în tabel'),
    ('[Loc pentru captura de ecran: confirmarea ștergerii unei înregistrări]', 'Figura 3.8 - Mesaj de confirmare pentru ștergerea datelor'),
    ('[Loc pentru captura de ecran: rezultatul căutării/filtrării]', 'Figura 3.9 - Testarea funcției de căutare și filtrare'),
    ('[Loc pentru captura de ecran: modulul Tratamente cu date introduse]', 'Figura 3.10 - Testarea adăugării unui tratament'),
    ('[Loc pentru captura de ecran: modulul Producție cu date introduse]', 'Figura 3.11 - Testarea înregistrării producției'),
    ('[Loc pentru captura de ecran: modulul Utilizatori]', 'Figura 3.12 - Testarea gestionării utilizatorilor'),
    ('[Loc pentru captura de ecran: confirmarea ieșirii din aplicație]', 'Figura 3.13 - Testarea funcției de deconectare'),
]
for text, caption in figures:
    placeholder(text, caption)

insert_heading('3.2.3 Secvențe de cod utilizate în testare')
insert_p('Pentru justificarea funcționalităților testate se pot include secvențe reprezentative din codul sursă. Acestea trebuie să fie scurte și să evidențieze logica butoanelor sau validările importante. Secvențele de cod pot fi atașate sub formă de capturi sau pot fi redactate cu font Courier New, conform regulilor de redactare.')

code_placeholders = [
    ('[Loc pentru secvența de cod: btnLogin_Click din LoginForm.cs]', 'Figura 3.14 - Secvența de cod pentru autentificarea utilizatorului'),
    ('[Loc pentru secvența de cod: validarea datelor la înregistrare]', 'Figura 3.15 - Secvența de cod pentru validarea formularului de înregistrare'),
    ('[Loc pentru secvența de cod: adăugarea unui animal în baza de date]', 'Figura 3.16 - Secvența de cod pentru adăugarea unui animal'),
    ('[Loc pentru secvența de cod: confirmarea ștergerii datelor]', 'Figura 3.17 - Secvența de cod pentru confirmarea acțiunii de ștergere'),
    ('[Loc pentru secvența de cod: schimbarea temei dark/light]', 'Figura 3.18 - Secvența de cod pentru aplicarea temei aplicației'),
]
for text, caption in code_placeholders:
    placeholder(text, caption)

insert_heading('3.2.4 Concluzii privind testarea')
insert_p('În urma testării manuale s-a constatat că funcționalitățile principale ale aplicației AgriManager lucrează conform cerințelor stabilite. Sistemul permite autentificarea utilizatorilor, gestionarea animalelor, înregistrarea tratamentelor și a producției, administrarea utilizatorilor, căutarea datelor și schimbarea temei aplicației. Mesajele de eroare și de confirmare contribuie la utilizarea sigură a aplicației, iar rezultatele primite în timpul testării au corespuns rezultatelor așteptate.')

doc.save(out)
print(out)
