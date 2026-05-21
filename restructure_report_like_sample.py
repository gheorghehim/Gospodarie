from pathlib import Path
from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_COLOR_INDEX
from docx.shared import Pt, Cm
from docx.oxml import OxmlElement
from docx.oxml.ns import qn

src = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final.docx')
out = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_structura_ca_modelul.docx')
doc = Document(src)

# Remove old chapter 3 and chapter 4 content, keeping conclusions and the following sections.
body = doc._body._element
paragraphs = doc.paragraphs
start_p = None
end_p = None
for p in paragraphs:
    text = p.text.strip()
    if start_p is None and text.startswith('3  REALIZAREA SISTEMULUI'):
        start_p = p._p
    if text == 'CONCLUZII':
        end_p = p._p
        break
if start_p is None or end_p is None:
    raise RuntimeError('Nu a fost găsită zona capitolelor 3-4 pentru înlocuire.')
children = list(body)
start_idx = children.index(start_p)
end_idx = children.index(end_p)
for child in children[start_idx:end_idx]:
    body.remove(child)

# Refresh anchor after deletion.
anchor = None
for p in doc.paragraphs:
    if p.text.strip() == 'CONCLUZII':
        anchor = p
        break
if anchor is None:
    raise RuntimeError('Nu a fost găsit capitolul CONCLUZII după înlocuire.')

def set_font(run, size=12, bold=None, font='Times New Roman'):
    run.font.name = font
    run._element.rPr.rFonts.set(qn('w:eastAsia'), font)
    run.font.size = Pt(size)
    if bold is not None:
        run.bold = bold

def fmt_p(p, first=True, justify=True, spacing=1.5):
    p.paragraph_format.line_spacing = spacing
    p.paragraph_format.space_after = Pt(6)
    p.paragraph_format.first_line_indent = Cm(1.25) if first else None
    if justify:
        p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    for r in p.runs:
        set_font(r)

def add_p(text='', first=True):
    p = anchor.insert_paragraph_before(text)
    fmt_p(p, first=first)
    return p

def add_heading(text, level=1):
    p = anchor.insert_paragraph_before(text)
    p.style = 'Heading 1' if level == 1 else 'Heading 2'
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_after = Pt(6)
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    for r in p.runs:
        set_font(r, size=12, bold=True)
    return p

def add_subtitle(text):
    p = anchor.insert_paragraph_before(text)
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_after = Pt(6)
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    r = p.add_run(text)
    set_font(r, size=12, bold=True)
    return p

def add_placeholder(text, caption, code=False):
    p = anchor.insert_paragraph_before()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.first_line_indent = None
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after = Pt(3)
    r = p.add_run(text)
    set_font(r, size=11 if code else 12, bold=True, font='Courier New' if code else 'Times New Roman')
    r.font.highlight_color = WD_COLOR_INDEX.YELLOW

    c = anchor.insert_paragraph_before(caption)
    c.alignment = WD_ALIGN_PARAGRAPH.CENTER
    c.paragraph_format.first_line_indent = None
    c.paragraph_format.line_spacing = 1.5
    c.paragraph_format.space_after = Pt(8)
    cr = c.add_run(caption)
    set_font(cr, size=12, bold=True)

def add_code_placeholder(label, caption):
    add_placeholder('[Loc pentru secvența de cod: ' + label + ']', caption, code=True)

def add_screen_placeholder(label, caption):
    add_placeholder('[Loc pentru captura de ecran: ' + label + ']', caption, code=False)

