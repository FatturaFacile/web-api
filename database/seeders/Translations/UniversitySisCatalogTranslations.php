<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalog texts of the university student information system (Mod 400): the labels of the enumerations (UNI.V.*), the study plan diagnostics (UNI.DIAG.*),
 * the exam booking eligibility reasons (UNI.ELIGIBILITY.*), the fee notes (UNI.FEE_NOTE.*) and the API messages and errors (UNI.MSG.* and UNI.ERR.*, taken
 * from lang/{locale}/university_sis.php). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text
 * fr-CH. Legal and regulatory acronyms (ISEE-U, CIU, FHV, PagoPA, QR-bill, ANS-MUR, SIUS, SHIS, ANVUR, FEQ, CFU, ECTS, TAF, SEMP, OLA, ToR) stay untranslated.
 * Placeholders are written {name}. The UI texts (UNI.UI.*, NAV.UNIVERSITY*) are in UniversitySisUiFrontendTranslations.
 */
final class UniversitySisCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::enumerations(),
            self::diagnostics(),
            self::eligibility(),
            self::feeNotes(),
            self::misc(),
        );
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = self::index($locale);
        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        $lang = require lang_path($locale.'/university_sis.php');

        foreach (['messages' => 'UNI.MSG.', 'errors' => 'UNI.ERR.'] as $group => $prefix) {
            foreach ($lang[$group] as $code => $text) {
                $resolved[$prefix.$code] = (string) $text;
            }
        }

        return $resolved;
    }

    private static function index(string $locale): int
    {
        return match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };
    }

    /**
     * @param  array<string, array{0: string, 1: string, 2: string, 3: string}>  $items
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function prefixed(string $prefix, array $items): array
    {
        $result = [];

        foreach ($items as $key => $tuple) {
            $result[$prefix.$key] = $tuple;
        }

        return $result;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return array_merge(
            self::prefixed('UNI.V.DEGREE_LEVEL.', [
                'bachelor' => ['Laurea / Bachelor', 'Bachelor', 'Bachelor', 'Bachelor'],
                'master' => ['Laurea magistrale / Master', 'Master', 'Master', 'Master'],
                'single_cycle_master' => ['Laurea magistrale a ciclo unico', 'Single-cycle Master', 'Master mit einem Zyklus', 'Master à cycle unique'],
                'its_academy' => ['ITS Academy', 'ITS Academy', 'ITS Academy', 'ITS Academy'],
                'afam' => ['AFAM', 'AFAM', 'AFAM', 'AFAM'],
                'master_postgraduate' => ['Master universitario', 'Postgraduate Master', 'Weiterbildungs-Master', 'Master de formation continue'],
                'phd' => ['Dottorato di ricerca', 'PhD', 'Doktorat', 'Doctorat'],
            ]),
            self::prefixed('UNI.V.JURISDICTION.', [
                'IT' => ['Italia (CFU, 18-30, ISEE-U)', 'Italy (CFU, 18-30, ISEE-U)', 'Italien (CFU, 18-30, ISEE-U)', 'Italie (CFU, 18-30, ISEE-U)'],
                'CH' => ['Svizzera (ECTS, 1-6, CIU/FHV)', 'Switzerland (ECTS, 1-6, CIU/FHV)', 'Schweiz (ECTS, 1-6, CIU/FHV)', 'Suisse (ECTS, 1-6, CIU/FHV)'],
            ]),
            self::prefixed('UNI.V.GRADE_SCALE.', [
                'IT_30_110' => ['18-30 e lode, laurea in 110', '18-30 with honours, degree on 110', '18-30 mit Auszeichnung, Abschluss auf 110', '18-30 avec mention, diplôme sur 110'],
                'CH_1_6' => ['1.0-6.0 (sufficienza 4.0)', '1.0-6.0 (pass mark 4.0)', '1.0-6.0 (Bestehensgrenze 4.0)', '1.0-6.0 (note de réussite 4.0)'],
            ]),
            self::prefixed('UNI.V.CATEGORY.', [
                'TAF_A' => ['TAF A – Attività di base', 'TAF A – Basic activities', 'TAF A – Basisaktivitäten', 'TAF A – Activités de base'],
                'TAF_B' => ['TAF B – Attività caratterizzanti', 'TAF B – Characterizing activities', 'TAF B – Charakterisierende Aktivitäten', 'TAF B – Activités caractérisantes'],
                'TAF_C' => ['TAF C – Attività affini o integrative', 'TAF C – Related or supplementary activities', 'TAF C – Verwandte oder ergänzende Aktivitäten', 'TAF C – Activités connexes ou complémentaires'],
                'TAF_D' => ['TAF D – A scelta dello studente', 'TAF D – Student’s choice', 'TAF D – Wahl der Studierenden', 'TAF D – Au choix de l’étudiant'],
                'TAF_E' => ['TAF E – Prova finale e lingua straniera', 'TAF E – Final exam and foreign language', 'TAF E – Abschlussprüfung und Fremdsprache', 'TAF E – Examen final et langue étrangère'],
                'TAF_F' => ['TAF F – Altre attività (tirocini, abilità)', 'TAF F – Other activities (internships, skills)', 'TAF F – Weitere Aktivitäten (Praktika, Fertigkeiten)', 'TAF F – Autres activités (stages, compétences)'],
                'CORE' => ['Core (insegnamenti fondamentali)', 'Core', 'Core (Kernmodule)', 'Core (modules fondamentaux)'],
                'MAJOR' => ['Major (indirizzo)', 'Major', 'Major (Vertiefung)', 'Major (approfondissement)'],
                'MINOR' => ['Minor (area complementare)', 'Minor', 'Minor (Nebenfach)', 'Minor (domaine complémentaire)'],
                'ELECTIVE' => ['Elective (a scelta)', 'Elective', 'Wahlmodule', 'Cours à option'],
            ]),
            self::prefixed('UNI.V.PREREQ_RULE.', [
                'blocking_pass' => ['Bloccante: esame superato', 'Blocking: exam passed', 'Blockierend: Prüfung bestanden', 'Bloquant : examen réussi'],
                'attendance_only' => ['Solo frequenza', 'Attendance only', 'Nur Besuch', 'Fréquentation seulement'],
            ]),
            self::prefixed('UNI.V.ENROLLMENT.', [
                'pre_enrolled' => ['Preiscritto', 'Pre-enrolled', 'Voranmeldung', 'Pré-inscrit'],
                'admission_ranked' => ['Ammesso in graduatoria', 'Admitted by ranking', 'Zugelassen nach Rangliste', 'Admis par classement'],
                'active_in_course' => ['Iscritto in corso', 'Active in course', 'Aktiv in der Regelstudienzeit', 'Actif dans la durée normale'],
                'out_of_course' => ['Fuori corso', 'Out of course', 'Über der Regelstudienzeit', 'Hors délai'],
                'repeating' => ['Ripetente', 'Repeating', 'Repetierend', 'Redoublant'],
                'transferred' => ['Trasferito', 'Transferred', 'Gewechselt', 'Transféré'],
                'suspended' => ['Sospeso', 'Suspended', 'Beurlaubt', 'Suspendu'],
                'withdrawn' => ['Rinunciatario', 'Withdrawn', 'Exmatrikuliert (Rückzug)', 'Démissionnaire'],
                'graduated' => ['Laureato', 'Graduated', 'Abgeschlossen', 'Diplômé'],
            ]),
            self::prefixed('UNI.V.CAREER_EVENT.', [
                'pre_enrollment' => ['Preiscrizione', 'Pre-enrollment', 'Voranmeldung', 'Pré-inscription'],
                'admission_ranked' => ['Ammissione in graduatoria', 'Admission ranking', 'Zulassung nach Rangliste', 'Admission par classement'],
                'matriculation' => ['Immatricolazione', 'Matriculation', 'Immatrikulation', 'Immatriculation'],
                'annual_renewal' => ['Rinnovo annuale', 'Annual renewal', 'Jährliche Rückmeldung', 'Renouvellement annuel'],
                'course_switch' => ['Passaggio di corso', 'Course switch', 'Studiengangwechsel', 'Changement de programme'],
                'incoming_transfer' => ['Trasferimento in ingresso', 'Incoming transfer', 'Eingehender Wechsel', 'Transfert entrant'],
                'outgoing_transfer' => ['Trasferimento in uscita', 'Outgoing transfer', 'Ausgehender Wechsel', 'Transfert sortant'],
                'suspension' => ['Sospensione', 'Suspension', 'Beurlaubung', 'Suspension'],
                'resumption' => ['Ripresa', 'Resumption', 'Wiederaufnahme', 'Reprise'],
                'withdrawal' => ['Rinuncia agli studi', 'Withdrawal', 'Studienabbruch', 'Abandon des études'],
                'graduation' => ['Conseguimento del titolo', 'Graduation', 'Abschluss', 'Obtention du diplôme'],
                'status_change' => ['Cambio di stato', 'Status change', 'Statuswechsel', 'Changement de statut'],
            ]),
            self::prefixed('UNI.V.PLAN_STATUS.', [
                'draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'submitted' => ['Inviato', 'Submitted', 'Eingereicht', 'Soumis'],
                'approved' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
                'rejected' => ['Respinto', 'Rejected', 'Abgelehnt', 'Refusé'],
            ]),
            self::prefixed('UNI.V.TUITION_REGIME.', [
                'IT_ISEE_U' => ['Italia – ISEE-U e PagoPA', 'Italy – ISEE-U and PagoPA', 'Italien – ISEE-U und PagoPA', 'Italie – ISEE-U et PagoPA'],
                'CH_CIU_FHV' => ['Svizzera – CIU/FHV e QR-bill', 'Switzerland – CIU/FHV and QR-bill', 'Schweiz – CIU/FHV und QR-Rechnung', 'Suisse – CIU/FHV et QR-facture'],
            ]),
            self::prefixed('UNI.V.FEE_COMPONENT.', [
                'tuition' => ['Contributo onnicomprensivo', 'Tuition', 'Studiengebühr', 'Frais de scolarité'],
                'regional_tax' => ['Tassa regionale DSU', 'Regional DSU tax', 'Regionale DSU-Abgabe', 'Taxe régionale DSU'],
                'stamp_duty' => ['Imposta di bollo', 'Stamp duty', 'Stempelsteuer', 'Droit de timbre'],
                'semester_fee' => ['Tassa semestrale', 'Semester fee', 'Semestergebühr', 'Taxe semestrielle'],
                'admin_fee' => ['Tassa amministrativa', 'Administrative fee', 'Verwaltungsgebühr', 'Taxe administrative'],
                'ciu_contribution' => ['Contributo intercantonale CIU/FHV', 'CIU/FHV intercantonal contribution', 'Interkantonaler Beitrag IUV/FHV', 'Contribution intercantonale AIU/AHES'],
            ]),
            self::prefixed('UNI.V.PAYMENT_STATUS.', [
                'pending' => ['Da pagare', 'Pending', 'Offen', 'À payer'],
                'paid' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
                'overdue' => ['Scaduta (morosità)', 'Overdue (administrative hold)', 'Überfällig (Sperre)', 'En retard (blocage)'],
                'cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            ]),
            self::prefixed('UNI.V.SESSION_STATUS.', [
                'open_booking' => ['Prenotazioni aperte', 'Booking open', 'Anmeldung offen', 'Inscriptions ouvertes'],
                'closed_booking' => ['Prenotazioni chiuse', 'Booking closed', 'Anmeldung geschlossen', 'Inscriptions closes'],
                'grades_published' => ['Voti pubblicati', 'Grades published', 'Noten veröffentlicht', 'Notes publiées'],
                'minutes_closed_feq' => ['Verbale chiuso con FEQ', 'Minutes closed with FEQ', 'Protokoll mit FEQ geschlossen', 'Procès-verbal clos avec FEQ'],
            ]),
            self::prefixed('UNI.V.BOOKING_STATUS.', [
                'booked' => ['Prenotato', 'Booked', 'Angemeldet', 'Inscrit'],
                'graded' => ['Valutato', 'Graded', 'Benotet', 'Noté'],
                'closed' => ['Chiuso', 'Closed', 'Abgeschlossen', 'Clos'],
                'cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            ]),
            self::prefixed('UNI.V.STUDENT_DECISION.', [
                'pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
                'accepted' => ['Accettato', 'Accepted', 'Akzeptiert', 'Accepté'],
                'rejected' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],
                'auto_accepted_silent_consent' => ['Accettato per silenzio-assenso', 'Auto-accepted (silent consent)', 'Stillschweigend akzeptiert', 'Accepté par consentement tacite'],
            ]),
            self::prefixed('UNI.V.TRANSCRIPT_ORIGIN.', [
                'exam_minutes' => ['Verbale d’esame', 'Exam minutes', 'Prüfungsprotokoll', 'Procès-verbal d’examen'],
                'transfer_validation' => ['Convalida da trasferimento', 'Transfer validation', 'Anrechnung bei Wechsel', 'Validation de transfert'],
                'erasmus_semp_recognition' => ['Riconoscimento Erasmus+/SEMP', 'Erasmus+/SEMP recognition', 'Anerkennung Erasmus+/SEMP', 'Reconnaissance Erasmus+/SEMP'],
            ]),
            self::prefixed('UNI.V.MOBILITY_PROGRAMME.', [
                'ERASMUS_PLUS' => ['Erasmus+', 'Erasmus+', 'Erasmus+', 'Erasmus+'],
                'SEMP_CH' => ['SEMP (Svizzera)', 'SEMP (Switzerland)', 'SEMP (Schweiz)', 'SEMP (Suisse)'],
            ]),
            self::prefixed('UNI.V.MOBILITY_STATUS.', [
                'draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'submitted' => ['Inviato', 'Submitted', 'Eingereicht', 'Soumis'],
                'approved' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
                'rejected' => ['Respinto', 'Rejected', 'Abgelehnt', 'Refusé'],
                'ongoing' => ['In corso', 'Ongoing', 'Laufend', 'En cours'],
                'completed' => ['Concluso', 'Completed', 'Abgeschlossen', 'Terminé'],
            ]),
            self::prefixed('UNI.V.THESIS_STATUS.', [
                'requested' => ['Tesi richiesta', 'Thesis requested', 'Arbeit beantragt', 'Mémoire demandé'],
                'supervisor_approved' => ['Approvata dal relatore', 'Approved by the supervisor', 'Von der Betreuung genehmigt', 'Approuvé par le directeur'],
                'deposited' => ['Depositata (PDF/A)', 'Deposited (PDF/A)', 'Hinterlegt (PDF/A)', 'Déposé (PDF/A)'],
                'scheduled' => ['Seduta fissata', 'Session scheduled', 'Termin festgelegt', 'Séance fixée'],
                'graduated' => ['Laureato', 'Graduated', 'Abgeschlossen', 'Diplômé'],
            ]),
            self::prefixed('UNI.V.ECTS_GRADE.', [
                'A' => ['A – Eccellente (primo 10%)', 'A – Excellent (top 10%)', 'A – Ausgezeichnet (obere 10%)', 'A – Excellent (10 % supérieurs)'],
                'B' => ['B – Molto buono (successivo 25%)', 'B – Very good (next 25%)', 'B – Sehr gut (nächste 25%)', 'B – Très bien (25 % suivants)'],
                'C' => ['C – Buono (successivo 30%)', 'C – Good (next 30%)', 'C – Gut (nächste 30%)', 'C – Bien (30 % suivants)'],
                'D' => ['D – Soddisfacente (successivo 25%)', 'D – Satisfactory (next 25%)', 'D – Befriedigend (nächste 25%)', 'D – Satisfaisant (25 % suivants)'],
                'E' => ['E – Sufficiente (ultimo 10%)', 'E – Sufficient (last 10%)', 'E – Ausreichend (letzte 10%)', 'E – Suffisant (10 % derniers)'],
                'F' => ['F – Insufficiente', 'F – Fail', 'F – Nicht bestanden', 'F – Insuffisant'],
            ]),
            self::prefixed('UNI.V.EXPORT_KIND.', [
                'ans_mur' => ['ANS-MUR – Anagrafe nazionale degli studenti', 'ANS-MUR – National student registry', 'ANS-MUR – Nationales Studierendenregister', 'ANS-MUR – Registre national des étudiants'],
                'precompilato_730' => ['730 precompilato – spese di istruzione universitaria', '730 precompilato – university expenses', '730 precompilato – Universitätsausgaben', '730 précomplété – frais universitaires'],
                'sius_shis' => ['SIUS / SHIS – statistica federale UST/BFS', 'SIUS / SHIS – federal statistics UST/BFS', 'SIUS / SHIS – Bundesstatistik BFS', 'SIUS / SHIS – statistique fédérale OFS'],
                'ciu_invoice' => ['Fattura intercantonale CIU/FHV', 'CIU/FHV intercantonal invoice', 'Interkantonale Rechnung IUV/FHV', 'Facture intercantonale AIU/AHES'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function diagnostics(): array
    {
        return self::prefixed('UNI.DIAG.', [
            'unknown_course' => ['Insegnamento sconosciuto: {course}.', 'Unknown course: {course}.', 'Unbekannte Lehrveranstaltung: {course}.', 'Cours inconnu : {course}.'],
            'total_credits_below_required' => ['Crediti totali {credits} inferiori ai {required} richiesti.', 'Total credits {credits} are below the {required} required.', 'Gesamtkredite {credits} liegen unter den erforderlichen {required}.', 'Crédits totaux {credits} inférieurs aux {required} requis.'],
            'total_credits_exceeds_limit' => ['Crediti totali {credits} oltre il limite di {limit}.', 'Total credits {credits} exceed the limit of {limit}.', 'Gesamtkredite {credits} überschreiten das Limit von {limit}.', 'Crédits totaux {credits} supérieurs à la limite de {limit}.'],
            'category_below_minimum' => ['{category}: {credits} crediti, minimo {min}.', '{category}: {credits} credits, minimum {min}.', '{category}: {credits} Kredite, Minimum {min}.', '{category} : {credits} crédits, minimum {min}.'],
            'category_above_maximum' => ['{category}: {credits} crediti, massimo {max}.', '{category}: {credits} credits, maximum {max}.', '{category}: {credits} Kredite, Maximum {max}.', '{category} : {credits} crédits, maximum {max}.'],
            'mandatory_course_missing' => ['Insegnamento obbligatorio mancante: {code}.', 'Mandatory course missing: {code}.', 'Pflichtmodul fehlt: {code}.', 'Cours obligatoire manquant : {code}.'],
            'prerequisite_not_in_plan' => ['{code} richiede {prerequisite}, che non è nel piano né superato.', '{code} requires {prerequisite}, which is neither in the plan nor passed.', '{code} setzt {prerequisite} voraus, das weder im Plan noch bestanden ist.', '{code} exige {prerequisite}, qui n’est ni dans le plan ni réussi.'],
            'prerequisite_scheduled_later' => ['{prerequisite} è previsto in un anno successivo a {code}.', '{prerequisite} is scheduled in a later year than {code}.', '{prerequisite} ist in einem späteren Jahr als {code} vorgesehen.', '{prerequisite} est prévu une année après {code}.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function eligibility(): array
    {
        return array_merge(
            self::prefixed('UNI.ELIGIBILITY.', [
                'study_plan.title' => ['Piano di studio approvato', 'Approved study plan', 'Genehmigter Studienplan', 'Plan d’études approuvé'],
                'prerequisites.title' => ['Propedeuticità superate', 'Prerequisites passed', 'Voraussetzungen bestanden', 'Prérequis réussis'],
                'tuition_regularity.title' => ['Regolarità delle tasse', 'Tuition regularity', 'Gebührenregelmässigkeit', 'Régularité des taxes'],
                'anvur_survey.title' => ['Valutazione della didattica ANVUR', 'ANVUR teaching evaluation', 'ANVUR-Lehrevaluation', 'Évaluation de l’enseignement ANVUR'],
                'study_plan.course_not_in_approved_plan' => ['L’insegnamento non è in un piano di studio approvato.', 'The course is not in an approved study plan.', 'Die Lehrveranstaltung ist in keinem genehmigten Studienplan.', 'Le cours ne figure dans aucun plan d’études approuvé.'],
                'prerequisites.prerequisites_not_passed' => ['Prima devi superare: {courses}.', 'You must first pass: {courses}.', 'Zuerst müssen Sie bestehen: {courses}.', 'Vous devez d’abord réussir : {courses}.'],
                'tuition_regularity.overdue_installments' => ['Hai {count} rata/e scaduta/e: regolarizza il pagamento per sbloccare le prenotazioni.', 'You have {count} overdue installment(s): settle them to unlock bookings.', 'Sie haben {count} überfällige Rate(n): Begleichen Sie sie, um Anmeldungen freizuschalten.', 'Vous avez {count} échéance(s) en retard : réglez-les pour débloquer les inscriptions.'],
                'anvur_survey.survey_not_completed' => ['Compila il questionario anonimo di valutazione della didattica di questo insegnamento.', 'Complete the anonymous teaching evaluation of this course.', 'Füllen Sie die anonyme Lehrevaluation dieser Lehrveranstaltung aus.', 'Remplissez l’évaluation anonyme de l’enseignement de ce cours.'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function feeNotes(): array
    {
        return self::prefixed('UNI.FEE_NOTE.', [
            'dsu_scholarship_exempt' => ['Esonero totale per borsa di studio DSU.', 'Full exemption for a DSU scholarship.', 'Vollständige Befreiung wegen DSU-Stipendium.', 'Exonération totale pour bourse DSU.'],
            'isee_missing_maximum_applied' => ['ISEE-U non presentato: applicato il contributo massimo.', 'ISEE-U not submitted: the maximum contribution applies.', 'ISEE-U nicht eingereicht: Der Höchstbetrag wird angewendet.', 'ISEE-U non présenté : la contribution maximale s’applique.'],
            'no_tax_area' => ['No Tax Area: contributo azzerato.', 'No Tax Area: contribution waived.', 'No Tax Area: Beitrag erlassen.', 'No Tax Area : contribution supprimée.'],
            'no_tax_area_merit_not_met' => ['No Tax Area non applicata: requisiti di merito (CFU al 10 agosto) non raggiunti.', 'No Tax Area not applied: merit requirement (CFU by 10 August) not met.', 'No Tax Area nicht angewendet: Leistungsanforderung (CFU bis 10. August) nicht erfüllt.', 'No Tax Area non appliquée : exigence de mérite (CFU au 10 août) non atteinte.'],
            'progressive_bracket' => ['Contributo calcolato per fascia ISEE-U.', 'Contribution calculated by ISEE-U bracket.', 'Beitrag nach ISEE-U-Stufe berechnet.', 'Contribution calculée par tranche ISEE-U.'],
            'merit_reduction' => ['Riduzione per merito applicata.', 'Merit reduction applied.', 'Leistungsermässigung angewendet.', 'Réduction au mérite appliquée.'],
            'domicile_cantonal' => ['Domicilio fiscale nel cantone della sede.', 'Fiscal domicile in the host canton.', 'Steuerdomizil im Standortkanton.', 'Domicile fiscal dans le canton du siège.'],
            'domicile_swiss' => ['Domicilio fiscale in un altro cantone svizzero.', 'Fiscal domicile in another Swiss canton.', 'Steuerdomizil in einem anderen Schweizer Kanton.', 'Domicile fiscal dans un autre canton suisse.'],
            'domicile_foreign' => ['Domicilio fiscale all’estero.', 'Foreign fiscal domicile.', 'Steuerdomizil im Ausland.', 'Domicile fiscal à l’étranger.'],
            'ciu_contribution_billed_to_canton' => ['Contributo CIU/FHV fatturato al cantone di origine.', 'CIU/FHV contribution billed to the canton of origin.', 'IUV/FHV-Beitrag dem Herkunftskanton in Rechnung gestellt.', 'Contribution AIU/AHES facturée au canton d’origine.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function misc(): array
    {
        return [
            'UNI.GRADE.PASS' => ['Idoneo', 'Pass', 'Bestanden', 'Réussi'],
            'UNI.GRADE.ABSENT' => ['Assente', 'Absent', 'Abwesend', 'Absent'],
            'UNI.GRADE.LAUDE' => ['Lode', 'Honours', 'Auszeichnung', 'Mention'],
        ];
    }
}
