<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the HCM dashboard page (`/hr/dashboard`) and of the monthly payroll reconciliation wizard
 * (`/hr/payroll-reconciliation`) that the texts of {@see HcmReconciliationFrontendTranslations} do not cover: menu and page
 * titles, the wizard steps, table columns, the labels of enumerated values and the error texts. Each entry is
 * [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Placeholders are written {name}. Zero key overlap with TranslationSeeder and the other frontend dictionaries.
 */
final class HcmDashboardFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.HR_DASHBOARD' => ['Dashboard HCM', 'HCM dashboard', 'HCM-Dashboard', 'Tableau de bord HCM'],
            'NAV.HR_PAYROLL_RECONCILIATION' => ['Quadratura paghe', 'Payroll reconciliation', 'Lohnabstimmung', 'Rapprochement de paie'],
            'PAGE_TITLE.HR_DASHBOARD' => ['Dashboard HCM', 'HCM dashboard', 'HCM-Dashboard', 'Tableau de bord HCM'],
            'PAGE_TITLE.HR_PAYROLL_RECONCILIATION' => ['Quadratura mensile delle paghe', 'Monthly payroll reconciliation', 'Monatliche Lohnabstimmung', 'Rapprochement mensuel de la paie'],

            'HCM_DASH.WINDOW_ARIA' => ['Periodo delle scadenze', 'Expiry window', 'Zeitfenster der Ablaufdaten', 'Fenêtre des échéances'],
            'HCM_DASH.AS_OF' => ['Situazione al {date}', 'As of {date}', 'Stand {date}', 'Situation au {date}'],
            'HCM_DASH.RETRY' => ['Riprova', 'Try again', 'Erneut versuchen', 'Réessayer'],
            'HCM_DASH.EMPTY' => ['Nessun dipendente registrato', 'No employees registered yet', 'Noch keine Mitarbeitenden erfasst', 'Aucun collaborateur enregistré'],
            'HCM_DASH.TRUNCATED' => ['Mostrati {shown} di {total}', 'Showing {shown} of {total}', '{shown} von {total} angezeigt', '{shown} affichés sur {total}'],
            'HCM_DASH.NO_DEPARTMENT' => ['Senza reparto', 'No department', 'Ohne Abteilung', 'Sans département'],
            'HCM_DASH.UNKNOWN_EMPLOYEE' => ['Dipendente sconosciuto', 'Unknown employee', 'Unbekannte Person', 'Collaborateur inconnu'],
            'HCM_DASH.OVERDUE_DAYS' => ['Scaduto da {days} giorni', 'Overdue by {days} days', '{days} Tage überfällig', 'Échu depuis {days} jours'],
            'HCM_DASH.DAYS_WAITING' => ['In attesa da {days} giorni', 'Waiting {days} days', 'Wartet seit {days} Tagen', 'En attente depuis {days} jours'],
            'HCM_DASH.PAYROLL_MONTH' => ['Mese di paga {month}', 'Payroll month {month}', 'Lohnmonat {month}', 'Mois de paie {month}'],
            'HCM_DASH.VIEW_ALL' => ['Vedi tutti', 'View all', 'Alle anzeigen', 'Tout voir'],
            'HCM_DASH.OPEN_LEAVE_QUEUE' => ['Apri la coda di approvazione', 'Open the approval queue', 'Genehmigungsliste öffnen', 'Ouvrir la file d’approbation'],
            'HCM_DASH.COL_EMPLOYEE' => ['Dipendente', 'Employee', 'Mitarbeitende', 'Collaborateur'],
            'HCM_DASH.COL_TYPE' => ['Tipo', 'Type', 'Typ', 'Type'],
            'HCM_DASH.COL_HEADCOUNT' => ['Organico', 'Headcount', 'Bestand', 'Effectif'],
            'HCM_DASH.COL_DEPARTMENT' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'HCM_DASH.COL_END_DATE' => ['Scadenza', 'Ends on', 'Endet am', 'Échéance'],
            'HCM_DASH.COL_DAYS' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'HCM_DASH.COL_PERMIT_TYPE' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'HCM_DASH.COL_VALID_UNTIL' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'HCM_DASH.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'HCM_DASH.COL_ITEM' => ['Voce', 'Item', 'Eintrag', 'Élément'],
            'HCM_DASH.COL_DUE_DATE' => ['Scade il', 'Due on', 'Fällig am', 'Échéance le'],
            'HCM_DASH.COL_PERIOD' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'HCM_DASH.COL_WAITING' => ['Attesa', 'Waiting', 'Wartezeit', 'Attente'],

            'HCM_DASH.EMPLOYMENT_FULL_TIME' => ['Tempo pieno', 'Full time', 'Vollzeit', 'Plein temps'],
            'HCM_DASH.EMPLOYMENT_PART_TIME' => ['Tempo parziale', 'Part time', 'Teilzeit', 'Temps partiel'],
            'HCM_DASH.EMPLOYMENT_CONTRACTOR' => ['Collaboratore', 'Contractor', 'Auftragnehmende', 'Prestataire'],
            'HCM_DASH.EMPLOYMENT_APPRENTICE' => ['Apprendista', 'Apprentice', 'Lernende', 'Apprenti'],
            'HCM_DASH.EMPLOYMENT_SEASONAL' => ['Stagionale', 'Seasonal', 'Saisonal', 'Saisonnier'],
            'HCM_DASH.EMPLOYMENT_OTHER' => ['Altro', 'Other', 'Andere', 'Autre'],
            'HCM_DASH.CONTRACT_PERMANENT' => ['Tempo indeterminato', 'Permanent', 'Unbefristet', 'Durée indéterminée'],
            'HCM_DASH.CONTRACT_FIXED_TERM' => ['Tempo determinato', 'Fixed term', 'Befristet', 'Durée déterminée'],
            'HCM_DASH.CONTRACT_APPRENTICESHIP' => ['Apprendistato', 'Apprenticeship', 'Lehrvertrag', 'Apprentissage'],
            'HCM_DASH.CONTRACT_CONTRACTOR' => ['Collaborazione', 'Contractor', 'Auftragsverhältnis', 'Mandat'],
            'HCM_DASH.CONTRACT_INTERNSHIP' => ['Tirocinio', 'Internship', 'Praktikum', 'Stage'],
            'HCM_DASH.CONTRACT_OTHER' => ['Altro contratto', 'Other contract', 'Anderer Vertrag', 'Autre contrat'],
            'HCM_DASH.PERMIT_EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'HCM_DASH.PERMIT_EXPIRING' => ['In scadenza', 'Expiring', 'Läuft ab', 'Bientôt expiré'],
            'HCM_DASH.PERMIT_VALIDITY_MISSING' => ['Validità mancante', 'Validity missing', 'Gültigkeit fehlt', 'Validité manquante'],
            'HCM_DASH.SUBJECT_MEDICAL_VISIT' => ['Visita medica', 'Medical visit', 'Arbeitsmedizinische Untersuchung', 'Visite médicale'],
            'HCM_DASH.SUBJECT_APPOINTMENT' => ['Nomina sicurezza', 'Safety appointment', 'Sicherheitsbeauftragung', 'Désignation sécurité'],
            'HCM_DASH.SUBJECT_CERTIFICATE' => ['Certificato di sicurezza', 'Safety certificate', 'Sicherheitszertifikat', 'Certificat de sécurité'],

            'HCM_WIZ.STEPS_ARIA' => ['Fasi della quadratura', 'Reconciliation steps', 'Schritte der Abstimmung', 'Étapes du rapprochement'],
            'HCM_WIZ.STEP_PERIOD' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'HCM_WIZ.STEP_ANOMALIES' => ['Controllo anomalie', 'Anomaly check', 'Auffälligkeiten prüfen', 'Contrôle des anomalies'],
            'HCM_WIZ.STEP_LOCK' => ['Blocco', 'Lock', 'Sperren', 'Verrouillage'],
            'HCM_WIZ.STEP_EXPORT' => ['Esportazione', 'Export', 'Export', 'Exportation'],
            'HCM_WIZ.CHECK' => ['Controlla il mese', 'Check the month', 'Monat prüfen', 'Contrôler le mois'],
            'HCM_WIZ.NEXT' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'HCM_WIZ.BACK' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'HCM_WIZ.HOURS_WORKED' => ['Ore lavorate', 'Worked hours', 'Gearbeitete Stunden', 'Heures travaillées'],
            'HCM_WIZ.HOURS_CREDITED' => ['Ore accreditate', 'Credited hours', 'Gutgeschriebene Stunden', 'Heures créditées'],
            'HCM_WIZ.LOCK_CONFLICT' => ['Il mese è già bloccato', 'The month is already locked', 'Der Monat ist bereits gesperrt', 'Le mois est déjà verrouillé'],
            'HCM_WIZ.LOCK_REJECTED' => ['Il blocco è stato rifiutato: controlla le anomalie e il motivo', 'The lock was refused: check the anomalies and the reason', 'Die Sperrung wurde abgelehnt: Auffälligkeiten und Begründung prüfen', 'Le verrouillage a été refusé : vérifiez les anomalies et le motif'],
            'HCM_WIZ.LOCK_FAILED' => ['Impossibile bloccare il mese', 'The month could not be locked', 'Der Monat konnte nicht gesperrt werden', 'Le mois n’a pas pu être verrouillé'],
            'HCM_WIZ.EXPORT_DONE' => ['File esportato', 'File exported', 'Datei exportiert', 'Fichier exporté'],
            'HCM_WIZ.EXPORT_INVALID' => ['Formato o giurisdizione non validi', 'Invalid format or jurisdiction', 'Ungültiges Format oder ungültiger Rechtsraum', 'Format ou juridiction non valide'],
            'HCM_WIZ.EXPORT_FAILED' => ['Impossibile esportare il file', 'The file could not be exported', 'Die Datei konnte nicht exportiert werden', 'Le fichier n’a pas pu être exporté'],

            'HCM_WIZ.DETAIL_AT' => ['Ora', 'Time', 'Uhrzeit', 'Heure'],
            'HCM_WIZ.DETAIL_PLANNED_MINUTES' => ['Minuti pianificati', 'Planned minutes', 'Geplante Minuten', 'Minutes planifiées'],
            'HCM_WIZ.DETAIL_LEAVE_TYPE' => ['Tipo di assenza', 'Leave type', 'Abwesenheitsart', 'Type d’absence'],
            'HCM_WIZ.DETAIL_START_DATE' => ['Dal', 'From', 'Von', 'Du'],
            'HCM_WIZ.DETAIL_END_DATE' => ['Al', 'To', 'Bis', 'Au'],
            'HCM_WIZ.DETAIL_DAYS_WAITING' => ['Giorni di attesa', 'Days waiting', 'Wartetage', 'Jours d’attente'],
            'HCM_WIZ.DETAIL_OVERLAP_FROM' => ['Sovrapposizione dal', 'Overlap from', 'Überschneidung ab', 'Chevauchement dès'],
            'HCM_WIZ.DETAIL_OVERLAP_TO' => ['Sovrapposizione fino al', 'Overlap until', 'Überschneidung bis', 'Chevauchement jusqu’au'],
            'HCM_WIZ.DETAIL_DATES' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'HCM_WIZ.DETAIL_REST_MINUTES' => ['Riposo (min)', 'Rest (min)', 'Ruhezeit (Min.)', 'Repos (min)'],
            'HCM_WIZ.DETAIL_THRESHOLD_MINUTES' => ['Soglia (min)', 'Threshold (min)', 'Schwelle (Min.)', 'Seuil (min)'],
            'HCM_WIZ.DETAIL_RULE' => ['Norma', 'Rule', 'Vorschrift', 'Règle'],
            'HCM_WIZ.DETAIL_WEEK_START' => ['Settimana dal', 'Week starting', 'Woche ab', 'Semaine du'],
            'HCM_WIZ.DETAIL_WORKED_MINUTES' => ['Lavorati (min)', 'Worked (min)', 'Gearbeitet (Min.)', 'Travaillé (min)'],
            'HCM_WIZ.DETAIL_LEGAL_MAXIMUM_MINUTES' => ['Massimo di legge (min)', 'Legal maximum (min)', 'Gesetzliches Maximum (Min.)', 'Maximum légal (min)'],
            'HCM_WIZ.DETAIL_AVERAGE_WEEKLY_MINUTES' => ['Media settimanale (min)', 'Weekly average (min)', 'Wochendurchschnitt (Min.)', 'Moyenne hebdomadaire (min)'],
            'HCM_WIZ.DETAIL_LIMIT_MINUTES' => ['Limite (min)', 'Limit (min)', 'Grenze (Min.)', 'Limite (min)'],
            'HCM_WIZ.DETAIL_YEAR_MINUTES' => ['Totale annuo (min)', 'Year total (min)', 'Jahrestotal (Min.)', 'Total annuel (min)'],
            'HCM_WIZ.DETAIL_CAP_MINUTES' => ['Tetto (min)', 'Cap (min)', 'Obergrenze (Min.)', 'Plafond (min)'],
            'HCM_WIZ.DETAIL_SURPLUS_MINUTES' => ['Eccedenza (min)', 'Surplus (min)', 'Mehrzeit (Min.)', 'Excédent (min)'],
            'HCM_WIZ.DETAIL_RULE_CODE' => ['Regola di straordinario', 'Overtime rule', 'Überstundenregel', 'Règle d’heures supplémentaires'],
            'HCM_WIZ.DETAIL_MINUTES' => ['Minuti', 'Minutes', 'Minuten', 'Minutes'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'de' => 2,
            'fr' => 3,
            default => 1,
        };

        return array_map(static fn (array $values): string => $values[$index], self::definitions());
    }
}