# Chapter 3
add_heading('3  REALIZAREA SISTEMULUI')
add_p('Realizarea sistemului reprezintă etapa centrală a procesului de dezvoltare software, în cadrul căreia cerințele și modelele proiectate anterior sunt transformate într-o aplicație funcțională. În această etapă au fost implementate modulele principale ale aplicației AgriManager, interfața grafică, conexiunea cu baza de date și operațiile necesare pentru administrarea unei gospodării cu animale.')
add_p('Aplicația a fost realizată în limbajul de programare C#, utilizând tehnologia Windows Forms pentru construirea interfeței desktop și sistemul de gestiune a bazelor de date MySQL pentru stocarea informațiilor. Structura proiectului urmărește separarea responsabilităților, astfel încât formularele, clasele de date, conexiunea la baza de date și funcțiile auxiliare să fie organizate în foldere distincte.')
add_p('Procesul de implementare a fost structurat pe module funcționale: conectarea la baza de date, autentificarea și înregistrarea utilizatorilor, gestionarea rolurilor, dashboard-ul administratorului, administrarea animalelor, tratamentelor, producției, utilizatorilor, setările aplicației și schimbarea temei vizuale dark/light.')

add_heading('3.1 Descrierea la nivel de cod pe module')
add_p('Codul sursă al aplicației AgriManager este organizat în mai multe foldere principale. Folderul Data conține clasele responsabile de conexiunea la baza de date și serviciile de acces la date. Folderul Models include clasele care descriu entitățile principale ale sistemului, precum Animal, Productie, Tratament și Utilizator. Folderul Forms conține ferestrele Windows Forms ale aplicației, iar folderul Helpers este utilizat pentru funcții auxiliare, inclusiv gestionarea temei aplicației.')
add_screen_placeholder('structura proiectului AgriManager în Visual Studio', 'Figura 3.1 – Structura proiectului AgriManager')
add_p('Baza de date a aplicației este construită în jurul entităților utilizatori, animale, tratamente, producție, anunțuri și setări. Datele sunt legate de utilizator și de gospodăria acestuia, astfel încât fiecare rol să poată vizualiza și gestiona informațiile permise în cadrul sistemului.')
add_screen_placeholder('structura bazei de date gospodarie_animale', 'Figura 3.2 – Structura bazei de date a aplicației')

add_subtitle('Modulul de conexiune la baza de date')
add_p('Modulul de conexiune la baza de date este implementat prin clasa DatabaseConnection. Aceasta conține șirul de conexiune către serverul MySQL local și metoda GetConnection(), care returnează o instanță MySqlConnection utilizată de formularele aplicației. Prin centralizarea conexiunii într-o singură clasă, codul devine mai ușor de întreținut și modificat.')
add_code_placeholder('clasa DatabaseConnection și metoda GetConnection()', 'Figura 3.3 – Secvența de cod pentru conexiunea la baza de date')

add_subtitle('Modulul de înregistrare')
add_p('Fereastra de înregistrare permite crearea unui cont nou în sistem. Utilizatorul completează numele, username-ul, emailul, parola, confirmarea parolei, rolul și numele fermei. Înainte de salvare, aplicația verifică dacă toate câmpurile obligatorii sunt completate, dacă parolele coincid și dacă datele pot fi introduse în baza de date fără conflicte.')
add_screen_placeholder('formularul de înregistrare completat cu date de test', 'Figura 3.4 – Pagina de înregistrare a utilizatorului')
add_code_placeholder('validarea datelor în RegisterForm.cs', 'Figura 3.5 – Secvența de cod pentru validarea formularului de înregistrare')

add_subtitle('Modulul de autentificare')
add_p('Modulul de autentificare verifică datele introduse de utilizator și permite accesul în aplicație doar dacă username-ul și parola corespund unui cont activ din baza de date. În cazul autentificării reușite, aplicația deschide fereastra principală și transmite ID-ul utilizatorului, numele complet, rolul și numele fermei către MainForm.')
add_screen_placeholder('formularul de autentificare al aplicației', 'Figura 3.6 – Pagina de autentificare')
add_code_placeholder('metoda btnLogin_Click din LoginForm.cs', 'Figura 3.7 – Secvența de cod pentru autentificarea utilizatorului')

