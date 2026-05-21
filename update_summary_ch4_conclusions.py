from pathlib import Path
from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Pt, Cm
from docx.oxml.ns import qn

src = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_fara_text_locuri.docx')
out = Path(r'C:\Users\user\OneDrive\Desktop\zapasca\Raport_final_completat_rezumat_cap4_concluzii.docx')
doc = Document(str(src))
body = doc._body._element

summary_paragraphs = [
    'Lucrarea de față, intitulată „Gestionarea unei întreprinderi agricole”, se înscrie în domeniul dezvoltării software aplicate, mai precis în categoria sistemelor informatice desktop destinate administrării datelor din cadrul unei gospodării cu animale. Aplicația AgriManager a fost realizată cu scopul de a înlocui evidența tradițională, realizată pe hârtie sau în fișiere dispersate, cu un sistem centralizat, mai sigur și mai ușor de utilizat. Raportul stagiului de practică prezintă procesul de analiză, proiectare, implementare, testare și documentare a produsului software realizat.',
    'Primul capitol, „Analiza domeniului de studiu”, prezintă contextul general al temei și importanța informatizării activităților dintr-o gospodărie agricolă. În cadrul acestui capitol este argumentată necesitatea unei aplicații care să permită evidența animalelor, monitorizarea tratamentelor, înregistrarea producției și gestionarea utilizatorilor. De asemenea, sunt analizate soluții similare existente, precum farmOS, LivestockCity și Agrimaster, fiind evidențiate avantajele și limitele acestora în raport cu necesitățile unei gospodării mici sau mijlocii din Republica Moldova.',
    'Al doilea capitol, „Modelarea sistemului informatic”, descrie proiectarea aplicației înainte de etapa de implementare. Pentru modelarea sistemului a fost utilizat limbajul UML, iar diagramele au fost realizate cu ajutorul instrumentului draw.io. Sunt prezentate diagrama cazurilor de utilizare, diagrama de activitate, diagrama de clase și diagrama de secvență, fiecare contribuind la înțelegerea modului în care utilizatorii interacționează cu aplicația și a modului în care datele sunt prelucrate în interiorul sistemului.',
    'Al treilea capitol, „Realizarea sistemului”, reprezintă partea practică principală a lucrării. În acest capitol este descrisă implementarea aplicației în limbajul C#, utilizând tehnologia Windows Forms pentru interfața grafică și sistemul MySQL pentru stocarea datelor. Sunt analizate modulele principale ale aplicației: conexiunea la baza de date, înregistrarea și autentificarea utilizatorilor, dashboard-ul, gestionarea animalelor, tratamentelor, producției, utilizatorilor, setările aplicației și schimbarea temei dark/light. Capitolul include și etapa de testare manuală, prin care au fost verificate funcționalitățile implementate.',
    'Al patrulea capitol, „Documentarea produsului realizat”, are rolul de manual de utilizare al aplicației AgriManager. Acesta descrie cerințele minime de sistem, procesul de pregătire a mediului de lucru, modul de autentificare și utilizare a modulelor principale, precum și recomandări pentru gestionarea situațiilor de eroare. Prin structura sa, raportul demonstrează parcurgerea etapelor esențiale ale dezvoltării unei aplicații desktop funcționale, adaptate unui domeniu concret de activitate.',
]

