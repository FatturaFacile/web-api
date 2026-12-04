<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the monthly payroll reconciliation (quadratura) and of the HCM dashboard: the anomaly list with the labels of
 * every anomaly code, the payable-hours breakdown, the lock dialog with the acknowledged override, the exports and the
 * dashboard cards. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the
 * French text fr-CH. Placeholders are written {name}. The anomaly code labels are keyed HCM_RECON.ANOMALY_<code in upper case>.
 */
final class HcmReconciliationFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'HCM_RECON.NAV' => ['Quadratura paghe', 'Payroll reconciliation', 'Lohnabstimmung', 'Rapprochement de paie'],
            'HCM_RECON.TITLE' => ['Quadratura mensile delle presenze', 'Monthly attendance reconciliation', 'Monatliche Abstimmung der Zeiterfassung', 'Rapprochement mensuel des présences'],
            'HCM_RECON.LOAD_ERROR' => ['Impossibile caricare la quadratura', 'The reconciliation could not be loaded', 'Die Abstimmung konnte nicht geladen werden', 'Le rapprochement n’a pas pu être chargé'],
            'HCM_RECON.PERIOD' => ['Mese di paga', 'Payroll month', 'Lohnmonat', 'Mois de paie'],
            'HCM_RECON.STATUS_OPEN' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'HCM_RECON.STATUS_CLOSED' => ['Bloccato', 'Locked', 'Gesperrt', 'Verrouillé'],
            'HCM_RECON.STATUS_REOPENED' => ['Riaperto', 'Reopened', 'Wieder geöffnet', 'Rouvert'],
            'HCM_RECON.TAB_ANOMALIES' => ['Anomalie', 'Anomalies', 'Auffälligkeiten', 'Anomalies'],
            'HCM_RECON.TAB_HOURS' => ['Ore pagabili', 'Payable hours', 'Zahlbare Stunden', 'Heures payables'],
            'HCM_RECON.TAB_EXPORT' => ['Esportazione', 'Export', 'Export', 'Exportation'],
            'HCM_RECON.KPI_BLOCKING' => ['Anomalie bloccanti', 'Blocking anomalies', 'Blockierende Auffälligkeiten', 'Anomalies bloquantes'],
            'HCM_RECON.KPI_WARNING' => ['Avvisi', 'Warnings', 'Hinweise', 'Avertissements'],
            'HCM_RECON.KPI_EMPLOYEES' => ['Dipendenti', 'Employees', 'Mitarbeitende', 'Collaborateurs'],

            'HCM_RECON.SEVERITY_BLOCKING' => ['Bloccante', 'Blocking', 'Blockierend', 'Bloquant'],
            'HCM_RECON.SEVERITY_WARNING' => ['Avviso', 'Warning', 'Hinweis', 'Avertissement'],
            'HCM_RECON.FILTER_SEVERITY' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'HCM_RECON.FILTER_CODE' => ['Tipo di anomalia', 'Anomaly type', 'Art der Auffälligkeit', 'Type d’anomalie'],
            'HCM_RECON.FILTER_EMPLOYEE' => ['Dipendente', 'Employee', 'Mitarbeitende', 'Collaborateur'],
            'HCM_RECON.COL_DATE' => ['Giorno', 'Day', 'Tag', 'Jour'],
            'HCM_RECON.COL_DETAILS' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'HCM_RECON.NO_ANOMALIES' => ['Nessuna anomalia: il mese è pronto per il blocco', 'No anomalies: the month is ready to be locked', 'Keine Auffälligkeiten: Der Monat kann gesperrt werden', 'Aucune anomalie : le mois est prêt à être verrouillé'],

            'HCM_RECON.ANOMALY_MISSING_CLOCK_OUT' => ['Timbratura di uscita mancante', 'Missing clock-out', 'Fehlende Ausstempelung', 'Pointage de sortie manquant'],
            'HCM_RECON.ANOMALY_ORPHAN_CLOCK_OUT' => ['Uscita senza entrata', 'Clock-out without clock-in', 'Ausstempelung ohne Einstempelung', 'Sortie sans entrée'],
            'HCM_RECON.ANOMALY_SCHEDULED_WITHOUT_RECORD' => ['Giorno pianificato senza registrazione', 'Scheduled day without a record', 'Geplanter Tag ohne Zeiterfassung', 'Jour planifié sans enregistrement'],
            'HCM_RECON.ANOMALY_PENDING_LEAVE_APPROVAL' => ['Assenza non ancora approvata', 'Leave still pending approval', 'Abwesenheit noch nicht genehmigt', 'Absence pas encore approuvée'],
            'HCM_RECON.ANOMALY_LEAVE_OVERLAP' => ['Assenze sovrapposte', 'Overlapping leave requests', 'Überschneidende Abwesenheiten', 'Absences qui se chevauchent'],
            'HCM_RECON.ANOMALY_LEAVE_OVERLAPS_ATTENDANCE' => ['Assenza approvata con ore lavorate nello stesso giorno', 'Approved leave on days with worked time', 'Genehmigte Abwesenheit an Tagen mit Arbeitszeit', 'Absence approuvée les jours avec temps travaillé'],
            'HCM_RECON.ANOMALY_DAILY_REST_VIOLATION' => ['Riposo giornaliero non rispettato', 'Daily rest not respected', 'Tägliche Ruhezeit nicht eingehalten', 'Repos quotidien non respecté'],
            'HCM_RECON.ANOMALY_DAILY_REST_REDUCED' => ['Riposo giornaliero ridotto', 'Reduced daily rest', 'Verkürzte tägliche Ruhezeit', 'Repos quotidien réduit'],
            'HCM_RECON.ANOMALY_WEEKLY_LIMIT_EXCEEDED' => ['Massimo settimanale superato', 'Weekly maximum exceeded', 'Wöchentliche Höchstarbeitszeit überschritten', 'Maximum hebdomadaire dépassé'],
            'HCM_RECON.ANOMALY_WEEKLY_48H_AVERAGE_EXCEEDED' => ['Media settimanale oltre 48 ore', 'Weekly average above 48 hours', 'Wochendurchschnitt über 48 Stunden', 'Moyenne hebdomadaire supérieure à 48 heures'],
            'HCM_RECON.ANOMALY_BREAK_MISSING' => ['Pausa obbligatoria mancante', 'Mandatory break missing', 'Vorgeschriebene Pause fehlt', 'Pause obligatoire manquante'],
            'HCM_RECON.ANOMALY_STATUTORY_OVERTIME_CAP_EXCEEDED' => ['Limite annuo di lavoro straordinario superato', 'Yearly statutory overtime cap exceeded', 'Jahresgrenze der Überzeit überschritten', 'Limite annuelle du travail supplémentaire dépassée'],
            'HCM_RECON.ANOMALY_OVERTIME_ANNUAL_LIMIT_EXCEEDED' => ['Limite annuo di straordinario superato', 'Annual overtime limit exceeded', 'Jahresgrenze der Überstunden überschritten', 'Limite annuelle des heures supplémentaires dépassée'],
            'HCM_RECON.ANOMALY_OVERTIME_MONTHLY_LIMIT_EXCEEDED' => ['Limite mensile di straordinario superato', 'Monthly overtime limit exceeded', 'Monatsgrenze der Überstunden überschritten', 'Limite mensuelle des heures supplémentaires dépassée'],
            'HCM_RECON.ANOMALY_OVERTIME_WITHOUT_RULE' => ['Ore eccedenti senza regola di straordinario', 'Surplus hours without an overtime rule', 'Mehrstunden ohne Überstundenregel', 'Heures excédentaires sans règle d’heures supplémentaires'],
            'HCM_RECON.ANOMALY_OVERTIME_RULE_WITHOUT_WAGE_TYPE' => ['Regola di straordinario senza voce paga', 'Overtime rule without a wage type', 'Überstundenregel ohne Lohnart', 'Règle d’heures supplémentaires sans type de salaire'],
            'HCM_RECON.ANOMALY_NO_TIME_ACCOUNT' => ['Dipendente senza utente collegato', 'Employee without a linked user', 'Mitarbeitende ohne verknüpftes Benutzerkonto', 'Collaborateur sans utilisateur lié'],

            'HCM_RECON.HOURS_ORDINARY' => ['Ore ordinarie', 'Ordinary hours', 'Normalstunden', 'Heures ordinaires'],
            'HCM_RECON.HOURS_OVERTIME' => ['Straordinario', 'Overtime', 'Überstunden', 'Heures supplémentaires'],
            'HCM_RECON.HOURS_NIGHT' => ['Lavoro notturno', 'Night work', 'Nachtarbeit', 'Travail de nuit'],
            'HCM_RECON.HOURS_SUNDAY_HOLIDAY' => ['Domenica e festivi', 'Sunday and holidays', 'Sonn- und Feiertage', 'Dimanches et jours fériés'],
            'HCM_RECON.HOURS_PAID_LEAVE' => ['Assenze retribuite', 'Paid leave', 'Bezahlte Abwesenheit', 'Absences payées'],
            'HCM_RECON.HOURS_UNPAID_LEAVE' => ['Assenze non retribuite', 'Unpaid leave', 'Unbezahlte Abwesenheit', 'Absences non payées'],
            'HCM_RECON.HOURS_SICK' => ['Malattia', 'Sickness', 'Krankheit', 'Maladie'],
            'HCM_RECON.HOURS_ACCIDENT' => ['Infortunio', 'Accident', 'Unfall', 'Accident'],
            'HCM_RECON.HOURS_PAYABLE' => ['Ore pagabili', 'Payable hours', 'Zahlbare Stunden', 'Heures payables'],
            'HCM_RECON.HOURS_TARGET' => ['Ore previste da contratto', 'Contract target hours', 'Soll-Stunden laut Vertrag', 'Heures prévues au contrat'],
            'HCM_RECON.HOURS_FTE_TARGET' => ['Obiettivo FTE', 'FTE target', 'FTE-Soll', 'Objectif ETP'],
            'HCM_RECON.HOURS_BALANCE' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'HCM_RECON.HOURS_TOTAL' => ['Totale', 'Total', 'Total', 'Total'],

            'HCM_RECON.LOCK' => ['Quadra e blocca il mese', 'Reconcile and lock the month', 'Monat abstimmen und sperren', 'Rapprocher et verrouiller le mois'],
            'HCM_RECON.LOCK_CONFIRM' => ['Bloccare il mese {month}? Le timbrature e le registrazioni giornaliere non potranno più essere modificate.', 'Lock {month}? Clock events and daily records can no longer be changed.', '{month} sperren? Stempelungen und Tageseinträge können danach nicht mehr geändert werden.', 'Verrouiller {month} ? Les pointages et les enregistrements journaliers ne pourront plus être modifiés.'],
            'HCM_RECON.LOCK_DONE' => ['Mese bloccato', 'Month locked', 'Monat gesperrt', 'Mois verrouillé'],
            'HCM_RECON.LOCK_BLOCKED' => ['Restano anomalie bloccanti: risolverle oppure riconoscerle con un motivo', 'Blocking anomalies remain: resolve them or acknowledge them with a reason', 'Es bleiben blockierende Auffälligkeiten: beheben oder mit Begründung bestätigen', 'Il reste des anomalies bloquantes : les corriger ou les reconnaître avec un motif'],
            'HCM_RECON.OVERRIDE_ACK' => ['Riconosco le anomalie bloccanti e voglio bloccare comunque il mese', 'I acknowledge the blocking anomalies and lock the month anyway', 'Ich bestätige die blockierenden Auffälligkeiten und sperre den Monat trotzdem', 'Je reconnais les anomalies bloquantes et verrouille quand même le mois'],
            'HCM_RECON.OVERRIDE_REASON' => ['Motivo (almeno {min} caratteri)', 'Reason (at least {min} characters)', 'Begründung (mindestens {min} Zeichen)', 'Motif (au moins {min} caractères)'],
            'HCM_RECON.TRANSFER_TO_PAYROLL' => ['Trasferisci anche le ore alle paghe', 'Also transfer the hours to payroll', 'Stunden zusätzlich an die Lohnbuchhaltung übertragen', 'Transférer aussi les heures à la paie'],
            'HCM_RECON.OVERRIDDEN' => ['Bloccato con eccezione', 'Locked with override', 'Mit Ausnahme gesperrt', 'Verrouillé avec dérogation'],

            'HCM_RECON.EXPORT_FORMAT' => ['Formato', 'Format', 'Format', 'Format'],
            'HCM_RECON.EXPORT_LUL_CSV' => ['LUL (CSV)', 'LUL (CSV)', 'LUL (CSV)', 'LUL (CSV)'],
            'HCM_RECON.EXPORT_LUL_JSON' => ['LUL (JSON)', 'LUL (JSON)', 'LUL (JSON)', 'LUL (JSON)'],
            'HCM_RECON.EXPORT_LUL_XML' => ['LUL (XML)', 'LUL (XML)', 'LUL (XML)', 'LUL (XML)'],
            'HCM_RECON.EXPORT_SWISSDEC_ELM' => ['Swissdec ELM (XML)', 'Swissdec ELM (XML)', 'Swissdec ELM (XML)', 'Swissdec ELM (XML)'],
            'HCM_RECON.EXPORT_JURISDICTION' => ['Giurisdizione', 'Jurisdiction', 'Rechtsraum', 'Juridiction'],
            'HCM_RECON.EXPORT_ALL' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'HCM_RECON.EXPORT_DOWNLOAD' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'HCM_RECON.EXPORT_LOCK_FIRST' => ['Blocca il mese per abilitare l’esportazione', 'Lock the month to enable the export', 'Sperren Sie den Monat, um den Export zu aktivieren', 'Verrouillez le mois pour activer l’exportation'],
            'HCM_RECON.EXPORT_NOT_CERTIFIED' => ['Struttura pronta per ELM: non validata sullo schema ufficiale e non certificata Swissdec', 'ELM-ready structure: not validated against the official schema and not Swissdec certified', 'ELM-fähige Struktur: nicht gegen das offizielle Schema validiert und nicht Swissdec-zertifiziert', 'Structure prête pour ELM : non validée selon le schéma officiel et non certifiée Swissdec'],

            'HCM_DASH.NAV' => ['Dashboard HCM', 'HCM dashboard', 'HCM-Dashboard', 'Tableau de bord HCM'],
            'HCM_DASH.TITLE' => ['Capitale umano', 'Human capital', 'Humankapital', 'Capital humain'],
            'HCM_DASH.LOAD_ERROR' => ['Impossibile caricare la dashboard', 'The dashboard could not be loaded', 'Das Dashboard konnte nicht geladen werden', 'Le tableau de bord n’a pas pu être chargé'],
            'HCM_DASH.WINDOW' => ['Scadenze entro {days} giorni', 'Expiring within {days} days', 'Ablaufend innerhalb von {days} Tagen', 'Échéances sous {days} jours'],
            'HCM_DASH.HEADCOUNT' => ['Organico', 'Headcount', 'Personalbestand', 'Effectif'],
            'HCM_DASH.HEADCOUNT_TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'HCM_DASH.HEADCOUNT_ACTIVE' => ['Attivi', 'Active', 'Aktiv', 'Actifs'],
            'HCM_DASH.HEADCOUNT_PROBATION' => ['In prova', 'On probation', 'In Probezeit', 'En période d’essai'],
            'HCM_DASH.HEADCOUNT_ON_LEAVE' => ['In assenza', 'On leave', 'Abwesend', 'En congé'],
            'HCM_DASH.HEADCOUNT_SUSPENDED' => ['Sospesi', 'Suspended', 'Suspendiert', 'Suspendus'],
            'HCM_DASH.HEADCOUNT_TERMINATED' => ['Usciti negli ultimi 12 mesi', 'Left in the last 12 months', 'Austritte in den letzten 12 Monaten', 'Sorties des 12 derniers mois'],
            'HCM_DASH.BY_EMPLOYMENT_TYPE' => ['Per tipo di impiego', 'By employment type', 'Nach Beschäftigungsart', 'Par type d’emploi'],
            'HCM_DASH.BY_DEPARTMENT' => ['Reparti principali', 'Top departments', 'Grösste Abteilungen', 'Principaux départements'],
            'HCM_DASH.EXPIRING' => ['In scadenza', 'Expiring', 'Ablaufend', 'Arrivant à échéance'],
            'HCM_DASH.EXPIRING_CONTRACTS' => ['Contratti a termine', 'Fixed-term contracts', 'Befristete Verträge', 'Contrats à durée déterminée'],
            'HCM_DASH.EXPIRING_PROBATIONS' => ['Periodi di prova', 'Probation periods', 'Probezeiten', 'Périodes d’essai'],
            'HCM_DASH.EXPIRING_WORK_PERMITS' => ['Permessi di lavoro', 'Work permits', 'Arbeitsbewilligungen', 'Permis de travail'],
            'HCM_DASH.EXPIRING_SAFETY_CERTIFICATES' => ['Certificati di sicurezza', 'Safety certificates', 'Sicherheitszertifikate', 'Certificats de sécurité'],
            'HCM_DASH.EXPIRING_PPE' => ['Sostituzioni DPI / PSA', 'PPE replacements', 'PSA-Ersatz', 'Remplacements d’EPI'],
            'HCM_DASH.EXPIRING_MEDICAL_VISITS' => ['Visite mediche', 'Medical visits', 'Arbeitsmedizinische Untersuchungen', 'Visites médicales'],
            'HCM_DASH.DAYS_LEFT' => ['{days} giorni', '{days} days', '{days} Tage', '{days} jours'],
            'HCM_DASH.OVERDUE' => ['Scaduto', 'Overdue', 'Überfällig', 'Échu'],
            'HCM_DASH.PENDING_LEAVE' => ['Assenze da approvare', 'Leave awaiting approval', 'Abwesenheiten zur Genehmigung', 'Absences à approuver'],
            'HCM_DASH.PENDING_LEAVE_OLDEST' => ['La più vecchia attende da {days} giorni', 'The oldest has been waiting {days} days', 'Die älteste wartet seit {days} Tagen', 'La plus ancienne attend depuis {days} jours'],
            'HCM_DASH.PAYROLL_READINESS' => ['Pronto per le paghe', 'Payroll readiness', 'Lohnbereitschaft', 'Préparation de la paie'],
            'HCM_DASH.PAYROLL_READY' => ['Pronto per il blocco', 'Ready to lock', 'Bereit zur Sperrung', 'Prêt à verrouiller'],
            'HCM_DASH.PAYROLL_NOT_READY' => ['Anomalie bloccanti da risolvere', 'Blocking anomalies to resolve', 'Blockierende Auffälligkeiten zu beheben', 'Anomalies bloquantes à résoudre'],
            'HCM_DASH.OPEN_RECONCILIATION' => ['Apri la quadratura', 'Open the reconciliation', 'Abstimmung öffnen', 'Ouvrir le rapprochement'],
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