add_subtitle('Modulul principal și gestionarea rolurilor')
add_p('Fereastra principală a aplicației este reprezentată de MainForm. Aceasta conține meniul lateral de navigare, panoul de statistici și accesul către modulele Animale, Tratamente, Producție, Utilizatori și Setări. În funcție de rolul utilizatorului autentificat, anumite butoane pot fi ascunse, astfel încât fiecare categorie de utilizatori să acceseze doar funcționalitățile permise.')
add_screen_placeholder('fereastra principală pentru administrator', 'Figura 3.8 – Dashboard-ul administratorului')
add_screen_placeholder('fereastra principală pentru rol cu acces restricționat', 'Figura 3.9 – Aplicarea restricțiilor în funcție de rol')
add_code_placeholder('condițiile de afișare a modulelor în funcție de rol', 'Figura 3.10 – Secvența de cod pentru gestionarea rolurilor')

add_subtitle('Modulul Dashboard')
add_p('Dashboard-ul afișează statistici generale despre gospodărie: numărul total de animale, numărul tratamentelor active și producția înregistrată pentru ziua curentă. Valorile sunt calculate prin interogări SQL executate la încărcarea ferestrei principale, iar rezultatele sunt afișate în carduri vizuale ușor de citit.')
add_screen_placeholder('cardurile statistice din dashboard', 'Figura 3.11 – Cardurile statistice ale aplicației')
add_code_placeholder('metoda IncarcaStatistici din MainForm.cs', 'Figura 3.12 – Secvența de cod pentru încărcarea statisticilor')

add_subtitle('Modulul de gestionare a animalelor')
add_p('Modulul Animale permite afișarea, adăugarea, editarea, ștergerea și căutarea animalelor din gospodărie. Lista animalelor este afișată într-un DataGridView, iar operațiile sunt realizate prin butoanele Adaugă, Editează și Șterge. Pentru prevenirea ștergerilor accidentale, aplicația afișează un dialog de confirmare înainte de eliminarea unei înregistrări.')
add_screen_placeholder('lista animalelor din aplicație', 'Figura 3.13 – Fereastra de gestionare a animalelor')
add_screen_placeholder('formularul de adăugare a unui animal', 'Figura 3.14 – Formularul de adăugare a animalului')
add_screen_placeholder('formularul de editare a unui animal', 'Figura 3.15 – Formularul de editare a animalului')
add_screen_placeholder('dialogul de confirmare la ștergerea unui animal', 'Figura 3.16 – Confirmarea ștergerii unui animal')
add_code_placeholder('adăugarea și actualizarea animalelor în AdaugaAnimalForm.cs', 'Figura 3.17 – Secvența de cod pentru salvarea datelor despre animale')
add_code_placeholder('ștergerea animalului selectat în AnimaleForm.cs', 'Figura 3.18 – Secvența de cod pentru ștergerea unei înregistrări')

add_subtitle('Modulul de căutare și filtrare')
add_p('Funcția de căutare permite filtrarea rapidă a animalelor după nume. La modificarea textului din câmpul de căutare, aplicația transmite criteriul către metoda de încărcare a datelor și actualizează automat tabelul cu înregistrările corespunzătoare.')
add_screen_placeholder('rezultatul filtrării animalelor după nume', 'Figura 3.19 – Testarea funcției de căutare și filtrare')
add_code_placeholder('metoda txtCautare_TextChanged și filtrarea după nume', 'Figura 3.20 – Secvența de cod pentru căutarea animalelor')

add_subtitle('Modulul de tratamente')
add_p('Modulul Tratamente permite evidența tratamentelor medicale, vaccinărilor și intervențiilor aplicate animalelor. Utilizatorul poate adăuga un tratament nou, poate edita o înregistrare existentă sau o poate șterge după confirmare. Datele sunt legate de animalul selectat și de utilizatorul care efectuează operația.')
add_screen_placeholder('fereastra de gestionare a tratamentelor', 'Figura 3.21 – Fereastra de gestionare a tratamentelor')
add_screen_placeholder('formularul de adăugare a tratamentului', 'Figura 3.22 – Formularul de adăugare a tratamentului')
add_code_placeholder('inserarea tratamentului în baza de date', 'Figura 3.23 – Secvența de cod pentru adăugarea unui tratament')

