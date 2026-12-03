<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the university student information system (Mod 400): navigation and page titles, the module home with its counters, the study
 * programme and course catalogue, the career and tuition desks, the study plan builder, the exam console, the booklet with the eligibility board and
 * the what-if simulator, the international mobility workflow and the thesis and graduation flow with the Diploma Supplement.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and regulatory acronyms (ISEE-U, CIU, DSU, PagoPA, QR-bill, ANVUR, FEQ, CFU, ECTS, SSD, SIUS, SEMP, OLA, ToR, PDF/A) stay untranslated.
 * Placeholders are written {name}. The enumeration labels (UNI.V.*), the diagnostics (UNI.DIAG.*), the eligibility reasons (UNI.ELIGIBILITY.*),
 * the fee notes (UNI.FEE_NOTE.*) and the API messages and errors (UNI.MSG.* and UNI.ERR.*) are seeded by UniversitySisCatalogTranslations.
 */
final class UniversitySisUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::fields(),
            self::home(),
            self::programs(),
            self::careers(),
            self::tuition(),
            self::plans(),
            self::exams(),
            self::booklet(),
            self::mobility(),
            self::graduation(),
        );
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.UNIVERSITY' => ['Università', 'University', 'Hochschule', 'Université'],
            'NAV.UNIVERSITY_HOME' => ['Panoramica', 'Overview', 'Übersicht', 'Aperçu'],
            'NAV.UNIVERSITY_PROGRAMS' => ['Corsi di studio', 'Study programmes', 'Studiengänge', 'Cursus d’études'],
            'NAV.UNIVERSITY_CAREERS' => ['Carriere degli studenti', 'Student careers', 'Studienlaufbahnen', 'Parcours des étudiants'],
            'NAV.UNIVERSITY_CAREER' => ['Carriera dello studente', 'Student career', 'Studienlaufbahn', 'Parcours de l’étudiant'],
            'NAV.UNIVERSITY_TUITION' => ['Tasse universitarie', 'Tuition and fees', 'Studiengebühren', 'Taxes et frais d’études'],
            'NAV.UNIVERSITY_STUDY_PLANS' => ['Piani di studio', 'Study plans', 'Studienpläne', 'Plans d’études'],
            'NAV.UNIVERSITY_EXAMS' => ['Appelli d’esame', 'Exam sessions', 'Prüfungssessionen', 'Sessions d’examen'],
            'NAV.UNIVERSITY_BOOKLET' => ['Libretto e prenotazioni', 'Booklet and bookings', 'Leistungsübersicht und Anmeldungen', 'Livret et inscriptions'],
            'NAV.UNIVERSITY_MOBILITY' => ['Mobilità internazionale', 'International mobility', 'Internationale Mobilität', 'Mobilité internationale'],
            'NAV.UNIVERSITY_GRADUATION' => ['Tesi e laurea', 'Thesis and graduation', 'Abschlussarbeit und Diplom', 'Mémoire et diplôme'],
            'PAGE_TITLE.UNIVERSITY_HOME' => ['Università: panoramica', 'University: overview', 'Hochschule: Übersicht', 'Université : aperçu'],
            'PAGE_TITLE.UNIVERSITY_PROGRAMS' => ['Corsi di studio, insegnamenti e propedeuticità', 'Study programmes, courses and prerequisites', 'Studiengänge, Lehrveranstaltungen und Voraussetzungen', 'Cursus d’études, cours et prérequis'],
            'PAGE_TITLE.UNIVERSITY_CAREERS' => ['Carriere degli studenti e immatricolazioni', 'Student careers and matriculation', 'Studienlaufbahnen und Immatrikulation', 'Parcours des étudiants et immatriculation'],
            'PAGE_TITLE.UNIVERSITY_CAREER' => ['Carriera dello studente', 'Student career', 'Studienlaufbahn', 'Parcours de l’étudiant'],
            'PAGE_TITLE.UNIVERSITY_TUITION' => ['Tasse universitarie, ISEE-U e rate', 'Tuition, ISEE-U and installments', 'Studiengebühren, ISEE-U und Raten', 'Taxes d’études, ISEE-U et échéances'],
            'PAGE_TITLE.UNIVERSITY_STUDY_PLANS' => ['Piani di studio', 'Study plans', 'Studienpläne', 'Plans d’études'],
            'PAGE_TITLE.UNIVERSITY_EXAMS' => ['Console degli appelli d’esame', 'Exam session console', 'Konsole der Prüfungssessionen', 'Console des sessions d’examen'],
            'PAGE_TITLE.UNIVERSITY_BOOKLET' => ['Libretto, prenotazioni e simulatore', 'Booklet, bookings and simulator', 'Leistungsübersicht, Anmeldungen und Simulator', 'Livret, inscriptions et simulateur'],
            'PAGE_TITLE.UNIVERSITY_MOBILITY' => ['Mobilità internazionale', 'International mobility', 'Internationale Mobilität', 'Mobilité internationale'],
            'PAGE_TITLE.UNIVERSITY_GRADUATION' => ['Tesi, laurea e Diploma Supplement', 'Thesis, graduation and Diploma Supplement', 'Abschlussarbeit, Diplom und Diploma Supplement', 'Mémoire, diplôme et Diploma Supplement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'UNI.UI.action.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'UNI.UI.action.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'UNI.UI.action.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'UNI.UI.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'UNI.UI.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'UNI.UI.action.confirmDelete' => ['Eliminare definitivamente questo elemento?', 'Delete this item permanently?', 'Dieses Element endgültig löschen?', 'Supprimer définitivement cet élément ?'],
            'UNI.UI.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'UNI.UI.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'UNI.UI.action.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'UNI.UI.action.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'UNI.UI.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'UNI.UI.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'UNI.UI.action.submit' => ['Invia', 'Submit', 'Einreichen', 'Soumettre'],
            'UNI.UI.common.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'UNI.UI.common.searchStudent' => ['Cerca per nome, matricola o codice fiscale', 'Search by name, student number or tax code', 'Nach Name, Matrikelnummer oder Steuernummer suchen', 'Rechercher par nom, numéro de matricule ou code fiscal'],
            'UNI.UI.common.student' => ['Studente', 'Student', 'Studierende/r', 'Étudiant'],
            'UNI.UI.eligibility.ko' => ['Non ammesso', 'Not eligible', 'Nicht zugelassen', 'Non admis'],
            'UNI.UI.eligibility.ok' => ['Ammesso', 'Eligible', 'Zugelassen', 'Admis'],
            'UNI.UI.eligibility.check.study_plan' => ['Piano di studio approvato', 'Approved study plan', 'Genehmigter Studienplan', 'Plan d’études approuvé'],
            'UNI.UI.eligibility.check.prerequisites' => ['Propedeuticità', 'Prerequisites', 'Voraussetzungen', 'Prérequis'],
            'UNI.UI.eligibility.check.tuition_regularity' => ['Regolarità delle tasse', 'Tuition regularity', 'Regelmässige Zahlung der Gebühren', 'Régularité des taxes'],
            'UNI.UI.eligibility.check.anvur_survey' => ['Questionario ANVUR', 'ANVUR survey', 'ANVUR-Umfrage', 'Questionnaire ANVUR'],
            'UNI.UI.error.unknown' => ['Operazione non riuscita. Riprova più tardi.', 'The operation failed. Please try again later.', 'Der Vorgang ist fehlgeschlagen. Bitte versuchen Sie es später erneut.', 'L’opération a échoué. Veuillez réessayer plus tard.'],
            'UNI.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'UNI.UI.field.academicYear' => ['Anno accademico', 'Academic year', 'Studienjahr', 'Année académique'],
            'UNI.UI.field.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'UNI.UI.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'UNI.UI.field.admissionRank' => ['Posizione in graduatoria', 'Ranking position', 'Rangplatz', 'Rang au classement'],
            'UNI.UI.field.admissionScore' => ['Punteggio di ammissione', 'Admission score', 'Zulassungspunkte', 'Score d’admission'],
            'UNI.UI.field.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'UNI.UI.field.birthDate' => ['Data di nascita', 'Date of birth', 'Geburtsdatum', 'Date de naissance'],
            'UNI.UI.field.cantonOfOrigin' => ['Cantone di origine', 'Canton of origin', 'Heimatkanton', 'Canton d’origine'],
            'UNI.UI.field.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'UNI.UI.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'UNI.UI.field.cohort' => ['Coorte', 'Cohort', 'Kohorte', 'Cohorte'],
            'UNI.UI.field.cohortYear' => ['Anno di coorte', 'Cohort year', 'Kohortenjahr', 'Année de cohorte'],
            'UNI.UI.field.component' => ['Componente', 'Component', 'Komponente', 'Composante'],
            'UNI.UI.field.country' => ['Paese (codice a 2 lettere)', 'Country (2-letter code)', 'Land (2-Buchstaben-Code)', 'Pays (code à 2 lettres)'],
            'UNI.UI.field.course' => ['Insegnamento', 'Course', 'Lehrveranstaltung', 'Cours'],
            'UNI.UI.field.creditorFiscalCode' => ['Codice fiscale del creditore', 'Creditor tax code', 'Steuernummer des Gläubigers', 'Code fiscal du créancier'],
            'UNI.UI.field.creditorIban' => ['IBAN del creditore', 'Creditor IBAN', 'IBAN des Gläubigers', 'IBAN du créancier'],
            'UNI.UI.field.credits' => ['Crediti', 'Credits', 'Kreditpunkte', 'Crédits'],
            'UNI.UI.field.date' => ['Data', 'Date', 'Datum', 'Date'],
            'UNI.UI.field.dsuScholarship' => ['Borsa di studio DSU', 'DSU scholarship', 'DSU-Stipendium', 'Bourse DSU'],
            'UNI.UI.field.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'UNI.UI.field.durationYears' => ['Durata (anni)', 'Duration (years)', 'Dauer (Jahre)', 'Durée (années)'],
            'UNI.UI.field.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'UNI.UI.field.fieldGroup' => ['Area disciplinare', 'Field of study', 'Fachbereich', 'Domaine d’études'],
            'UNI.UI.field.firstName' => ['Nome', 'First name', 'Vorname', 'Prénom'],
            'UNI.UI.field.fiscalCode' => ['Codice fiscale', 'Tax code', 'Steuernummer', 'Code fiscal'],
            'UNI.UI.field.grade' => ['Voto', 'Grade', 'Note', 'Note'],
            'UNI.UI.field.hostCanton' => ['Cantone della sede', 'Host canton', 'Standortkanton', 'Canton du site'],
            'UNI.UI.field.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'UNI.UI.field.installments' => ['Rate', 'Installments', 'Raten', 'Échéances'],
            'UNI.UI.field.institution' => ['Ateneo', 'Institution', 'Hochschule', 'Établissement'],
            'UNI.UI.field.institutionCode' => ['Codice dell’ateneo', 'Institution code', 'Code der Hochschule', 'Code de l’établissement'],
            'UNI.UI.field.iseeProtocol' => ['Protocollo ISEE-U', 'ISEE-U protocol', 'ISEE-U-Protokoll', 'Protocole ISEE-U'],
            'UNI.UI.field.iseeU' => ['ISEE-U', 'ISEE-U', 'ISEE-U', 'ISEE-U'],
            'UNI.UI.field.jurisdiction' => ['Ordinamento', 'Jurisdiction', 'Rechtsordnung', 'Ordre juridique'],
            'UNI.UI.field.lastName' => ['Cognome', 'Last name', 'Nachname', 'Nom'],
            'UNI.UI.field.level' => ['Livello', 'Level', 'Stufe', 'Niveau'],
            'UNI.UI.field.mandatory' => ['Obbligatorio', 'Mandatory', 'Obligatorisch', 'Obligatoire'],
            'UNI.UI.field.matricola' => ['Matricola', 'Student number', 'Matrikelnummer', 'Numéro de matricule'],
            'UNI.UI.field.maxCredits' => ['Crediti massimi', 'Maximum credits', 'Maximale Kreditpunkte', 'Crédits maximum'],
            'UNI.UI.field.meritCfu' => ['CFU di merito', 'Merit CFU', 'Leistungs-CFU', 'CFU de mérite'],
            'UNI.UI.field.minCredits' => ['Crediti minimi', 'Minimum credits', 'Minimale Kreditpunkte', 'Crédits minimum'],
            'UNI.UI.field.ministerialClass' => ['Classe ministeriale', 'Ministerial class', 'Ministerielle Klasse', 'Classe ministérielle'],
            'UNI.UI.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'UNI.UI.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'UNI.UI.field.origin' => ['Origine', 'Origin', 'Herkunft', 'Origine'],
            'UNI.UI.field.paymentRef' => ['Riferimento di pagamento', 'Payment reference', 'Zahlungsreferenz', 'Référence de paiement'],
            'UNI.UI.field.program' => ['Corso di studio', 'Study programme', 'Studiengang', 'Cursus d’études'],
            'UNI.UI.field.programme' => ['Programma', 'Programme', 'Programm', 'Programme'],
            'UNI.UI.field.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'UNI.UI.field.requiredCredits' => ['Crediti richiesti', 'Required credits', 'Erforderliche Kreditpunkte', 'Crédits requis'],
            'UNI.UI.field.role' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'UNI.UI.field.room' => ['Aula', 'Room', 'Raum', 'Salle'],
            'UNI.UI.field.scale' => ['Scala di voto', 'Grading scale', 'Notenskala', 'Échelle de notes'],
            'UNI.UI.field.semester' => ['Semestre', 'Semester', 'Semester', 'Semestre'],
            'UNI.UI.field.siusCode' => ['Codice SIUS', 'SIUS code', 'SIUS-Code', 'Code SIUS'],
            'UNI.UI.field.ssd' => ['SSD', 'SSD', 'SSD', 'SSD'],
            'UNI.UI.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'UNI.UI.field.student' => ['Studente', 'Student', 'Studierende/r', 'Étudiant'],
            'UNI.UI.field.studyYear' => ['Anno di corso', 'Year of study', 'Studienjahr', 'Année d’études'],
            'UNI.UI.field.taxCountry' => ['Paese di residenza fiscale', 'Country of tax residence', 'Land des Steuerwohnsitzes', 'Pays de résidence fiscale'],
            'UNI.UI.field.taxYear' => ['Anno d’imposta', 'Tax year', 'Steuerjahr', 'Année fiscale'],
            'UNI.UI.field.teacher' => ['Docente', 'Teacher', 'Dozent/in', 'Enseignant'],
            'UNI.UI.field.workloadHours' => ['Ore di lavoro', 'Workload hours', 'Arbeitsstunden', 'Heures de travail'],
            'UNI.UI.fieldGroup.humanities' => ['Umanistico-sociale', 'Humanities and social sciences', 'Geistes- und Sozialwissenschaften', 'Lettres et sciences humaines et sociales'],
            'UNI.UI.fieldGroup.sciences' => ['Scientifico', 'Sciences', 'Naturwissenschaften', 'Sciences'],
            'UNI.UI.fieldGroup.engineering' => ['Ingegneria', 'Engineering', 'Ingenieurwissenschaften', 'Ingénierie'],
            'UNI.UI.fieldGroup.medicine' => ['Medicina e salute', 'Medicine and health', 'Medizin und Gesundheit', 'Médecine et santé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function home(): array
    {
        return [
            'UNI.UI.home.noCareer' => ['Nessuna carriera universitaria è associata a questo utente.', 'No university career is linked to this user.', 'Diesem Benutzer ist keine Studienlaufbahn zugeordnet.', 'Aucun parcours universitaire n’est associé à cet utilisateur.'],
            'UNI.UI.home.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'UNI.UI.home.staff' => ['Segreteria e docenti', 'Registrar office and teachers', 'Studierendensekretariat und Dozierende', 'Secrétariat et enseignants'],
            'UNI.UI.home.subtitle' => ['Segreteria studenti, didattica, tasse, mobilità e lauree in un unico posto.', 'Registrar office, teaching, fees, mobility and graduations in one place.', 'Studierendensekretariat, Lehre, Gebühren, Mobilität und Abschlüsse an einem Ort.', 'Secrétariat, enseignement, taxes, mobilité et diplômes au même endroit.'],
            'UNI.UI.kpi.programs' => ['Corsi di studio', 'Study programmes', 'Studiengänge', 'Cursus d’études'],
            'UNI.UI.kpi.students_active' => ['Studenti attivi', 'Active students', 'Aktive Studierende', 'Étudiants actifs'],
            'UNI.UI.kpi.pre_enrolled' => ['Pre-iscritti', 'Pre-enrolled', 'Voranmeldungen', 'Préinscrits'],
            'UNI.UI.kpi.plans_to_approve' => ['Piani da approvare', 'Plans to approve', 'Zu genehmigende Pläne', 'Plans à approuver'],
            'UNI.UI.kpi.overdue_installments' => ['Rate scadute', 'Overdue installments', 'Überfällige Raten', 'Échéances en retard'],
            'UNI.UI.kpi.open_sessions' => ['Appelli aperti', 'Open exam sessions', 'Offene Prüfungssessionen', 'Sessions d’examen ouvertes'],
            'UNI.UI.kpi.mobility_pending' => ['Mobilità in attesa', 'Pending mobility', 'Ausstehende Mobilität', 'Mobilités en attente'],
            'UNI.UI.kpi.graduations_scheduled' => ['Lauree programmate', 'Scheduled graduations', 'Geplante Abschlüsse', 'Diplômes programmés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function programs(): array
    {
        return [
            'UNI.UI.programs.subtitle' => ['Ordinamento italiano (CFU) e svizzero (ECTS), regole sui crediti e formula del voto di laurea.', 'Italian (CFU) and Swiss (ECTS) regimes, credit rules and the graduation grade formula.', 'Italienische (CFU) und Schweizer (ECTS) Ordnung, Kreditregeln und Formel der Abschlussnote.', 'Régimes italien (CFU) et suisse (ECTS), règles de crédits et formule de la note de diplôme.'],
            'UNI.UI.programs.addRule' => ['Aggiungi regola', 'Add rule', 'Regel hinzufügen', 'Ajouter une règle'],
            'UNI.UI.programs.catalog' => ['Catalogo degli insegnamenti', 'Course catalogue', 'Kurskatalog', 'Catalogue des cours'],
            'UNI.UI.programs.catalogOf' => ['Catalogo di {name}', 'Catalogue of {name}', 'Katalog von {name}', 'Catalogue de {name}'],
            'UNI.UI.programs.create' => ['Nuovo corso di studio', 'New study programme', 'Neuer Studiengang', 'Nouveau cursus d’études'],
            'UNI.UI.programs.creditRules' => ['Regole sui crediti', 'Credit rules', 'Kreditregeln', 'Règles de crédits'],
            'UNI.UI.programs.creditRulesHint' => ['Definisci i crediti minimi e massimi per ogni categoria; la somma dei minimi non può superare i crediti richiesti.', 'Set the minimum and maximum credits of each category; the sum of the minimums cannot exceed the required credits.', 'Legen Sie die minimalen und maximalen Kreditpunkte jeder Kategorie fest; die Summe der Minima darf die erforderlichen Kreditpunkte nicht übersteigen.', 'Définissez les crédits minimum et maximum de chaque catégorie ; la somme des minimums ne peut pas dépasser les crédits requis.'],
            'UNI.UI.programs.edit' => ['Modifica corso di studio', 'Edit study programme', 'Studiengang bearbeiten', 'Modifier le cursus d’études'],
            'UNI.UI.programs.formula' => ['Formula del voto di laurea', 'Graduation grade formula', 'Formel der Abschlussnote', 'Formule de la note de diplôme'],
            'UNI.UI.programs.formulaHint' => ['I parametri dipendono dall’ordinamento: scarto dei CFU peggiori e bonus per l’Italia, peso della tesi e arrotondamento per la Svizzera.', 'The parameters depend on the regime: dropped worst CFU and bonuses for Italy, thesis weight and rounding for Switzerland.', 'Die Parameter hängen von der Ordnung ab: gestrichene schlechteste CFU und Boni für Italien, Gewicht der Abschlussarbeit und Rundung für die Schweiz.', 'Les paramètres dépendent du régime : CFU les moins bons écartés et bonus pour l’Italie, poids du mémoire et arrondi pour la Suisse.'],
            'UNI.UI.formula.worst_cfu_drop' => ['CFU peggiori scartati', 'Worst CFU dropped', 'Gestrichene schlechteste CFU', 'CFU les moins bons écartés'],
            'UNI.UI.formula.in_course_bonus' => ['Bonus per laurea in corso', 'On-time graduation bonus', 'Bonus für Abschluss in Regelstudienzeit', 'Bonus pour diplôme dans les délais'],
            'UNI.UI.formula.honors_bonus_per_laude' => ['Bonus per ogni lode', 'Bonus per honours', 'Bonus pro Auszeichnung', 'Bonus par mention'],
            'UNI.UI.formula.honors_bonus_cap' => ['Massimo bonus per le lodi', 'Honours bonus cap', 'Höchstbonus für Auszeichnungen', 'Plafond du bonus de mentions'],
            'UNI.UI.formula.thesis_weight_ch' => ['Peso della tesi (CH)', 'Thesis weight (CH)', 'Gewicht der Abschlussarbeit (CH)', 'Poids du mémoire (CH)'],
            'UNI.UI.formula.ch_rounding_step' => ['Passo di arrotondamento (CH)', 'Rounding step (CH)', 'Rundungsschritt (CH)', 'Pas d’arrondi (CH)'],
            'UNI.UI.formula.final_exam_credits' => ['Crediti della prova finale', 'Final exam credits', 'Kreditpunkte der Abschlussprüfung', 'Crédits de l’épreuve finale'],
            'UNI.UI.formula.max_commission_bonus' => ['Bonus massimo della commissione', 'Maximum commission bonus', 'Maximaler Bonus der Kommission', 'Bonus maximum de la commission'],
            'UNI.UI.courses.create' => ['Nuovo insegnamento', 'New course', 'Neue Lehrveranstaltung', 'Nouveau cours'],
            'UNI.UI.courses.edit' => ['Modifica insegnamento', 'Edit course', 'Lehrveranstaltung bearbeiten', 'Modifier le cours'],
            'UNI.UI.courses.workloadHint' => ['Il carico di lavoro deve essere coerente con i crediti dell’insegnamento.', 'The workload must be consistent with the credits of the course.', 'Der Arbeitsaufwand muss zu den Kreditpunkten der Lehrveranstaltung passen.', 'La charge de travail doit être cohérente avec les crédits du cours.'],
            'UNI.UI.matrix.caption' => ['Matrice delle propedeuticità', 'Prerequisite matrix', 'Voraussetzungsmatrix', 'Matrice des prérequis'],
            'UNI.UI.matrix.course' => ['Insegnamento', 'Course', 'Lehrveranstaltung', 'Cours'],
            'UNI.UI.matrix.hint' => ['Seleziona una cella per definire quale insegnamento deve essere superato o frequentato prima di un altro.', 'Select a cell to define which course must be passed or attended before another one.', 'Wählen Sie eine Zelle, um festzulegen, welche Lehrveranstaltung vor einer anderen bestanden oder besucht sein muss.', 'Sélectionnez une cellule pour définir quel cours doit être réussi ou suivi avant un autre.'],
            'UNI.UI.matrix.none' => ['Nessuna propedeuticità definita.', 'No prerequisite defined.', 'Keine Voraussetzung definiert.', 'Aucun prérequis défini.'],
            'UNI.UI.matrix.title' => ['Propedeuticità', 'Prerequisites', 'Voraussetzungen', 'Prérequis'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function careers(): array
    {
        return [
            'UNI.UI.careers.subtitle' => ['Graduatoria di ammissione, immatricolazione e gestione delle carriere.', 'Admission ranking, matriculation and career management.', 'Zulassungsrangliste, Immatrikulation und Verwaltung der Laufbahnen.', 'Classement d’admission, immatriculation et gestion des parcours.'],
            'UNI.UI.careers.admissionWizard' => ['Procedura di ammissione', 'Admission procedure', 'Zulassungsverfahren', 'Procédure d’admission'],
            'UNI.UI.careers.matriculate' => ['Immatricola', 'Matriculate', 'Immatrikulieren', 'Immatriculer'],
            'UNI.UI.careers.preEnroll' => ['Nuova pre-iscrizione', 'New pre-enrolment', 'Neue Voranmeldung', 'Nouvelle préinscription'],
            'UNI.UI.wizard.intro' => ['Registra l’esito della selezione, poi immatricola i candidati ammessi nei posti disponibili.', 'Record the selection result, then matriculate the admitted candidates within the available seats.', 'Erfassen Sie das Auswahlergebnis und immatrikulieren Sie dann die zugelassenen Kandidaten im Rahmen der verfügbaren Plätze.', 'Enregistrez le résultat de la sélection, puis immatriculez les candidats admis dans la limite des places disponibles.'],
            'UNI.UI.wizard.rank' => ['Gradua i candidati', 'Rank candidates', 'Kandidaten einstufen', 'Classer les candidats'],
            'UNI.UI.wizard.resultHint' => ['I candidati sono ordinati per punteggio; chi rientra nei posti disponibili può essere immatricolato.', 'Candidates are sorted by score; those within the available seats can be matriculated.', 'Die Kandidaten sind nach Punktzahl sortiert; wer in den verfügbaren Plätzen liegt, kann immatrikuliert werden.', 'Les candidats sont triés par score ; ceux situés dans les places disponibles peuvent être immatriculés.'],
            'UNI.UI.wizard.seats' => ['Posti disponibili', 'Available seats', 'Verfügbare Plätze', 'Places disponibles'],
            'UNI.UI.wizard.step1' => ['Candidati', 'Candidates', 'Kandidaten', 'Candidats'],
            'UNI.UI.wizard.step2' => ['Immatricolazione', 'Matriculation', 'Immatrikulation', 'Immatriculation'],
            'UNI.UI.career.actions' => ['Azioni sulla carriera', 'Career actions', 'Aktionen zur Laufbahn', 'Actions sur le parcours'],
            'UNI.UI.career.addCourse' => ['Registra un esame', 'Record an exam', 'Prüfung erfassen', 'Enregistrer un examen'],
            'UNI.UI.career.arithmeticGpa' => ['Media aritmetica', 'Arithmetic average', 'Arithmetisches Mittel', 'Moyenne arithmétique'],
            'UNI.UI.career.changeStatus' => ['Cambia stato', 'Change status', 'Status ändern', 'Changer le statut'],
            'UNI.UI.career.credits' => ['Crediti acquisiti', 'Earned credits', 'Erworbene Kreditpunkte', 'Crédits acquis'],
            'UNI.UI.career.projectedBase' => ['Base di laurea stimata', 'Projected graduation base', 'Voraussichtliche Abschlussbasis', 'Base de diplôme estimée'],
            'UNI.UI.career.renew' => ['Rinnova l’iscrizione', 'Renew enrolment', 'Einschreibung erneuern', 'Renouveler l’inscription'],
            'UNI.UI.career.status' => ['Stato della carriera', 'Career status', 'Status der Laufbahn', 'Statut du parcours'],
            'UNI.UI.career.switchHint' => ['Il passaggio di corso convalida i crediti compatibili con il nuovo corso.', 'Switching programme validates the credits compatible with the new programme.', 'Beim Studiengangwechsel werden die mit dem neuen Studiengang kompatiblen Kreditpunkte anerkannt.', 'Le changement de cursus valide les crédits compatibles avec le nouveau cursus.'],
            'UNI.UI.career.switchProgram' => ['Passaggio di corso', 'Switch programme', 'Studiengangwechsel', 'Changement de cursus'],
            'UNI.UI.career.timeline' => ['Cronologia della carriera', 'Career timeline', 'Verlauf der Laufbahn', 'Chronologie du parcours'],
            'UNI.UI.career.transferIn' => ['Trasferimento in ingresso', 'Transfer in', 'Eintritt per Transfer', 'Transfert entrant'],
            'UNI.UI.career.transferOut' => ['Trasferimento in uscita', 'Transfer out', 'Austritt per Transfer', 'Transfert sortant'],
            'UNI.UI.career.validateCredits' => ['Convalida crediti', 'Validate credits', 'Kreditpunkte anerkennen', 'Valider des crédits'],
            'UNI.UI.career.validatedCredits' => ['{credits} crediti convalidati', '{credits} credits validated', '{credits} Kreditpunkte anerkannt', '{credits} crédits validés'],
            'UNI.UI.career.weightedGpa' => ['Media ponderata', 'Weighted average', 'Gewichtetes Mittel', 'Moyenne pondérée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tuition(): array
    {
        return [
            'UNI.UI.tuition.subtitle' => ['Calcolo delle tasse con ISEE-U o CIU, rate con PagoPA o QR-bill, blocco per morosità ed esportazioni.', 'Fee assessment with ISEE-U or CIU, installments with PagoPA or QR-bill, overdue blocking and exports.', 'Gebührenberechnung mit ISEE-U oder CIU, Raten mit PagoPA oder QR-bill, Sperre bei Zahlungsverzug und Exporte.', 'Calcul des taxes avec ISEE-U ou CIU, échéances avec PagoPA ou QR-bill, blocage en cas de retard et exports.'],
            'UNI.UI.tuition.assess' => ['Calcolo delle tasse', 'Fee assessment', 'Gebührenberechnung', 'Calcul des taxes'],
            'UNI.UI.tuition.assessAction' => ['Calcola le tasse', 'Assess fees', 'Gebühren berechnen', 'Calculer les taxes'],
            'UNI.UI.tuition.assessHint' => ['Indica l’anno accademico e i dati di reddito: il regime si applica in base all’ordinamento del corso.', 'Enter the academic year and the income data: the regime applies according to the jurisdiction of the programme.', 'Geben Sie das Studienjahr und die Einkommensdaten ein: Die Regelung richtet sich nach der Rechtsordnung des Studiengangs.', 'Indiquez l’année académique et les données de revenu : le régime s’applique selon l’ordre juridique du cursus.'],
            'UNI.UI.tuition.blocked' => ['{count} rate scadute bloccano le prenotazioni d’esame.', '{count} overdue installments block exam bookings.', '{count} überfällige Raten sperren die Prüfungsanmeldungen.', '{count} échéances en retard bloquent les inscriptions aux examens.'],
            'UNI.UI.tuition.careerFees' => ['Tasse della carriera', 'Career fees', 'Gebühren der Laufbahn', 'Taxes du parcours'],
            'UNI.UI.tuition.dsu' => ['Diritto allo studio (DSU)', 'Right to study (DSU)', 'Recht auf Bildung (DSU)', 'Droit aux études (DSU)'],
            'UNI.UI.tuition.exports' => ['Esportazioni', 'Exports', 'Exporte', 'Exports'],
            'UNI.UI.tuition.exportsHint' => ['Un clic per generare e scaricare i file richiesti dagli enti.', 'One click to generate and download the files required by the authorities.', 'Ein Klick, um die von den Behörden verlangten Dateien zu erzeugen und herunterzuladen.', 'Un clic pour générer et télécharger les fichiers exigés par les autorités.'],
            'UNI.UI.tuition.hold' => ['Blocco amministrativo', 'Administrative hold', 'Administrative Sperre', 'Blocage administratif'],
            'UNI.UI.tuition.includeReported' => ['Includi i record già segnalati', 'Include already reported records', 'Bereits gemeldete Datensätze einschliessen', 'Inclure les enregistrements déjà déclarés'],
            'UNI.UI.tuition.markPaid' => ['Segna come pagata', 'Mark as paid', 'Als bezahlt markieren', 'Marquer comme payée'],
            'UNI.UI.tuition.meritReduction' => ['Riduzione per merito: {amount}', 'Merit reduction: {amount}', 'Leistungsermässigung: {amount}', 'Réduction au mérite : {amount}'],
            'UNI.UI.tuition.noTaxArea' => ['Nessuna fascia di esenzione applicabile', 'No exemption band applies', 'Keine Befreiungsstufe anwendbar', 'Aucune tranche d’exonération applicable'],
            'UNI.UI.tuition.registry' => ['Anagrafe delle tasse', 'Fee registry', 'Gebührenregister', 'Registre des taxes'],
            'UNI.UI.tuition.sweep' => ['Verifica le scadenze', 'Sweep overdue installments', 'Fälligkeiten prüfen', 'Contrôler les échéances'],
            'UNI.UI.tuition.sweepConfirm' => ['Segnare come scadute tutte le rate non pagate oltre la scadenza?', 'Mark every unpaid installment past its due date as overdue?', 'Alle unbezahlten Raten nach Fälligkeit als überfällig markieren?', 'Marquer comme en retard toutes les échéances impayées dépassées ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function plans(): array
    {
        return [
            'UNI.UI.plans.subtitle' => ['Componi il piano con l’anteprima in tempo reale di crediti, propedeuticità e vincoli.', 'Build the plan with a live preview of credits, prerequisites and constraints.', 'Erstellen Sie den Plan mit Live-Vorschau von Kreditpunkten, Voraussetzungen und Vorgaben.', 'Composez le plan avec un aperçu en direct des crédits, prérequis et contraintes.'],
            'UNI.UI.plans.courses' => ['Insegnamenti', 'Courses', 'Lehrveranstaltungen', 'Cours'],
            'UNI.UI.plans.curriculum' => ['Curriculum', 'Curriculum', 'Curriculum', 'Curriculum'],
            'UNI.UI.plans.diagnostics' => ['Diagnostica', 'Diagnostics', 'Diagnose', 'Diagnostic'],
            'UNI.UI.plans.invalid' => ['Il piano non è valido', 'The plan is not valid', 'Der Plan ist nicht gültig', 'Le plan n’est pas valide'],
            'UNI.UI.plans.lock.blocking_pass' => ['Bloccato: supera prima {code}', 'Locked: pass {code} first', 'Gesperrt: zuerst {code} bestehen', 'Verrouillé : réussir d’abord {code}'],
            'UNI.UI.plans.lock.attendance_only' => ['Richiede la frequenza di {code}', 'Requires attending {code}', 'Erfordert den Besuch von {code}', 'Nécessite le suivi de {code}'],
            'UNI.UI.plans.myPlans' => ['I miei piani', 'My plans', 'Meine Pläne', 'Mes plans'],
            'UNI.UI.plans.noDiagnostics' => ['Nessun problema rilevato.', 'No issues found.', 'Keine Probleme festgestellt.', 'Aucun problème détecté.'],
            'UNI.UI.plans.passed' => ['Superato', 'Passed', 'Bestanden', 'Réussi'],
            'UNI.UI.plans.progress' => ['Avanzamento per categoria', 'Progress by category', 'Fortschritt nach Kategorie', 'Progression par catégorie'],
            'UNI.UI.plans.queue' => ['Piani da approvare', 'Plans awaiting approval', 'Zu genehmigende Pläne', 'Plans en attente d’approbation'],
            'UNI.UI.plans.rejectTitle' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'UNI.UI.plans.saveDraft' => ['Salva bozza', 'Save draft', 'Entwurf speichern', 'Enregistrer le brouillon'],
            'UNI.UI.plans.severity.error' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'UNI.UI.plans.severity.warning' => ['Avviso', 'Warning', 'Warnung', 'Avertissement'],
            'UNI.UI.plans.submit' => ['Invia per approvazione', 'Submit for approval', 'Zur Genehmigung einreichen', 'Soumettre pour approbation'],
            'UNI.UI.plans.submittedAt' => ['Inviato il', 'Submitted on', 'Eingereicht am', 'Soumis le'],
            'UNI.UI.plans.total' => ['{credits} di {required} crediti', '{credits} of {required} credits', '{credits} von {required} Kreditpunkten', '{credits} sur {required} crédits'],
            'UNI.UI.plans.valid' => ['Il piano è valido', 'The plan is valid', 'Der Plan ist gültig', 'Le plan est valide'],
            'UNI.UI.plans.yearOf' => ['Anno {year}', 'Year {year}', 'Jahr {year}', 'Année {year}'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function exams(): array
    {
        return [
            'UNI.UI.exams.subtitle' => ['Appelli, voti, verbale con firma elettronica qualificata e verifica del sigillo.', 'Sessions, grades, minutes with a qualified electronic signature and seal verification.', 'Sessionen, Noten, Protokoll mit qualifizierter elektronischer Signatur und Siegelprüfung.', 'Sessions, notes, procès-verbal avec signature électronique qualifiée et vérification du sceau.'],
            'UNI.UI.exams.absent' => ['Assente', 'Absent', 'Abwesend', 'Absent'],
            'UNI.UI.exams.addMember' => ['Aggiungi membro', 'Add member', 'Mitglied hinzufügen', 'Ajouter un membre'],
            'UNI.UI.exams.certificateIssuer' => ['Emittente del certificato', 'Certificate issuer', 'Aussteller des Zertifikats', 'Émetteur du certificat'],
            'UNI.UI.exams.certificateSerial' => ['Numero di serie del certificato', 'Certificate serial number', 'Seriennummer des Zertifikats', 'Numéro de série du certificat'],
            'UNI.UI.exams.closeBooking' => ['Chiudi le prenotazioni', 'Close bookings', 'Anmeldungen schliessen', 'Clôturer les inscriptions'],
            'UNI.UI.exams.commission' => ['Commissione', 'Commission', 'Kommission', 'Commission'],
            'UNI.UI.exams.console' => ['Console del docente', 'Teacher console', 'Konsole der Lehrperson', 'Console de l’enseignant'],
            'UNI.UI.exams.create' => ['Nuovo appello', 'New session', 'Neue Session', 'Nouvelle session'],
            'UNI.UI.exams.decision' => ['Decisione dello studente', 'Student decision', 'Entscheid der Studierenden', 'Décision de l’étudiant'],
            'UNI.UI.exams.decisionWindow' => ['Finestra di decisione (giorni)', 'Decision window (days)', 'Entscheidungsfrist (Tage)', 'Délai de décision (jours)'],
            'UNI.UI.exams.edit' => ['Modifica appello', 'Edit session', 'Session bearbeiten', 'Modifier la session'],
            'UNI.UI.exams.invalidGrade' => ['Voto non valido per la scala del corso', 'Invalid grade for the scale of the programme', 'Ungültige Note für die Skala des Studiengangs', 'Note invalide pour l’échelle du cursus'],
            'UNI.UI.exams.laude' => ['Lode', 'Honours', 'Auszeichnung', 'Mention'],
            'UNI.UI.exams.presidentId' => ['Presidente della commissione', 'Commission president', 'Präsident/in der Kommission', 'Président de la commission'],
            'UNI.UI.exams.publish' => ['Pubblica i voti', 'Publish grades', 'Noten veröffentlichen', 'Publier les notes'],
            'UNI.UI.exams.saveGrades' => ['Salva i voti', 'Save grades', 'Noten speichern', 'Enregistrer les notes'],
            'UNI.UI.exams.scaleHint' => ['Voto valido da {min} a {max}', 'Valid grade from {min} to {max}', 'Gültige Note von {min} bis {max}', 'Note valide de {min} à {max}'],
            'UNI.UI.exams.sealInvalid' => ['Il sigillo non è valido: il verbale è stato alterato.', 'The seal is not valid: the minutes were altered.', 'Das Siegel ist ungültig: Das Protokoll wurde verändert.', 'Le sceau n’est pas valide : le procès-verbal a été altéré.'],
            'UNI.UI.exams.sealValid' => ['Il sigillo è valido: il verbale non è stato alterato.', 'The seal is valid: the minutes were not altered.', 'Das Siegel ist gültig: Das Protokoll wurde nicht verändert.', 'Le sceau est valide : le procès-verbal n’a pas été altéré.'],
            'UNI.UI.exams.sessionName' => ['Nome dell’appello', 'Session name', 'Name der Session', 'Nom de la session'],
            'UNI.UI.exams.signAndSeal' => ['Firma e sigilla il verbale', 'Sign and seal the minutes', 'Protokoll signieren und versiegeln', 'Signer et sceller le procès-verbal'],
            'UNI.UI.exams.signConfirm' => ['Firma con FEQ', 'Sign with FEQ', 'Mit FEQ signieren', 'Signer avec FEQ'],
            'UNI.UI.exams.signTitle' => ['Firma elettronica qualificata (FEQ)', 'Qualified electronic signature (FEQ)', 'Qualifizierte elektronische Signatur (FEQ)', 'Signature électronique qualifiée (FEQ)'],
            'UNI.UI.exams.signWarning' => ['Dopo la firma il verbale non è più modificabile.', 'After signing, the minutes can no longer be changed.', 'Nach der Signatur kann das Protokoll nicht mehr geändert werden.', 'Après la signature, le procès-verbal ne peut plus être modifié.'],
            'UNI.UI.exams.signerName' => ['Nome del firmatario', 'Signer name', 'Name des Unterzeichners', 'Nom du signataire'],
            'UNI.UI.exams.silentConsent' => ['Applica il silenzio-assenso', 'Apply silent consent', 'Stillschweigende Zustimmung anwenden', 'Appliquer l’accord tacite'],
            'UNI.UI.exams.verifySeal' => ['Verifica il sigillo', 'Verify the seal', 'Siegel prüfen', 'Vérifier le sceau'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function booklet(): array
    {
        return [
            'UNI.UI.booklet.subtitle' => ['Prenota gli appelli, decidi sui voti, consulta il libretto e simula il voto di laurea.', 'Book exam sessions, decide on grades, review the booklet and simulate the graduation grade.', 'Melden Sie sich zu Prüfungen an, entscheiden Sie über Noten, prüfen Sie die Leistungsübersicht und simulieren Sie die Abschlussnote.', 'Inscrivez-vous aux sessions, décidez des notes, consultez le livret et simulez la note de diplôme.'],
            'UNI.UI.booklet.accept' => ['Accetta il voto', 'Accept the grade', 'Note akzeptieren', 'Accepter la note'],
            'UNI.UI.booklet.alreadyPassed' => ['Già superato', 'Already passed', 'Bereits bestanden', 'Déjà réussi'],
            'UNI.UI.booklet.board' => ['Appelli disponibili', 'Available sessions', 'Verfügbare Sessionen', 'Sessions disponibles'],
            'UNI.UI.booklet.book' => ['Prenota', 'Book', 'Anmelden', 'S’inscrire'],
            'UNI.UI.booklet.booklet' => ['Libretto', 'Booklet', 'Leistungsübersicht', 'Livret'],
            'UNI.UI.booklet.cancelBooking' => ['Annulla la prenotazione', 'Cancel booking', 'Anmeldung stornieren', 'Annuler l’inscription'],
            'UNI.UI.booklet.daysLeft' => ['{days} giorni per decidere', '{days} days left to decide', 'Noch {days} Tage für den Entscheid', '{days} jours pour décider'],
            'UNI.UI.booklet.fillSurvey' => ['Compila il questionario ANVUR', 'Complete the ANVUR survey', 'ANVUR-Umfrage ausfüllen', 'Remplir le questionnaire ANVUR'],
            'UNI.UI.booklet.myBookings' => ['Le mie prenotazioni', 'My bookings', 'Meine Anmeldungen', 'Mes inscriptions'],
            'UNI.UI.booklet.noSessions' => ['Nessun appello disponibile.', 'No session available.', 'Keine Session verfügbar.', 'Aucune session disponible.'],
            'UNI.UI.booklet.reject' => ['Rifiuta il voto', 'Reject the grade', 'Note ablehnen', 'Refuser la note'],
            'UNI.UI.survey.title' => ['Questionario di valutazione della didattica (ANVUR)', 'Teaching evaluation survey (ANVUR)', 'Umfrage zur Bewertung der Lehre (ANVUR)', 'Questionnaire d’évaluation de l’enseignement (ANVUR)'],
            'UNI.UI.survey.anonymous' => ['Le risposte sono anonime e non sono collegate alla tua identità.', 'Answers are anonymous and not linked to your identity.', 'Die Antworten sind anonym und nicht mit Ihrer Identität verknüpft.', 'Les réponses sont anonymes et non liées à votre identité.'],
            'UNI.UI.survey.comment' => ['Commento (facoltativo)', 'Comment (optional)', 'Kommentar (optional)', 'Commentaire (facultatif)'],
            'UNI.UI.survey.submit' => ['Invia il questionario', 'Submit the survey', 'Umfrage absenden', 'Envoyer le questionnaire'],
            'UNI.UI.survey.q1' => ['Le conoscenze preliminari sono sufficienti per comprendere gli argomenti.', 'The prior knowledge I have is sufficient to understand the topics.', 'Meine Vorkenntnisse reichen aus, um die Themen zu verstehen.', 'Mes connaissances préalables suffisent pour comprendre les sujets.'],
            'UNI.UI.survey.q2' => ['Il carico di studio è proporzionato ai crediti.', 'The study load is proportionate to the credits.', 'Der Studienaufwand steht im Verhältnis zu den Kreditpunkten.', 'La charge d’étude est proportionnée aux crédits.'],
            'UNI.UI.survey.q3' => ['Il docente espone gli argomenti in modo chiaro.', 'The teacher presents the topics clearly.', 'Die Lehrperson stellt die Themen klar dar.', 'L’enseignant expose clairement les sujets.'],
            'UNI.UI.survey.q4' => ['Il materiale didattico è adeguato.', 'The teaching material is adequate.', 'Das Lehrmaterial ist angemessen.', 'Le matériel pédagogique est adéquat.'],
            'UNI.UI.survey.q5' => ['Sono interessato agli argomenti dell’insegnamento.', 'I am interested in the topics of the course.', 'Die Themen der Lehrveranstaltung interessieren mich.', 'Les sujets du cours m’intéressent.'],
            'UNI.UI.sim.title' => ['Simulatore del voto di laurea', 'Graduation grade simulator', 'Simulator der Abschlussnote', 'Simulateur de la note de diplôme'],
            'UNI.UI.sim.addExam' => ['Aggiungi un esame', 'Add an exam', 'Prüfung hinzufügen', 'Ajouter un examen'],
            'UNI.UI.sim.current' => ['Attuale', 'Current', 'Aktuell', 'Actuel'],
            'UNI.UI.sim.delta' => ['Variazione', 'Change', 'Veränderung', 'Variation'],
            'UNI.UI.sim.expectedGrade' => ['Voto atteso', 'Expected grade', 'Erwartete Note', 'Note attendue'],
            'UNI.UI.sim.finalEstimate' => ['Voto di laurea stimato', 'Estimated graduation grade', 'Geschätzte Abschlussnote', 'Note de diplôme estimée'],
            'UNI.UI.sim.ignored' => ['{count} esami ignorati perché già superati o non presenti nel piano.', '{count} exams ignored because already passed or not in the plan.', '{count} Prüfungen ignoriert, da bereits bestanden oder nicht im Plan.', '{count} examens ignorés car déjà réussis ou absents du plan.'],
            'UNI.UI.sim.intro' => ['Aggiungi gli esami ancora da sostenere con il voto atteso per vedere come cambia la base di laurea.', 'Add the exams you still have to take with the expected grade to see how the graduation base changes.', 'Fügen Sie die noch ausstehenden Prüfungen mit der erwarteten Note hinzu, um die Veränderung der Abschlussbasis zu sehen.', 'Ajoutez les examens restants avec la note attendue pour voir l’évolution de la base de diplôme.'],
            'UNI.UI.sim.missing' => ['Mancano {credits} crediti per la laurea.', '{credits} credits are still missing for graduation.', 'Für den Abschluss fehlen noch {credits} Kreditpunkte.', 'Il manque encore {credits} crédits pour le diplôme.'],
            'UNI.UI.sim.projected' => ['Simulato', 'Simulated', 'Simuliert', 'Simulé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function mobility(): array
    {
        return [
            'UNI.UI.mobility.subtitle' => ['Erasmus+ e SEMP: learning agreement online, Transcript of Records e riconoscimento con conversione dei voti ECTS.', 'Erasmus+ and SEMP: online learning agreement, Transcript of Records and recognition with ECTS grade conversion.', 'Erasmus+ und SEMP: Online-Learning-Agreement, Transcript of Records und Anerkennung mit Umrechnung der ECTS-Noten.', 'Erasmus+ et SEMP : learning agreement en ligne, Transcript of Records et reconnaissance avec conversion des notes ECTS.'],
            'UNI.UI.mobility.addCourse' => ['Aggiungi insegnamento ospitante', 'Add host course', 'Gastkurs hinzufügen', 'Ajouter un cours d’accueil'],
            'UNI.UI.mobility.ectsGrade' => ['Voto ECTS', 'ECTS grade', 'ECTS-Note', 'Note ECTS'],
            'UNI.UI.mobility.end' => ['Fine', 'End', 'Ende', 'Fin'],
            'UNI.UI.mobility.homeCourse' => ['Insegnamento riconosciuto', 'Recognised course', 'Anerkannte Lehrveranstaltung', 'Cours reconnu'],
            'UNI.UI.mobility.host' => ['Ateneo ospitante', 'Host institution', 'Gasthochschule', 'Établissement d’accueil'],
            'UNI.UI.mobility.hostCode' => ['Codice ospitante', 'Host code', 'Code der Gasthochschule', 'Code d’accueil'],
            'UNI.UI.mobility.hostCourse' => ['Insegnamento ospitante', 'Host course', 'Gastkurs', 'Cours d’accueil'],
            'UNI.UI.mobility.ola' => ['Learning agreement (OLA)', 'Learning agreement (OLA)', 'Learning Agreement (OLA)', 'Learning agreement (OLA)'],
            'UNI.UI.mobility.olaHint' => ['Associa ogni insegnamento dell’ateneo ospitante a un insegnamento del tuo corso di studio.', 'Map each course of the host institution to a course of your study programme.', 'Ordnen Sie jede Lehrveranstaltung der Gasthochschule einer Lehrveranstaltung Ihres Studiengangs zu.', 'Associez chaque cours de l’établissement d’accueil à un cours de votre cursus.'],
            'UNI.UI.mobility.propose' => ['Nuova proposta di mobilità', 'New mobility proposal', 'Neuer Mobilitätsantrag', 'Nouvelle demande de mobilité'],
            'UNI.UI.mobility.recognize' => ['Riconosci i crediti', 'Recognise credits', 'Kreditpunkte anerkennen', 'Reconnaître les crédits'],
            'UNI.UI.mobility.result' => ['Esito del riconoscimento', 'Recognition result', 'Ergebnis der Anerkennung', 'Résultat de la reconnaissance'],
            'UNI.UI.mobility.skipped.not_in_learning_agreement' => ['Non previsto dal learning agreement', 'Not part of the learning agreement', 'Nicht im Learning Agreement enthalten', 'Absent du learning agreement'],
            'UNI.UI.mobility.skipped.failed' => ['Voto non sufficiente', 'Failing grade', 'Nicht bestanden', 'Note insuffisante'],
            'UNI.UI.mobility.skipped.already_recorded' => ['Già registrato in carriera', 'Already recorded in the career', 'Bereits in der Laufbahn erfasst', 'Déjà enregistré dans le parcours'],
            'UNI.UI.mobility.start' => ['Inizio', 'Start', 'Beginn', 'Début'],
            'UNI.UI.mobility.tor' => ['Transcript of Records (ToR)', 'Transcript of Records (ToR)', 'Transcript of Records (ToR)', 'Transcript of Records (ToR)'],
            'UNI.UI.mobility.torHint' => ['Inserisci i crediti e il voto ECTS ottenuti presso l’ateneo ospitante per ogni insegnamento.', 'Enter the credits and the ECTS grade obtained at the host institution for each course.', 'Erfassen Sie für jede Lehrveranstaltung die an der Gasthochschule erworbenen Kreditpunkte und die ECTS-Note.', 'Saisissez pour chaque cours les crédits et la note ECTS obtenus dans l’établissement d’accueil.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function graduation(): array
    {
        return [
            'UNI.UI.graduation.subtitle' => ['Richiesta di tesi, antiplagio, deposito PDF/A, seduta di laurea, Diploma Supplement bilingue e Open Badge.', 'Thesis request, plagiarism check, PDF/A deposit, graduation session, bilingual Diploma Supplement and Open Badge.', 'Antrag auf Abschlussarbeit, Plagiatsprüfung, PDF/A-Hinterlegung, Abschlusssitzung, zweisprachiges Diploma Supplement und Open Badge.', 'Demande de mémoire, contrôle antiplagiat, dépôt PDF/A, séance de diplôme, Diploma Supplement bilingue et Open Badge.'],
            'UNI.UI.graduation.action.approve' => ['Approva (relatore)', 'Approve (supervisor)', 'Genehmigen (Betreuung)', 'Approuver (directeur)'],
            'UNI.UI.graduation.action.plagiarism' => ['Registra l’antiplagio', 'Record plagiarism check', 'Plagiatsprüfung erfassen', 'Enregistrer l’antiplagiat'],
            'UNI.UI.graduation.action.deposit' => ['Deposita il PDF/A', 'Deposit the PDF/A', 'PDF/A hinterlegen', 'Déposer le PDF/A'],
            'UNI.UI.graduation.action.schedule' => ['Fissa la seduta di laurea', 'Schedule the graduation session', 'Abschlusssitzung festlegen', 'Fixer la séance de diplôme'],
            'UNI.UI.graduation.action.graduate' => ['Proclama la laurea', 'Confer the degree', 'Abschluss verleihen', 'Conférer le diplôme'],
            'UNI.UI.graduation.badgeDownloaded' => ['Open Badge scaricato.', 'Open Badge downloaded.', 'Open Badge heruntergeladen.', 'Open Badge téléchargé.'],
            'UNI.UI.graduation.bonus' => ['Bonus della commissione (punti)', 'Commission bonus (points)', 'Bonus der Kommission (Punkte)', 'Bonus de la commission (points)'],
            'UNI.UI.graduation.coSupervisor' => ['Correlatore', 'Co-supervisor', 'Zweitbetreuung', 'Codirecteur'],
            'UNI.UI.graduation.credentialHash' => ['Impronta della credenziale verificabile', 'Verifiable credential hash', 'Hash der überprüfbaren Bescheinigung', 'Empreinte de l’attestation vérifiable'],
            'UNI.UI.graduation.date' => ['Data di laurea', 'Graduation date', 'Abschlussdatum', 'Date du diplôme'],
            'UNI.UI.graduation.deposit' => ['Deposito della tesi', 'Thesis deposit', 'Hinterlegung der Abschlussarbeit', 'Dépôt du mémoire'],
            'UNI.UI.graduation.depositHint' => ['Carica la tesi in formato PDF/A: il file viene sigillato con la sua impronta SHA-256.', 'Upload the thesis as a PDF/A file: the file is sealed with its SHA-256 hash.', 'Laden Sie die Abschlussarbeit als PDF/A hoch: Die Datei wird mit ihrem SHA-256-Hash versiegelt.', 'Téléversez le mémoire au format PDF/A : le fichier est scellé avec son empreinte SHA-256.'],
            'UNI.UI.graduation.downloadHtml' => ['Scarica HTML', 'Download HTML', 'HTML herunterladen', 'Télécharger le HTML'],
            'UNI.UI.graduation.finalGrade' => ['Voto finale', 'Final grade', 'Abschlussnote', 'Note finale'],
            'UNI.UI.graduation.lang.it' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'UNI.UI.graduation.lang.de' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'UNI.UI.graduation.lang.fr' => ['Francese', 'French', 'Französisch', 'Français'],
            'UNI.UI.graduation.language' => ['Lingua principale del Diploma Supplement', 'Primary language of the Diploma Supplement', 'Hauptsprache des Diploma Supplement', 'Langue principale du Diploma Supplement'],
            'UNI.UI.graduation.laude' => ['Lode', 'Honours', 'Auszeichnung', 'Mention'],
            'UNI.UI.graduation.openBadge' => ['Open Badge', 'Open Badge', 'Open Badge', 'Open Badge'],
            'UNI.UI.graduation.plagiarism' => ['Controllo antiplagio', 'Plagiarism check', 'Plagiatsprüfung', 'Contrôle antiplagiat'],
            'UNI.UI.graduation.plagiarismHint' => ['Il deposito è consentito solo con una similarità massima del {max}%.', 'The deposit is allowed only with a similarity of at most {max}%.', 'Die Hinterlegung ist nur bei einer Ähnlichkeit von höchstens {max}% erlaubt.', 'Le dépôt n’est autorisé qu’avec une similarité d’au plus {max} %.'],
            'UNI.UI.graduation.request' => ['Richiedi la tesi', 'Request a thesis', 'Abschlussarbeit beantragen', 'Demander un mémoire'],
            'UNI.UI.graduation.session' => ['Seduta di laurea', 'Graduation session', 'Abschlusssitzung', 'Séance de diplôme'],
            'UNI.UI.graduation.similarity' => ['Similarità (%)', 'Similarity (%)', 'Ähnlichkeit (%)', 'Similarité (%)'],
            'UNI.UI.graduation.stampDuty' => ['Autorizzazione all’imposta di bollo virtuale', 'Virtual stamp duty authorisation', 'Bewilligung der virtuellen Stempelsteuer', 'Autorisation du droit de timbre virtuel'],
            'UNI.UI.graduation.supplement' => ['Diploma Supplement', 'Diploma Supplement', 'Diploma Supplement', 'Diploma Supplement'],
            'UNI.UI.graduation.supplementDownloaded' => ['Diploma Supplement scaricato.', 'Diploma Supplement downloaded.', 'Diploma Supplement heruntergeladen.', 'Diploma Supplement téléchargé.'],
            'UNI.UI.graduation.thesisGrade' => ['Voto della tesi', 'Thesis grade', 'Note der Abschlussarbeit', 'Note du mémoire'],
            'UNI.UI.graduation.title' => ['Titolo della tesi', 'Thesis title', 'Titel der Abschlussarbeit', 'Titre du mémoire'],
        ];
    }
}