chapter4_paragraphs = [
    'Aplicația AgriManager este un program desktop destinat gestionării unei gospodării cu animale. Scopul său principal este de a centraliza informațiile despre animale, tratamente, producție și utilizatori într-un sistem simplu, accesibil și ușor de utilizat. Prin intermediul acestei aplicații, activitățile de evidență pot fi realizate mai rapid, iar datele pot fi consultate într-un mod organizat.',
    'Produsul realizat se adresează în special administratorilor de gospodării, îngrijitorilor și persoanelor responsabile de evidența animalelor. Interfața a fost concepută astfel încât utilizatorul să poată accesa rapid modulele necesare, fără parcurgerea unor pași complicați. Meniul lateral, cardurile statistice și formularele de introducere a datelor contribuie la o utilizare intuitivă a sistemului.',
    'Pentru funcționarea corectă a aplicației este necesar un calculator cu sistem de operare Windows 10 sau Windows 11, Microsoft .NET Framework 4.8[8] și MySQL Server[7] instalat local. De asemenea, este necesară configurarea bazei de date gospodarie_animale, deoarece aplicația citește și salvează informațiile prin conexiunea MySQL definită în codul sursă.',
    'Înainte de lansarea aplicației, serverul MySQL trebuie pornit, iar baza de date trebuie să conțină tabelele utilizate de sistem. În cazul în care conexiunea la baza de date nu este disponibilă, aplicația nu poate încărca utilizatorii, animalele, tratamentele sau producția. Din acest motiv, verificarea conexiunii reprezintă un pas important înainte de utilizarea aplicației.',
    'La prima deschidere, utilizatorul este întâmpinat de fereastra de autentificare. Dacă nu există încă un cont, acesta poate accesa formularul de înregistrare, unde completează datele personale, username-ul, parola, rolul și numele fermei. După crearea contului, datele sunt salvate în baza de date și pot fi utilizate ulterior pentru autentificare.',
    'Procesul de autentificare presupune introducerea username-ului și a parolei. Aplicația verifică existența acestor date în tabela utilizatorilor și permite accesul doar în cazul în care contul este valid. În cazul introducerii unor date greșite, sistemul afișează un mesaj de eroare, iar utilizatorul rămâne în fereastra de autentificare.',
    'După autentificare, utilizatorul este direcționat către fereastra principală. Aceasta conține un dashboard cu statistici generale despre gospodărie, precum numărul total de animale, numărul tratamentelor active și producția zilei curente. Aceste informații oferă o imagine rapidă asupra stării generale a gospodăriei.',
    'Meniul lateral permite accesul către modulele principale ale aplicației. Administratorul poate accesa toate modulele, în timp ce alte roluri pot avea anumite restricții. Gestionarea rolurilor este importantă deoarece nu toți utilizatorii trebuie să aibă aceleași drepturi asupra datelor. Astfel, aplicația protejează informațiile și limitează acțiunile care pot modifica datele importante.',
    'Modulul Animale permite adăugarea, editarea, ștergerea și căutarea animalelor din gospodărie. Pentru fiecare animal se pot înregistra informații precum numele, specia, sexul, data nașterii, greutatea și starea de sănătate. Datele sunt afișate într-un tabel, ceea ce permite consultarea rapidă a tuturor înregistrărilor existente.',
    'Pentru adăugarea unui animal, utilizatorul completează formularul corespunzător și apasă butonul de salvare. Dacă datele sunt introduse corect, înregistrarea este salvată în baza de date și apare în tabelul principal. În cazul editării, formularul se deschide cu datele existente, iar modificările sunt salvate după confirmarea utilizatorului.',
    'Ștergerea animalelor se realizează doar după selectarea unei înregistrări și confirmarea acțiunii. Acest mecanism previne eliminarea accidentală a datelor. În cazul în care utilizatorul încearcă să editeze sau să șteargă fără a selecta o înregistrare, aplicația afișează un mesaj de avertizare.',
    'Modulul Tratamente este destinat evidenței tratamentelor medicale, vaccinărilor și intervențiilor aplicate animalelor. Utilizatorul poate introduce denumirea tratamentului, medicamentul utilizat, doza, data și statusul. Aceste informații sunt utile pentru urmărirea stării de sănătate a animalelor și pentru organizarea activităților veterinare.',
    'Modulul Producție permite înregistrarea cantităților obținute de la animale, cum ar fi lapte, carne sau ouă. Utilizatorul selectează animalul, tipul producției, cantitatea, data și eventuale observații. Prin păstrarea acestor date, gospodăria poate urmări evoluția producției și poate analiza rezultatele obținute într-o anumită perioadă.',
    'Modulul Utilizatori este disponibil administratorului și permite gestionarea conturilor din sistem. Prin acest modul pot fi adăugați utilizatori noi, pot fi modificate datele existente și pot fi eliminate conturi care nu mai sunt necesare. Rolurile atribuite utilizatorilor determină nivelul de acces la modulele aplicației.',
    'Modulul Setări permite modificarea informațiilor despre fermă, schimbarea parolei și alegerea temei vizuale a aplicației. Tema dark/light poate fi schimbată în funcție de preferința utilizatorului. După salvarea temei, interfața își schimbă culorile, iar preferința este păstrată pentru utilizatorul curent.',
    'Funcția de căutare contribuie la găsirea rapidă a informațiilor. În modulul Animale, utilizatorul poate introduce numele animalului sau o parte din acesta, iar tabelul se actualizează automat. Această funcționalitate este utilă mai ales atunci când gospodăria conține un număr mare de înregistrări.',
    'Aplicația afișează mesaje de confirmare și avertizare pentru acțiunile importante. Aceste mesaje sunt folosite la autentificare, validarea formularelor, ștergerea datelor și modificarea informațiilor. Prin afișarea lor, utilizatorul este informat despre rezultatul acțiunilor efectuate și poate evita greșelile frecvente.',
    'La încheierea sesiunii de lucru, utilizatorul poate apăsa butonul Ieșire. Aplicația solicită confirmarea deconectării, apoi revine la fereastra de autentificare. Acest comportament este util în situațiile în care același calculator este utilizat de mai multe persoane.',
    'În cazul apariției unor erori, utilizatorul trebuie să verifice dacă serverul MySQL este pornit, dacă baza de date există și dacă datele introduse în formulare sunt complete. Cele mai frecvente probleme pot apărea din cauza conexiunii la baza de date, a parolei introduse greșit sau a încercării de a salva formulare incomplete.',
    'Documentarea produsului realizat permite utilizatorului să înțeleagă modul de instalare, configurare și utilizare a aplicației. Prin descrierea modulelor și a pașilor principali, capitolul oferă o imagine clară asupra modului în care aplicația AgriManager poate fi folosită în activitatea unei gospodării cu animale.',
]