add_subtitle('Modulul de producție')
add_p('Modulul Producție este destinat înregistrării producției obținute de la animale, precum lapte, carne sau ouă. Formularul permite selectarea animalului, tipului de producție, cantității, datei și observațiilor. Aceste date sunt salvate în baza de date și pot fi consultate ulterior din tabelul modulului.')
add_screen_placeholder('fereastra de producție', 'Figura 3.24 – Fereastra de gestionare a producției')
add_screen_placeholder('formularul de înregistrare a producției', 'Figura 3.25 – Formularul de înregistrare a producției')
add_code_placeholder('salvarea producției în ProductieForm.cs', 'Figura 3.26 – Secvența de cod pentru înregistrarea producției')

add_subtitle('Modulul de gestionare a utilizatorilor')
add_p('Modulul Utilizatori este disponibil administratorului și permite administrarea membrilor care au acces la aplicație. Prin acest modul pot fi adăugați utilizatori noi, pot fi modificate datele existente și pot fi eliminate conturi care nu mai sunt necesare. Rolurile utilizatorilor stabilesc nivelul de acces în aplicație.')
add_screen_placeholder('lista utilizatorilor înregistrați', 'Figura 3.27 – Fereastra de gestionare a utilizatorilor')
add_screen_placeholder('formularul de adăugare sau editare a utilizatorului', 'Figura 3.28 – Formularul de gestionare a utilizatorului')
add_code_placeholder('adăugarea utilizatorului în UtilizatoriForm.cs', 'Figura 3.29 – Secvența de cod pentru administrarea utilizatorilor')

add_subtitle('Modulul Setări și tema dark/light')
add_p('Modulul Setări permite modificarea informațiilor despre fermă, schimbarea parolei și selectarea temei vizuale a aplicației. Tema aleasă este salvată în baza de date pentru utilizatorul curent și este aplicată asupra formularului principal și a ferestrelor deschise. Astfel, aplicația poate fi utilizată atât în modul luminos, cât și în modul întunecat.')
add_screen_placeholder('formularul Setări cu opțiunea de schimbare a temei', 'Figura 3.30 – Modulul de schimbare a temei aplicației')
add_screen_placeholder('aplicația în modul întunecat', 'Figura 3.31 – Interfața aplicației în modul dark')
add_screen_placeholder('aplicația în modul luminos', 'Figura 3.32 – Interfața aplicației în modul light')
add_code_placeholder('clasa ThemeManager și salvarea temei în SetariForm.cs', 'Figura 3.33 – Secvența de cod pentru aplicarea temei dark/light')

# Chapter 3.2 manual testing, narrative structure like sample
add_heading('3.2 Testarea sistemului')
add_p('Testarea software reprezintă procesul prin care se verifică dacă aplicația implementată funcționează conform cerințelor stabilite. Această etapă este importantă deoarece permite identificarea erorilor de interfață, a problemelor de validare și a situațiilor în care datele nu sunt salvate sau afișate corect.')
add_p('În cadrul prezentului proiect a fost aplicată testarea manuală. Alegerea acestei metode este potrivită pentru o aplicație desktop Windows Forms, deoarece funcționalitățile principale sunt accesate prin butoane, formulare, tabele și mesaje de confirmare. Testarea manuală permite verificarea comportamentului real al aplicației din perspectiva utilizatorului.')
add_p('Fiecare caz de test a fost realizat prin accesarea unei funcționalități, introducerea unor date de test, compararea rezultatului primit cu rezultatul așteptat și formularea unei concluzii. Testarea a acoperit modulele de autentificare, înregistrare, dashboard, animale, tratamente, producție, utilizatori, căutare, schimbarea temei și deconectare.')

add_p('Pentru verificarea autentificării, au fost introduse date valide ale unui utilizator existent. La apăsarea butonului Autentificare, aplicația a verificat datele în baza de date și a deschis fereastra principală, afișând numele utilizatorului și rolul acestuia. Rezultatul primit corespunde rezultatului așteptat.')
add_screen_placeholder('autentificarea cu date valide', 'Figura 3.34 – Testarea autentificării cu date valide')
add_p('S-a verificat și scenariul autentificării cu parolă greșită. Aplicația a afișat mesajul de eroare și nu a permis accesul în sistem, confirmând funcționarea mecanismului de validare a credențialelor.')
add_screen_placeholder('mesajul afișat la autentificare invalidă', 'Figura 3.35 – Validarea datelor incorecte la autentificare')

