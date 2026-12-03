<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Exhaustive 5-locale UI and compliance dictionary for Issue #10 (Timbrature — Mod 072):
 * it-CH, de-CH, fr-CH, en, it-IT (plus base fallbacks it, de, fr).
 * Covers UI labels, punch types, statuses, validation errors, CH ArG/OLL 1 & IT D.Lgs. 66/2003 compliance
 * rule descriptions/warnings, export headers, hours bank ledger, immutable audit logs, GPS privacy, and settings.
 */
final class TimbratureFrontendTranslations
{
    /**
     * Format per key: [0 => it-CH, 1 => de-CH, 2 => fr-CH, 3 => en, 4 => it-IT].
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string, 4: string}>
     */
    public static function definitions(): array
    {
        return [
            // Navigation & Page Headers
            'TIMBRATURE.TITLE' => [
                'Timbrature e Rilevazione Orario',
                'Zeiterfassung & Stempeluhr',
                'Pointages & Temps de travail',
                'Time & Attendance Clocking',
                'Timbrature e Rilevazione Presenze',
            ],
            'TIMBRATURE.SUBTITLE' => [
                'Rilevazione presenze, geofencing, banca ore e conformità ArG / OLL 1 e D.Lgs. 66/2003',
                'Zeiterfassung, Geofencing, Zeitbank sowie ArG / ArGV 1 und D.Lgs. 66/2003 Compliance',
                'Pointage, géorepérage, banque d’heures et conformité LTr / OLT 1 et D.Lgs. 66/2003',
                'Clock-in/out, geofencing, hours bank, and Swiss ArG/OLL 1 + Italian D.Lgs. 66/2003 compliance',
                'Rilevazione presenze, geofencing, banca ore e conformità D.Lgs. 66/2003 / LUL e ArG / OLL 1',
            ],

            // Punch Types & Actions
            'TIMBRATURE.PUNCH.CLOCK_IN' => ['Entrata', 'Kommen', 'Entrée', 'Clock In', 'Entrata'],
            'TIMBRATURE.PUNCH.CLOCK_OUT' => ['Uscita', 'Gehen', 'Sortie', 'Clock Out', 'Uscita'],
            'TIMBRATURE.PUNCH.BREAK_START' => ['Inizio pausa', 'Pausenbeginn', 'Début de pause', 'Start Break', 'Inizio pausa'],
            'TIMBRATURE.PUNCH.BREAK_END' => ['Fine pausa', 'Pausenende', 'Fin de pause', 'End Break', 'Fine pausa'],
            'TIMBRATURE.PUNCH.SIMPLIFIED_DAILY' => ['Durata giornaliera (art. 73b OLL 1)', 'Tagesdauer (Art. 73b ArGV 1)', 'Durée journalière (art. 73b OLT 1)', 'Daily Duration (Art. 73b OLL 1)', 'Durata giornaliera semplificata'],

            // Punch Sources
            'TIMBRATURE.SOURCE.WEB' => ['Portale Web', 'Webportal', 'Portail Web', 'Web Portal', 'Portale Web'],
            'TIMBRATURE.SOURCE.MOBILE' => ['App Mobile', 'Mobile App', 'Application Mobile', 'Mobile App', 'App Mobile'],
            'TIMBRATURE.SOURCE.BADGE_RFID' => ['Badge RFID / Terminale', 'RFID-Badge / Terminal', 'Badge RFID / Terminal', 'RFID Badge / Terminal', 'Badge RFID / Timbratrice'],
            'TIMBRATURE.SOURCE.MANUAL_ADJUSTMENT' => ['Rettifica manuale', 'Manuelle Korrektur', 'Rectification manuelle', 'Manual Adjustment', 'Rettifica manuale'],
            'TIMBRATURE.SOURCE.AUTO_SYSTEM' => ['Sistema automatico', 'Systemautomatisch', 'Système automatique', 'Auto System', 'Sistema automatico'],

            // Entry & Shift Statuses
            'TIMBRATURE.STATUS.VALID' => ['Valida', 'Gültig', 'Valide', 'Valid', 'Valida'],
            'TIMBRATURE.STATUS.PENDING_APPROVAL' => ['In attesa di approvazione', 'Genehmigung ausstehend', 'En attente d’approbation', 'Pending Approval', 'In attesa di approvazione'],
            'TIMBRATURE.STATUS.REJECTED' => ['Rifiutata', 'Abgelehnt', 'Refusée', 'Rejected', 'Rifiutata'],
            'TIMBRATURE.STATUS.RECTIFIED' => ['Rettificata', 'Korrigiert', 'Rectifiée', 'Rectified', 'Rettificata'],
            'TIMBRATURE.STATUS.WORKING' => ['In servizio', 'Im Dienst', 'En service', 'Working', 'In servizio'],
            'TIMBRATURE.STATUS.ON_BREAK' => ['In pausa', 'In Pause', 'En pause', 'On Break', 'In pausa'],
            'TIMBRATURE.STATUS.CLOCKED_OUT' => ['Fuori servizio', 'Ausgestempelt', 'Hors service', 'Clocked Out', 'Fuori servizio'],

            // Tracking Modes (OLL 1 Art. 73, 73a, 73b)
            'TIMBRATURE.TRACKING_MODE.STANDARD_DETAILED' => [
                'Registrazione dettagliata (art. 73 OLL 1)',
                'Vollständige Zeiterfassung (Art. 73 ArGV 1)',
                'Enregistrement détaillé (art. 73 OLT 1)',
                'Detailed Recording (Art. 73 OLL 1)',
                'Registrazione dettagliata presenze',
            ],
            'TIMBRATURE.TRACKING_MODE.SIMPLIFIED_DAILY_TOTAL' => [
                'Registrazione semplificata (art. 73b OLL 1)',
                'Vereinfachte Zeiterfassung (Art. 73b ArGV 1)',
                'Enregistrement simplifié (art. 73b OLT 1)',
                'Simplified Daily Total (Art. 73b OLL 1)',
                'Registrazione semplificata totale giornaliero',
            ],
            'TIMBRATURE.TRACKING_MODE.EXEMPT_WAIVER' => [
                'Rinuncia alla registrazione (art. 73a OLL 1)',
                'Verzicht auf Zeiterfassung (Art. 73a ArGV 1)',
                'Renonciation à l’enregistrement (art. 73a OLT 1)',
                'Recording Waiver (Art. 73a OLL 1)',
                'Esenzione / Rinuncia registrazione (art. 73a OLL 1)',
            ],

            // Geofencing & Privacy (Art. 4 L. 300/1970 & GDPR)
            'TIMBRATURE.GEOFENCE.MODE_DISABLED' => ['Disattivato', 'Deaktiviert', 'Désactivé', 'Disabled', 'Disattivato'],
            'TIMBRATURE.GEOFENCE.MODE_WARN_ONLY' => ['Solo avviso', 'Nur Warnung', 'Avertissement uniquement', 'Warn Only', 'Solo segnalazione'],
            'TIMBRATURE.GEOFENCE.MODE_STRICT_BLOCK' => ['Blocco rigoroso', 'Strikt blockieren', 'Blocage strict', 'Strict Block', 'Blocco rigoroso'],
            'TIMBRATURE.GEOFENCE.INSIDE' => ['Dentro zona autorizzata', 'Innerhalb der Geofence-Zone', 'Dans la zone géorepérée', 'Inside Authorized Zone', 'All’interno della zona autorizzata'],
            'TIMBRATURE.GEOFENCE.OUTSIDE' => ['Fuori zona autorizzata', 'Ausserhalb der Geofence-Zone', 'Hors de la zone géorepérée', 'Outside Authorized Zone', 'Al di fuori della zona autorizzata'],
            'TIMBRATURE.PRIVACY.GPS_DISCLOSURE' => [
                'Le coordinate GPS vengono rilevate esclusivamente nell’istante puntuale della timbratura per verificare la presenza nella sede autorizzata. Nessun tracciamento continuo viene mai eseguito (LPD / GDPR / art. 4 L. 300/1970).',
                'GPS-Koordinaten werden ausschliesslich im genauen Zeitpunkt des Stempelns zur Standortprüfung erfasst. Es findet niemals eine laufende Überwachung statt (DSG / DSGVO / Art. 4 L. 300/1970).',
                'Les coordonnées GPS sont relevées uniquement à l’instant exact du pointage pour vérifier la présence sur le site autorisé. Aucun suivi continu n’est effectué (LPD / RGPD / art. 4 L. 300/1970).',
                'GPS coordinates are captured strictly at the single moment of clocking to verify authorized site presence. Continuous background tracking is never performed (FADP / GDPR / Art. 4 L. 300/1970).',
                'Le coordinate GPS vengono acquisite esclusivamente al momento della timbratura per verificare la presenza in sede. Non viene mai effettuato alcun tracciamento continuo (art. 4 L. 300/1970 e GDPR).',
            ],
            'TIMBRATURE.PRIVACY.ACCEPT_CONSENT' => [
                'Accetto la verifica GPS puntuale alla timbratura',
                'Ich stimme der punktuellen GPS-Prüfung beim Stempeln zu',
                'J’accepte la vérification GPS ponctuelle au pointage',
                'I accept punch-time GPS verification',
                'Acconsento alla verifica GPS puntuale in fase di timbratura',
            ],

            // Compliance Rules & Warnings (CH ArG/OLL 1 & IT D.Lgs. 66/2003)
            'TIMBRATURE.COMPLIANCE.CH_BREAK_15' => [
                'Art. 15 LL: pausa minima obbligatoria di 15 minuti oltre 5,5 ore di lavoro.',
                'Art. 15 ArG: obligatorische Mindestpause von 15 Minuten ab über 5,5 Arbeitsstunden.',
                'Art. 15 LTr : pause minimale obligatoire de 15 minutes au-delà de 5,5 heures de travail.',
                'Art. 15 LL: mandatory minimum 15-minute break when working over 5.5 hours.',
                'Art. 15 LL (CH): pausa minima obbligatoria di 15 minuti oltre 5,5 ore lavorate.',
            ],
            'TIMBRATURE.COMPLIANCE.CH_BREAK_30' => [
                'Art. 15 LL: pausa minima obbligatoria di 30 minuti oltre 7 ore di lavoro.',
                'Art. 15 ArG: obligatorische Mindestpause von 30 Minuten ab über 7 Arbeitsstunden.',
                'Art. 15 LTr : pause minimale obligatoire de 30 minutes au-delà de 7 heures de travail.',
                'Art. 15 LL: mandatory minimum 30-minute break when working over 7 hours.',
                'Art. 15 LL (CH): pausa minima obbligatoria di 30 minuti oltre 7 ore lavorate.',
            ],
            'TIMBRATURE.COMPLIANCE.CH_BREAK_60' => [
                'Art. 15 LL: pausa minima obbligatoria di 60 minuti oltre 9 ore di lavoro.',
                'Art. 15 ArG: obligatorische Mindestpause von 60 Minuten ab über 9 Arbeitsstunden.',
                'Art. 15 LTr : pause minimale obligatoire de 60 minutes au-delà de 9 heures de travail.',
                'Art. 15 LL: mandatory minimum 60-minute break when working over 9 hours.',
                'Art. 15 LL (CH): pausa minima obbligatoria di 60 minuti oltre 9 ore lavorate.',
            ],
            'TIMBRATURE.COMPLIANCE.CH_RETENTION_5Y' => [
                'Art. 46 LL / art. 73 OLL 1: conservazione obbligatoria minima di 5 anni per tutti i registri orari.',
                'Art. 46 ArG / Art. 73 ArGV 1: gesetzliche Mindestaufbewahrungsdauer von 5 Jahren für alle Zeitdaten.',
                'Art. 46 LTr / art. 73 OLT 1 : conservation légale minimale de 5 ans pour tous les relevés horaires.',
                'Art. 46 LL / Art. 73 OLL 1: mandatory minimum 5-year retention lock on all working time records.',
                'Conservazione legale minima di 5 anni (art. 46 LL / art. 73 OLL 1 / D.L. 112/2008 LUL).',
            ],
            'TIMBRATURE.COMPLIANCE.IT_DAILY_REST_11H' => [
                'Art. 7 D.Lgs. 66/2003: riposo giornaliero minimo di 11 ore consecutive ogni 24 ore.',
                'Art. 7 D.Lgs. 66/2003: tägliche Mindestruhezeit von 11 aufeinanderfolgenden Stunden.',
                'Art. 7 D.Lgs. 66/2003 : repos journalier minimal de 11 heures consécutives par tranche de 24 heures.',
                'Art. 7 D.Lgs. 66/2003: minimum 11 consecutive hours of daily rest between shifts.',
                'Art. 7 D.Lgs. 66/2003: riposo giornaliero obbligatorio di almeno 11 ore consecutive.',
            ],
            'TIMBRATURE.COMPLIANCE.IT_WEEKLY_AVG_48H' => [
                'Art. 4 D.Lgs. 66/2003: limite medio settimanale di 48 ore (straordinari inclusi) su 4 mesi mobili.',
                'Art. 4 D.Lgs. 66/2003: wöchentlicher Durchschnitt von höchstens 48 Stunden (inkl. Überstunden) über 4 Monate.',
                'Art. 4 D.Lgs. 66/2003 : moyenne hebdomadaire maximale de 48 heures (heures sup. incluses) sur 4 mois.',
                'Art. 4 D.Lgs. 66/2003: maximum 48-hour rolling 4-month weekly average including overtime.',
                'Art. 4 D.Lgs. 66/2003: durata media settimanale massima di 48 ore (straordinari inclusi) su 4 mesi.',
            ],
            'TIMBRATURE.COMPLIANCE.IT_ANNUAL_OVERTIME_CAP' => [
                'Art. 5 D.Lgs. 66/2003: monitoraggio tetto annuo di lavoro straordinario (predefinito 250 ore/anno).',
                'Art. 5 D.Lgs. 66/2003: Überwachung des jährlichen Überstundenlimits (Standard 250 Std./Jahr).',
                'Art. 5 D.Lgs. 66/2003 : suivi du plafond annuel d’heures supplémentaires (250 h/an par défaut).',
                'Art. 5 D.Lgs. 66/2003: annual overtime cap monitoring (default 250 hours/year).',
                'Art. 5 D.Lgs. 66/2003: monitoraggio limite annuo lavoro straordinario (predefinito 250 ore/anno).',
            ],
            'TIMBRATURE.COMPLIANCE.IT_WEEKLY_REST_35H' => [
                'Art. 9 D.Lgs. 66/2003: riposo settimanale consecutivo di 35 ore (24h + 11h) ogni 7 giorni.',
                'Art. 9 D.Lgs. 66/2003: wöchentliche Ruhezeit von 35 aufeinanderfolgenden Stunden (24h + 11h) pro 7 Tage.',
                'Art. 9 D.Lgs. 66/2003 : repos hebdomadaire consécutif de 35 heures (24h + 11h) par période de 7 jours.',
                'Art. 9 D.Lgs. 66/2003: 35 consecutive hours of weekly rest (24h + 11h) per 7-day period.',
                'Art. 9 D.Lgs. 66/2003: riposo settimanale consecutivo di 35 ore (24h + 11h) ogni 7 giorni.',
            ],

            // Hours Bank Ledger
            'TIMBRATURE.HOURS_BANK.TITLE' => ['Banca Ore / Gleitzeit', 'Zeitbank / Gleitzeit', 'Banque d’heures / Gleitzeit', 'Hours Bank Ledger', 'Banca Ore'],
            'TIMBRATURE.HOURS_BANK.ACCRUAL' => ['Maturazione', 'Gutschrift', 'Acquisition', 'Accrual', 'Maturazione'],
            'TIMBRATURE.HOURS_BANK.USAGE' => ['Utilizzo', 'Bezug', 'Utilisation', 'Usage', 'Utilizzo'],
            'TIMBRATURE.HOURS_BANK.PAYOUT' => ['Liquidazione in paga', 'Auszahlung', 'Paiement en paie', 'Payroll Payout', 'Liquidazione in busta paga'],
            'TIMBRATURE.HOURS_BANK.MANUAL_ADJUSTMENT' => ['Rettifica manuale', 'Manuelle Korrektur', 'Ajustement manuel', 'Manual Adjustment', 'Rettifica manuale'],
            'TIMBRATURE.HOURS_BANK.MONTHLY_CLOSE' => ['Chiusura mensile', 'Monatsabschluss', 'Clôture mensuelle', 'Monthly Close', 'Chiusura mensile'],
            'TIMBRATURE.HOURS_BANK.BALANCE_AFTER' => ['Saldo risultante', 'Saldo danach', 'Solde après opération', 'Balance After', 'Saldo residuo'],

            // Immutable Audit Log
            'TIMBRATURE.AUDIT_LOG.TITLE' => ['Registro Audit Immutabile', 'Unveränderliches Revisionsprotokoll', 'Journal d’audit immuable', 'Immutable Audit Log', 'Registro Audit Immutabile'],
            'TIMBRATURE.AUDIT_LOG.ACTION_CREATED' => ['Creazione timbratura', 'Stempelung erstellt', 'Pointage créé', 'Punch Created', 'Creazione timbratura'],
            'TIMBRATURE.AUDIT_LOG.ACTION_RECTIFIED' => ['Rettifica manuale', 'Manuelle Berichtigung', 'Rectification manuelle', 'Manual Rectification', 'Rettifica manuale'],
            'TIMBRATURE.AUDIT_LOG.ACTION_APPROVED' => ['Approvazione', 'Genehmigung', 'Approbation', 'Approved', 'Approvazione'],
            'TIMBRATURE.AUDIT_LOG.ACTION_REJECTED' => ['Rifiuto', 'Ablehnung', 'Refus', 'Rejected', 'Rifiuto'],
            'TIMBRATURE.AUDIT_LOG.REASON' => ['Motivazione obbligatoria', 'Obligatorische Begründung', 'Motif obligatoire', 'Mandatory Reason', 'Motivazione obbligatoria'],

            // Live team presence board (personnel office)
            'TIMBRATURE.PRESENCE.TITLE' => ['Presenze in tempo reale', 'Live-Anwesenheit', 'Présence en direct', 'Live team presence', 'Presenze in tempo reale'],
            'TIMBRATURE.PRESENCE.SUBTITLE' => ['Chi sta lavorando, è in pausa o è fuori, in base all’ultima timbratura.', 'Wer arbeitet, in der Pause oder abwesend ist, gemäss der letzten Stempelung.', 'Qui travaille, est en pause ou est absent, selon le dernier pointage.', 'Who is working, on a break or out, based on the last punch.', 'Chi sta lavorando, è in pausa o è fuori, in base all’ultima timbratura.'],
            'TIMBRATURE.PRESENCE.STATE_WORKING' => ['Al lavoro', 'Arbeitet', 'Au travail', 'Working', 'Al lavoro'],
            'TIMBRATURE.PRESENCE.STATE_BREAK' => ['In pausa', 'In der Pause', 'En pause', 'On break', 'In pausa'],
            'TIMBRATURE.PRESENCE.STATE_OUT' => ['Fuori', 'Abwesend', 'Absent', 'Out', 'Fuori'],
            'TIMBRATURE.PRESENCE.FILTER_STATE' => ['Stato', 'Status', 'Statut', 'State', 'Stato'],
            'TIMBRATURE.PRESENCE.FILTER_DEPARTMENT' => ['Reparto', 'Abteilung', 'Département', 'Department', 'Reparto'],
            'TIMBRATURE.PRESENCE.REFRESH' => ['Aggiorna', 'Aktualisieren', 'Actualiser', 'Refresh', 'Aggiorna'],
            'TIMBRATURE.PRESENCE.COL_EMPLOYEE' => ['Dipendente', 'Mitarbeitende', 'Collaborateur', 'Employee', 'Dipendente'],
            'TIMBRATURE.PRESENCE.COL_STATE' => ['Stato', 'Status', 'Statut', 'State', 'Stato'],
            'TIMBRATURE.PRESENCE.COL_SINCE' => ['Dalle', 'Seit', 'Depuis', 'Since', 'Dalle'],
            'TIMBRATURE.PRESENCE.COL_GEOFENCE' => ['Geofence', 'Geofence', 'Géorepérage', 'Geofence', 'Geofence'],
            'TIMBRATURE.PRESENCE.COL_ACTIONS' => ['Azioni', 'Aktionen', 'Actions', 'Actions', 'Azioni'],
            'TIMBRATURE.PRESENCE.GEOFENCE_INSIDE' => ['Nell’area', 'Im Bereich', 'Dans la zone', 'Inside', 'Nell’area'],
            'TIMBRATURE.PRESENCE.GEOFENCE_OUTSIDE' => ['Fuori area', 'Ausserhalb', 'Hors zone', 'Outside', 'Fuori area'],
            'TIMBRATURE.PRESENCE.ADD_PUNCH' => ['Aggiungi timbratura', 'Stempelung erfassen', 'Ajouter un pointage', 'Add punch', 'Aggiungi timbratura'],
            'TIMBRATURE.PRESENCE.VIEW_AUDIT' => ['Registro audit', 'Audit-Protokoll', 'Journal d’audit', 'Audit log', 'Registro audit'],
            'TIMBRATURE.PRESENCE.EMPTY' => ['Nessun dipendente da mostrare', 'Keine Mitarbeitenden anzuzeigen', 'Aucun collaborateur à afficher', 'No employees to show', 'Nessun dipendente da mostrare'],
            'TIMBRATURE.PRESENCE.MSG_MANUAL_SAVED' => ['Timbratura manuale registrata nel registro audit', 'Manuelle Stempelung im Audit-Protokoll erfasst', 'Pointage manuel inscrit dans le journal d’audit', 'Manual punch recorded in the audit log', 'Timbratura manuale registrata nel registro audit'],

            // Manual punch entry by the personnel office
            'TIMBRATURE.MANUAL.TITLE' => ['Inserimento manuale di una timbratura', 'Manuelle Stempelung erfassen', 'Saisie manuelle d’un pointage', 'Manual punch entry', 'Inserimento manuale di una timbratura'],
            'TIMBRATURE.MANUAL.SAVE' => ['Registra', 'Erfassen', 'Enregistrer', 'Record', 'Registra'],
            'TIMBRATURE.MANUAL.EMPLOYEE' => ['Dipendente', 'Mitarbeitende', 'Collaborateur', 'Employee', 'Dipendente'],
            'TIMBRATURE.MANUAL.WHEN' => ['Data e ora', 'Datum und Uhrzeit', 'Date et heure', 'Date and time', 'Data e ora'],
            'TIMBRATURE.MANUAL.WHEN_HINT' => ['Nel fuso orario del tuo browser.', 'In der Zeitzone Ihres Browsers.', 'Dans le fuseau horaire de votre navigateur.', 'In the time zone of your browser.', 'Nel fuso orario del tuo browser.'],
            'TIMBRATURE.MANUAL.REASON' => ['Motivazione', 'Begründung', 'Motif', 'Reason', 'Motivazione'],
            'TIMBRATURE.MANUAL.REASON_HINT' => ['Obbligatoria (almeno 5 caratteri): viene scritta nel registro audit immutabile.', 'Pflicht (mindestens 5 Zeichen): wird im unveränderlichen Audit-Protokoll festgehalten.', 'Obligatoire (au moins 5 caractères) : inscrit dans le journal d’audit immuable.', 'Mandatory (at least 5 characters): written to the immutable audit log.', 'Obbligatoria (almeno 5 caratteri): viene scritta nel registro audit immutabile.'],

            // Audit drawer
            'TIMBRATURE.AUDIT_DRAWER.TITLE' => ['Registro audit', 'Audit-Protokoll', 'Journal d’audit', 'Audit trail', 'Registro audit'],
            'TIMBRATURE.AUDIT_DRAWER.IMMUTABLE' => ['Il registro è di sola lettura: le voci non possono essere modificate né cancellate.', 'Das Protokoll ist schreibgeschützt: Einträge können weder geändert noch gelöscht werden.', 'Le journal est en lecture seule : les entrées ne peuvent être ni modifiées ni supprimées.', 'The log is read-only: entries can be neither changed nor deleted.', 'Il registro è di sola lettura: le voci non possono essere modificate né cancellate.'],
            'TIMBRATURE.AUDIT_DRAWER.EMPTY' => ['Nessuna voce nel registro', 'Keine Einträge im Protokoll', 'Aucune entrée dans le journal', 'No entries in the log', 'Nessuna voce nel registro'],
            'TIMBRATURE.AUDIT_DRAWER.WHEN' => ['Quando', 'Wann', 'Quand', 'When', 'Quando'],
            'TIMBRATURE.AUDIT_DRAWER.ACTION' => ['Azione', 'Aktion', 'Action', 'Action', 'Azione'],
            'TIMBRATURE.AUDIT_DRAWER.REASON' => ['Motivazione', 'Begründung', 'Motif', 'Reason', 'Motivazione'],
            'TIMBRATURE.AUDIT_DRAWER.ORIGIN' => ['Origine (IP)', 'Herkunft (IP)', 'Origine (IP)', 'Origin (IP)', 'Origine (IP)'],

            // Settings Screen
            'TIMBRATURE.SETTINGS.TITLE' => ['Impostazioni Timbrature', 'Zeiterfassungs-Einstellungen', 'Paramètres de pointage', 'Attendance Settings', 'Impostazioni Rilevazione Presenze'],
            'TIMBRATURE.SETTINGS.DEFAULT_REGIME' => ['Regime legale predefinito (CH / IT)', 'Standard-Rechtsraum (CH / IT)', 'Régime légal par défaut (CH / IT)', 'Default Country Regime (CH / IT)', 'Regime normativo predefinito (IT / CH)'],
            'TIMBRATURE.SETTINGS.STANDARD_DAILY_MINUTES' => ['Minuti giornalieri standard', 'Standard-Tagesminuten', 'Minutes journalières standard', 'Standard Daily Minutes', 'Minuti lavorativi giornalieri standard'],
            'TIMBRATURE.SETTINGS.STANDARD_WEEKLY_MINUTES' => ['Minuti settimanali standard', 'Standard-Wochenminuten', 'Minutes hebdomadaires standard', 'Standard Weekly Minutes', 'Minuti lavorativi settimanali standard'],
            'TIMBRATURE.SETTINGS.ANNUAL_OVERTIME_CAP' => ['Tetto annuo straordinari (min)', 'Jährliches Überstundenlimit (Min.)', 'Plafond annuel heures sup. (min)', 'Annual Overtime Cap (min)', 'Limite annuo straordinario (min)'],
            'TIMBRATURE.SETTINGS.GEOFENCE_MODE' => ['Modalità controllo geofence', 'Geofence-Prüfmodus', 'Mode de contrôle géorepérage', 'Geofence Enforcement Mode', 'Modalità controllo geofence'],
            'TIMBRATURE.SETTINGS.RETENTION_YEARS' => ['Blocco conservazione legale (anni, min. 5)', 'Gesetzliche Aufbewahrungsfrist (Jahre, mind. 5)', 'Durée de conservation légale (ans, min. 5)', 'Retention Lock Years (min. 5)', 'Conservazione legale obbligatoria (anni, min. 5)'],

            // Regulatory Exporters (LUL & SECO)
            'TIMBRATURE.EXPORT.LUL_TITLE' => ['Esportazione LUL Mensile (Italia)', 'Monatlicher LUL-Export (Italien)', 'Export LUL mensuel (Italie)', 'Italy LUL Monthly Matrix Export', 'Esportazione Libro Unico del Lavoro (LUL)'],
            'TIMBRATURE.EXPORT.SECO_TITLE' => ['Esportazione Audit SECO / OLL 1 (Svizzera)', 'SECO / ArGV 1 Audit-Export (Schweiz)', 'Export d’audit SECO / OLT 1 (Suisse)', 'Switzerland SECO / OLL 1 Audit Export', 'Esportazione Audit SECO / OLL 1 (Svizzera)'],
            'TIMBRATURE.EXPORT.HEADER_EMPLOYEE' => ['Dipendente', 'Mitarbeitende', 'Collaborateur', 'Employee', 'Dipendente'],
            'TIMBRATURE.EXPORT.HEADER_ORDINARY' => ['Ore ordinarie', 'Normalstunden', 'Heures ordinaires', 'Ordinary Hours', 'Ore ordinarie'],
            'TIMBRATURE.EXPORT.HEADER_OVERTIME' => ['Straordinari', 'Überstunden / Überzeit', 'Heures supplémentaires', 'Overtime Hours', 'Ore straordinarie'],
            'TIMBRATURE.EXPORT.HEADER_BREAKS' => ['Pause', 'Pausen', 'Pauses', 'Breaks', 'Pause'],
            'TIMBRATURE.EXPORT.HEADER_ABSENCES' => ['Ferie / Assenze', 'Ferien / Absenzen', 'Congés / Absences', 'Leave / Absences', 'Ferie / Permessi / Assenze'],
            'TIMBRATURE.EXPORT.HEADER_RECTIFICATIONS' => ['Registro rettifiche', 'Korrekturprotokoll', 'Journal des rectifications', 'Rectification Log', 'Registro rettifiche'],

            // Validation Errors
            'TIMBRATURE.ERRORS.REASON_REQUIRED' => [
                'La motivazione è obbligatoria per rettifiche manuali e rifiuti.',
                'Eine Begründung ist für manuelle Korrekturen und Ablehnungen erforderlich.',
                'Un motif est obligatoire pour les rectifications manuelles et les refus.',
                'A reason is required for manual rectifications and rejections.',
                'La motivazione è obbligatoria per rettifiche manuali e rifiuti.',
            ],
            'TIMBRATURE.ERRORS.GEOFENCE_BLOCKED' => [
                'Timbratura bloccata: posizione fuori dal perimetro geofence autorizzato.',
                'Stempelung blockiert: Position ausserhalb des erlaubten Geofence-Bereichs.',
                'Pointage bloqué : position hors du périmètre géorepéré autorisé.',
                'Clock action blocked: location is outside the authorized geofence perimeter.',
                'Timbratura bloccata: posizione al di fuori del perimetro geofence autorizzato.',
            ],
            'TIMBRATURE.ERRORS.RETENTION_LOCKED' => [
                'Eliminazione vietata: record vincolato alla conservazione minima di 5 anni (art. 46 LL / art. 73 OLL 1).',
                'Löschen nicht zulässig: Datensatz unterliegt der 5-jährigen Aufbewahrungspflicht (Art. 46 ArG / Art. 73 ArGV 1).',
                'Suppression interdite : enregistrement soumis à la conservation minimale de 5 ans (art. 46 LTr / art. 73 OLT 1).',
                'Deletion blocked: record is protected by the 5-year statutory retention lock (Art. 46 LL / Art. 73 OLL 1).',
                'Eliminazione bloccata: record soggetto al vincolo legale di conservazione minima di 5 anni.',
            ],
            'TIMBRATURE.ERRORS.IMMUTABLE_AUDIT_LOG' => [
                'Il registro di audit delle timbrature è strettamente immutabile.',
                'Das Revisionsprotokoll der Zeiterfassung ist strikt unveränderlich.',
                'Le journal d’audit des pointages est strictement immuable.',
                'The time entry audit log is strictly immutable.',
                'Il registro di audit delle timbrature è strettamente immutabile.',
            ],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it-CH' => 0,
            'de-CH', 'de' => 1,
            'fr-CH', 'fr' => 2,
            'en' => 3,
            'it-IT', 'it' => 4,
            default => 3,
        };

        return array_map(static fn (array $texts): string => $texts[$index], self::definitions());
    }
}