conclusion_paragraphs = [
    'În urma realizării stagiului de practică a fost proiectată și implementată aplicația AgriManager, un sistem desktop destinat gestionării unei gospodării cu animale. Aplicația răspunde unei necesități reale, deoarece multe gospodării păstrează încă evidența animalelor, tratamentelor și producției prin metode manuale, mai greu de organizat și de verificat.',
    'Obiectivul principal al lucrării a fost automatizarea procesului de evidență a datelor dintr-o gospodărie agricolă. Acest obiectiv a fost realizat prin dezvoltarea unei aplicații care permite înregistrarea utilizatorilor, autentificarea acestora, gestionarea animalelor, tratamentelor, producției, utilizatorilor și setărilor aplicației.',
    'În etapa de analiză a domeniului au fost identificate problemele metodelor tradiționale de evidență și au fost analizate sisteme similare existente. Această etapă a permis formularea cerințelor aplicației și stabilirea funcționalităților necesare pentru un sistem adaptat unei gospodării mici sau mijlocii.',
    'În etapa de modelare au fost utilizate diagrame UML pentru reprezentarea comportamentului și structurii aplicației. Diagrama cazurilor de utilizare, diagrama de activitate, diagrama de clase și diagrama de secvență au contribuit la înțelegerea fluxurilor principale și la organizarea logică a sistemului înainte de implementare.',
    'Implementarea aplicației a fost realizată în limbajul C#, utilizând Windows Forms pentru interfața grafică și MySQL pentru stocarea datelor. Această combinație a permis dezvoltarea unui produs desktop funcțional, capabil să gestioneze datele principale ale unei gospodării și să ofere utilizatorului o interfață clară și accesibilă.',
    'Un element important al aplicației îl reprezintă gestionarea rolurilor. Prin diferențierea accesului pentru administrator, îngrijitor și veterinar, aplicația permite organizarea responsabilităților și protejarea datelor. Administratorul are acces complet, iar celelalte roluri pot fi limitate la funcționalitățile necesare activității lor.',
    'Testarea manuală a demonstrat că modulele principale funcționează conform cerințelor stabilite. Au fost verificate autentificarea, înregistrarea, dashboard-ul, operațiile de adăugare, editare și ștergere, căutarea datelor, schimbarea temei și deconectarea. Rezultatele obținute au corespuns rezultatelor așteptate, iar mesajele de avertizare și confirmare au contribuit la utilizarea sigură a aplicației.',
    'Aplicația realizată are avantajul de a centraliza datele într-un singur sistem și de a reduce riscul pierderii informațiilor. Prin afișarea datelor în tabele și prin folosirea formularelor de introducere, utilizatorul poate gestiona mai ușor activitățile zilnice ale gospodăriei.',
    'Totodată, aplicația poate fi extinsă în viitor prin adăugarea unor funcționalități suplimentare, cum ar fi rapoarte statistice detaliate, exportul datelor în mai multe formate, notificări pentru tratamente viitoare, copii de siguranță automate și o interfață web sau mobilă pentru acces de la distanță.',
    'În concluzie, lucrarea realizată demonstrează aplicarea cunoștințelor de programare, baze de date, modelare și testare software într-un proiect practic. Aplicația AgriManager reprezintă o soluție utilă pentru informatizarea evidenței unei gospodării cu animale și poate constitui o bază pentru dezvoltări ulterioare mai complexe.',
]