add_p('Pentru testarea înregistrării, formularul a fost completat cu date valide: nume complet, username, email, parolă, confirmarea parolei, rol și numele fermei. După apăsarea butonului de înregistrare, contul a fost creat și salvat în baza de date.')
add_screen_placeholder('formularul de înregistrare completat', 'Figura 3.36 – Testarea înregistrării unui utilizator')
add_p('La apăsarea butonului de înregistrare fără completarea câmpurilor obligatorii, aplicația a afișat mesajul de avertizare corespunzător și nu a salvat date incomplete în baza de date.')
add_screen_placeholder('validarea câmpurilor obligatorii la înregistrare', 'Figura 3.37 – Validarea câmpurilor obligatorii')

add_p('Dashboard-ul a fost testat imediat după autentificare. Cardurile statistice au afișat numărul de animale, tratamente active și producția zilei curente. Datele afișate provin din interogări SQL executate asupra bazei de date.')
add_screen_placeholder('dashboard-ul cu statistici încărcate', 'Figura 3.38 – Testarea dashboard-ului aplicației')

add_p('Modulul Animale a fost testat prin adăugarea unui animal nou. Formularul a fost completat cu nume, specie, sex, data nașterii, greutate și starea de sănătate. După salvare, animalul a apărut în tabelul principal, ceea ce confirmă executarea corectă a operației INSERT.')
add_screen_placeholder('formularul de adăugare animal completat', 'Figura 3.39 – Testarea adăugării unui animal')
add_screen_placeholder('animalul afișat în tabel după salvare', 'Figura 3.40 – Afișarea animalului adăugat')
add_p('Pentru editare, a fost selectat un animal existent și a fost modificată greutatea acestuia. După salvare, tabelul a fost reîncărcat și a afișat valoarea actualizată, confirmând funcționarea operației UPDATE.')
add_screen_placeholder('formularul de editare animal cu date actualizate', 'Figura 3.41 – Testarea editării unui animal')
add_p('Pentru ștergere, a fost selectată o înregistrare din tabel și a fost apăsat butonul Șterge. Aplicația a afișat un dialog de confirmare, iar ștergerea s-a realizat numai după acceptarea explicită a acțiunii.')
add_screen_placeholder('dialogul de confirmare la ștergere', 'Figura 3.42 – Confirmarea ștergerii unei înregistrări')

add_p('Funcția de căutare a fost verificată prin introducerea unui nume în câmpul de filtrare. Lista animalelor s-a actualizat automat și a afișat doar înregistrările care corespund criteriului introdus.')
add_screen_placeholder('rezultatul căutării după nume', 'Figura 3.43 – Testarea căutării și filtrării datelor')

add_p('Modulul Tratamente a fost testat prin adăugarea unei înregistrări medicale pentru un animal existent. Au fost completate denumirea tratamentului, medicamentul, doza, data și statusul. După salvare, tratamentul a fost afișat în tabel.')
add_screen_placeholder('formularul de adăugare tratament completat', 'Figura 3.44 – Testarea adăugării unui tratament')
add_screen_placeholder('tratamentul afișat în tabel', 'Figura 3.45 – Afișarea tratamentului adăugat')

add_p('Modulul Producție a fost testat prin înregistrarea unei cantități de producție pentru un animal. Datele introduse au fost salvate în baza de date și au fost afișate ulterior în tabelul modulului. Acest test confirmă funcționarea evidenței producției zilnice.')
add_screen_placeholder('formularul de înregistrare a producției completat', 'Figura 3.46 – Testarea înregistrării producției')
add_screen_placeholder('producția afișată în tabel', 'Figura 3.47 – Afișarea producției înregistrate')

add_p('Modulul Utilizatori a fost testat prin adăugarea unui cont nou cu rol selectat. După salvare, contul a apărut în lista utilizatorilor, iar accesul acestuia este controlat de rolul atribuit.')
add_screen_placeholder('formularul de adăugare utilizator', 'Figura 3.48 – Testarea adăugării unui utilizator')
add_screen_placeholder('utilizatorul afișat în tabel', 'Figura 3.49 – Afișarea utilizatorului adăugat')

add_p('Schimbarea temei aplicației a fost testată din formularul Setări. După selectarea temei dark și apăsarea butonului Salvează, culorile interfeței s-au modificat imediat. La selectarea temei light, aplicația a revenit la paleta luminoasă.')
add_screen_placeholder('selectarea temei dark în Setări', 'Figura 3.50 – Testarea selectării temei dark')
add_screen_placeholder('interfața după aplicarea temei dark', 'Figura 3.51 – Rezultatul aplicării temei dark')
add_screen_placeholder('interfața după revenirea la tema light', 'Figura 3.52 – Rezultatul aplicării temei light')

add_p('La final, a fost testată funcția de deconectare. După apăsarea butonului Ieșire, aplicația a afișat un mesaj de confirmare, iar după acceptare utilizatorul a fost redirecționat către fereastra de autentificare.')
add_screen_placeholder('mesajul de confirmare la ieșirea din aplicație', 'Figura 3.53 – Testarea funcției de deconectare')

add_p('În urma testării manuale, funcționalitățile verificate au produs rezultatele așteptate. Aplicația permite gestionarea datelor principale ale gospodăriei, afișează mesaje clare la acțiunile importante și previne operațiile incomplete sau accidentale prin validări și confirmări.')

# Chapter 4
add_heading('4 DOCUMENTAREA PRODUSULUI REALIZAT')
add_p('Aplicația AgriManager este un program desktop destinat gestionării unei gospodării cu animale. Scopul său principal este de a centraliza informațiile despre animale, tratamente, producție și utilizatori într-un sistem simplu, accesibil și ușor de utilizat.')
add_p('Pentru funcționarea corectă a aplicației este necesar un calculator cu sistem de operare Windows 10 sau Windows 11, Microsoft .NET Framework 4.8 și MySQL Server instalat local. De asemenea, este necesară configurarea bazei de date gospodarie_animale, deoarece aplicația citește și salvează informațiile prin conexiunea MySQL definită în cod.')
add_p('La prima deschidere, utilizatorul este întâmpinat de fereastra de autentificare. Dacă nu există încă un cont, acesta poate accesa formularul de înregistrare, unde completează datele personale, username-ul, parola, rolul și numele fermei. După crearea contului, utilizatorul se poate autentifica și poate accesa modulele disponibile rolului său.')
add_p('Administratorul are acces la toate modulele aplicației. Acesta poate consulta dashboard-ul, poate gestiona animalele, tratamentele, producția, utilizatorii și setările aplicației. Rolurile cu acces limitat pot vizualiza sau modifica doar modulele necesare activității lor, ceea ce contribuie la protejarea datelor.')
add_p('Modulul Animale permite adăugarea, editarea, ștergerea și căutarea animalelor din gospodărie. Pentru fiecare animal se pot înregistra date precum numele, specia, sexul, data nașterii, greutatea și starea de sănătate. Modulul Tratamente permite evidența intervențiilor medicale, iar modulul Producție permite înregistrarea cantităților obținute zilnic.')
add_p('Modulul Utilizatori permite administratorului să gestioneze conturile din sistem, iar modulul Setări permite modificarea numelui fermei, schimbarea parolei și alegerea temei vizuale. Tema dark/light poate fi schimbată în funcție de preferința utilizatorului și este aplicată asupra interfeței aplicației.')
add_p('În cazul apariției unor erori, utilizatorul trebuie să verifice dacă serverul MySQL este pornit, dacă baza de date există și dacă datele introduse în formulare sunt complete. Aplicația afișează mesaje de avertizare sau eroare pentru situațiile frecvente, cum ar fi câmpuri necompletate, parolă greșită, lipsa unei selecții în tabel sau confirmarea unei acțiuni de ștergere.')

doc.save(out)
print(out)