def set_run_font(run, size=12, bold=None, font='Times New Roman'):
    run.font.name = font
    run._element.rPr.rFonts.set(qn('w:eastAsia'), font)
    run.font.size = Pt(size)
    if bold is not None:
        run.bold = bold

def format_body_paragraph(p):
    p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p.paragraph_format.first_line_indent = Cm(1.25)
    p.paragraph_format.line_spacing = 1.5
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.space_after = Pt(6)
    for run in p.runs:
        set_run_font(run, size=12, bold=False)

def find_heading(text):
    for p in doc.paragraphs:
        if p.text.strip() == text:
            return p
    raise RuntimeError(f'Heading not found: {text}')

def clear_between(start_text, end_text):
    start = find_heading(start_text)._p
    end = find_heading(end_text)._p
    children = list(body)
    si = children.index(start)
    ei = children.index(end)
    for child in children[si + 1:ei]:
        body.remove(child)
    return find_heading(end_text)

def insert_before(anchor, paragraphs):
    for text in paragraphs:
        p = anchor.insert_paragraph_before(text)
        format_body_paragraph(p)

# Replace requested sections.
intro_anchor = clear_between('REZUMAT', 'INTRODUCERE')
insert_before(intro_anchor, summary_paragraphs)

concl_anchor = clear_between('4 DOCUMENTAREA PRODUSULUI REALIZAT', 'CONCLUZII')
insert_before(concl_anchor, chapter4_paragraphs)

bib_anchor = clear_between('CONCLUZII', 'BIBLIOGRAFIE')
insert_before(bib_anchor, conclusion_paragraphs)

# Keep heading formatting stable.
for p in doc.paragraphs:
    t = p.text.strip()
    if t in {'REZUMAT','INTRODUCERE','1 ANALIZA DOMENIULUI DE STUDIU','2 MODELAREA SISTEMULUI INFORMATIC','3  REALIZAREA SISTEMULUI','4 DOCUMENTAREA PRODUSULUI REALIZAT','CONCLUZII','BIBLIOGRAFIE','ANEXA A'}:
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.first_line_indent = None
        p.paragraph_format.line_spacing = 1.5
        p.paragraph_format.space_after = Pt(12)
        for run in p.runs:
            set_run_font(run, size=13, bold=True)

doc.save(str(out))
print(out)
