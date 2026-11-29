<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the Official Statistical Surveys Center (Mod 360, UST/BFS Switzerland and ISTAT Italy): navigation and page titles,
 * the obligations dashboard with its KPI cards, filters, deadlines and row actions, the annual calendar generator, the obligation form,
 * the questionnaire and plausibility cockpit, the drill-down drawer with the manual override, the submission and receipt modal and the
 * mapping configuration.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (UST, BFS, ISTAT, BESTA, LSE, RSS, WS, HESTA, SCI, PMI, VELA, FOI, DETT, LStat, PSN, SDI, FTE) stay untranslated.
 * Placeholders are written {name}. The enumeration labels (STATSURVEY.V.*), the section titles (STATSURVEY.SECTION.*), the field labels
 * (STATSURVEY.FIELD.*), the plausibility messages (STATSURVEY.PLAUS.*) and the API codes (STATSURVEY.MSG.* and STATSURVEY.ERR.*) are
 * seeded by the statistical surveys API module and are not repeated here.
 */
final class StatisticalSurveysUiFrontendTranslations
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
            self::dashboard(),
            self::obligationForms(),
            self::cockpit(),
            self::drawer(),
            self::submission(),
            self::mapping(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.STATSURVEYS' => ['Rilevazioni statistiche ufficiali', 'Official statistical surveys', 'Offizielle statistische Erhebungen', 'Enquêtes statistiques officielles'],
            'NAV.STATSURVEYS_DASHBOARD' => ['Obblighi e scadenze', 'Obligations and deadlines', 'Pflichten und Fristen', 'Obligations et échéances'],
            'NAV.STATSURVEYS_RUN' => ['Questionario', 'Questionnaire', 'Fragebogen', 'Questionnaire'],
            'NAV.STATSURVEYS_MAPPINGS' => ['Mappatura dei dati', 'Data mapping', 'Datenzuordnung', 'Correspondance des données'],
            'PAGE_TITLE.STATSURVEYS_DASHBOARD' => ['Centro rilevazioni statistiche ufficiali (UST/BFS e ISTAT)', 'Official Statistical Surveys Center (UST/BFS and ISTAT)', 'Zentrum für offizielle statistische Erhebungen (UST/BFS und ISTAT)', 'Centre des enquêtes statistiques officielles (UST/BFS et ISTAT)'],
            'PAGE_TITLE.STATSURVEYS_RUN' => ['Questionario e controlli di plausibilità', 'Questionnaire and plausibility checks', 'Fragebogen und Plausibilitätsprüfungen', 'Questionnaire et contrôles de plausibilité'],
            'PAGE_TITLE.STATSURVEYS_MAPPINGS' => ['Mappatura dei dati delle rilevazioni', 'Survey data mapping', 'Datenzuordnung der Erhebungen', 'Correspondance des données des enquêtes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'STATSURVEY.UI.action.backToList' => ['Torna all’elenco', 'Back to the list', 'Zurück zur Liste', 'Retour à la liste'],
            'STATSURVEY.UI.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'STATSURVEY.UI.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'STATSURVEY.UI.action.compileNow' => ['Compila ora', 'Compile now', 'Jetzt erstellen', 'Compiler maintenant'],
            'STATSURVEY.UI.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'STATSURVEY.UI.action.downloadFile' => ['Scarica il file ufficiale', 'Download official file', 'Offizielle Datei herunterladen', 'Télécharger le fichier officiel'],
            'STATSURVEY.UI.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'STATSURVEY.UI.action.inspect' => ['Ispeziona il questionario', 'Inspect questionnaire', 'Fragebogen prüfen', 'Examiner le questionnaire'],
            'STATSURVEY.UI.action.newObligation' => ['Nuovo obbligo', 'New obligation', 'Neue Pflicht', 'Nouvelle obligation'],
            'STATSURVEY.UI.action.registerReceipt' => ['Registra la ricevuta di protocollo', 'Register protocol receipt', 'Eingangsbestätigung erfassen', 'Enregistrer l’accusé de réception'],
            'STATSURVEY.UI.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'STATSURVEY.UI.action.seedCalendar' => ['Genera il calendario annuale', 'Generate annual calendar', 'Jahreskalender erstellen', 'Générer le calendrier annuel'],
            'STATSURVEY.UI.action.view' => ['Visualizza', 'View', 'Anzeigen', 'Afficher'],
            'STATSURVEY.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'STATSURVEY.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Veuillez réessayer.'],
            'STATSURVEY.UI.msg.obligationSaved' => ['Obbligo salvato.', 'Obligation saved.', 'Pflicht gespeichert.', 'Obligation enregistrée.'],
            'STATSURVEY.UI.msg.obligationDeleted' => ['Obbligo eliminato.', 'Obligation deleted.', 'Pflicht gelöscht.', 'Obligation supprimée.'],
            'STATSURVEY.UI.msg.calendarSeeded' => ['Calendario generato.', 'Calendar generated.', 'Kalender erstellt.', 'Calendrier généré.'],
            'STATSURVEY.UI.msg.mappingSaved' => ['Regola di mappatura salvata.', 'Mapping rule saved.', 'Zuordnungsregel gespeichert.', 'Règle de correspondance enregistrée.'],
            'STATSURVEY.UI.msg.mappingDeleted' => ['Regola di mappatura eliminata.', 'Mapping rule deleted.', 'Zuordnungsregel gelöscht.', 'Règle de correspondance supprimée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'STATSURVEY.UI.field.authority' => ['Ente', 'Authority', 'Behörde', 'Autorité'],
            'STATSURVEY.UI.field.survey' => ['Rilevazione', 'Survey', 'Erhebung', 'Enquête'],
            'STATSURVEY.UI.field.periodicity' => ['Periodicità', 'Periodicity', 'Periodizität', 'Périodicité'],
            'STATSURVEY.UI.field.referenceYear' => ['Anno di riferimento', 'Reference year', 'Referenzjahr', 'Année de référence'],
            'STATSURVEY.UI.field.referencePeriod' => ['Periodo di riferimento', 'Reference period', 'Referenzperiode', 'Période de référence'],
            'STATSURVEY.UI.field.referencePeriodHint' => ['Es. 2026, 2026-Q1 o 2026-03', 'E.g. 2026, 2026-Q1 or 2026-03', 'Z. B. 2026, 2026-Q1 oder 2026-03', 'Par ex. 2026, 2026-Q1 ou 2026-03'],
            'STATSURVEY.UI.field.period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'STATSURVEY.UI.field.mandatoryDeadline' => ['Scadenza obbligatoria', 'Mandatory deadline', 'Verbindliche Frist', 'Échéance obligatoire'],
            'STATSURVEY.UI.field.sanctionable' => ['Sanzionabile (LStat / PSN)', 'Sanctionable (LStat / PSN)', 'Strafbewehrt (LStat / PSN)', 'Passible de sanctions (LStat / PSN)'],
            'STATSURVEY.UI.field.sanctionableShort' => ['Sanzionabile', 'Sanctionable', 'Strafbewehrt', 'Sanctionnable'],
            'STATSURVEY.UI.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'STATSURVEY.UI.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'STATSURVEY.UI.field.run' => ['Compilazione', 'Run', 'Erstellung', 'Compilation'],
            'STATSURVEY.UI.field.protocolNumber' => ['Numero di protocollo', 'Protocol number', 'Protokollnummer', 'Numéro de protocole'],
            'STATSURVEY.UI.field.sourceDomain' => ['Dominio di origine', 'Source domain', 'Quellbereich', 'Domaine source'],
            'STATSURVEY.UI.field.aggregation' => ['Aggregazione', 'Aggregation', 'Aggregation', 'Agrégation'],
            'STATSURVEY.UI.field.rounding' => ['Arrotondamento', 'Rounding', 'Rundung', 'Arrondi'],
            'STATSURVEY.UI.field.sign' => ['Segno', 'Sign', 'Vorzeichen', 'Signe'],
            'STATSURVEY.UI.field.filters' => ['Criteri di filtro', 'Filter criteria', 'Filterkriterien', 'Critères de filtre'],
            'STATSURVEY.UI.column.survey' => ['Rilevazione', 'Survey', 'Erhebung', 'Enquête'],
            'STATSURVEY.UI.column.section' => ['Sezione', 'Section', 'Abschnitt', 'Section'],
            'STATSURVEY.UI.column.field' => ['Campo', 'Field', 'Feld', 'Champ'],
            'STATSURVEY.UI.column.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'STATSURVEY.UI.column.flags' => ['Segnalazioni', 'Flags', 'Hinweise', 'Signalements'],
            'STATSURVEY.UI.column.plausibility' => ['Plausibilità', 'Plausibility', 'Plausibilität', 'Plausibilité'],
            'STATSURVEY.UI.column.origin' => ['Origine', 'Origin', 'Herkunft', 'Origine'],
            'STATSURVEY.UI.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'STATSURVEY.UI.dashboard.subtitle' => ['Obblighi statistici verso UST/BFS (Svizzera) e ISTAT (Italia): compila il questionario dai dati del gestionale, verifica la plausibilità, scarica il file ufficiale e registra la ricevuta.', 'Statistical obligations towards UST/BFS (Switzerland) and ISTAT (Italy): compile the questionnaire from the ERP data, check the plausibility, download the official file and register the receipt.', 'Statistische Pflichten gegenüber UST/BFS (Schweiz) und ISTAT (Italien): Fragebogen aus den ERP-Daten erstellen, Plausibilität prüfen, die offizielle Datei herunterladen und die Bestätigung erfassen.', 'Obligations statistiques envers l’UST/BFS (Suisse) et l’ISTAT (Italie) : compilez le questionnaire à partir des données de l’ERP, vérifiez la plausibilité, téléchargez le fichier officiel et enregistrez l’accusé de réception.'],
            'STATSURVEY.UI.kpi.active' => ['Obblighi attivi', 'Active obligations', 'Aktive Pflichten', 'Obligations actives'],
            'STATSURVEY.UI.kpi.upcoming' => ['Scadenze nei prossimi 30 giorni', 'Deadlines in the next 30 days', 'Fristen in den nächsten 30 Tagen', 'Échéances dans les 30 prochains jours'],
            'STATSURVEY.UI.kpi.sanctionable' => ['Allarmi sanzionabili (LStat / PSN)', 'Sanctionable alerts (LStat / PSN)', 'Strafbewehrte Warnungen (LStat / PSN)', 'Alertes passibles de sanctions (LStat / PSN)'],
            'STATSURVEY.UI.kpi.sanctionableHint' => ['Obblighi sanzionabili in scadenza o scaduti', 'Sanctionable obligations due soon or overdue', 'Strafbewehrte Pflichten, bald fällig oder überfällig', 'Obligations passibles de sanctions bientôt échues ou en retard'],
            'STATSURVEY.UI.kpi.submitted' => ['Trasmessi e archiviati', 'Submitted and archived', 'Übermittelt und archiviert', 'Transmis et archivés'],
            'STATSURVEY.UI.kpi.overdue' => ['Scaduti', 'Overdue', 'Überfällig', 'En retard'],
            'STATSURVEY.UI.deadline.inDays' => ['tra {days} giorni', 'in {days} days', 'in {days} Tagen', 'dans {days} jours'],
            'STATSURVEY.UI.deadline.overdueDays' => ['scaduto da {days} giorni', '{days} days overdue', '{days} Tage überfällig', 'en retard de {days} jours'],
            'STATSURVEY.UI.deadline.done' => ['Trasmesso', 'Handed over', 'Übermittelt', 'Transmis'],
            'STATSURVEY.UI.empty.obligations' => ['Nessun obbligo con questi filtri. Genera il calendario annuale o crea un obbligo.', 'No obligations match these filters. Generate the annual calendar or create an obligation.', 'Keine Pflichten für diese Filter. Erstellen Sie den Jahreskalender oder eine Pflicht.', 'Aucune obligation pour ces filtres. Générez le calendrier annuel ou créez une obligation.'],
            'STATSURVEY.UI.empty.fields' => ['Nessun campo in questa sezione.', 'No fields in this section.', 'Keine Felder in diesem Abschnitt.', 'Aucun champ dans cette section.'],
            'STATSURVEY.UI.empty.records' => ['Nessun record sottostante per questo valore.', 'No underlying records for this value.', 'Keine zugrunde liegenden Datensätze für diesen Wert.', 'Aucun enregistrement sous-jacent pour cette valeur.'],
            'STATSURVEY.UI.empty.mappings' => ['Nessuna regola di mappatura con questi filtri.', 'No mapping rules match these filters.', 'Keine Zuordnungsregeln für diese Filter.', 'Aucune règle de correspondance pour ces filtres.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function obligationForms(): array
    {
        return [
            'STATSURVEY.UI.obligation.createTitle' => ['Nuovo obbligo statistico', 'New statistical obligation', 'Neue statistische Pflicht', 'Nouvelle obligation statistique'],
            'STATSURVEY.UI.obligation.editTitle' => ['Modifica l’obbligo statistico', 'Edit the statistical obligation', 'Statistische Pflicht bearbeiten', 'Modifier l’obligation statistique'],
            'STATSURVEY.UI.obligation.confirmDelete' => ['Eliminare questo obbligo?', 'Delete this obligation?', 'Diese Pflicht löschen?', 'Supprimer cette obligation ?'],
            'STATSURVEY.UI.seed.title' => ['Genera il calendario annuale', 'Generate the annual calendar', 'Jahreskalender erstellen', 'Générer le calendrier annuel'],
            'STATSURVEY.UI.seed.intro' => ['Crea gli obblighi dell’anno per gli enti scelti, con periodicità e scadenze previste. Gli obblighi già presenti vengono saltati.', 'Creates the obligations of the year for the chosen authorities, with the prescribed periodicity and deadlines. Obligations that already exist are skipped.', 'Erstellt die Pflichten des Jahres für die gewählten Behörden mit der vorgesehenen Periodizität und den Fristen. Bereits vorhandene Pflichten werden übersprungen.', 'Crée les obligations de l’année pour les autorités choisies, avec la périodicité et les échéances prévues. Les obligations déjà présentes sont ignorées.'],
            'STATSURVEY.UI.seed.authorities' => ['Enti', 'Authorities', 'Behörden', 'Autorités'],
            'STATSURVEY.UI.seed.generate' => ['Genera', 'Generate', 'Erstellen', 'Générer'],
            'STATSURVEY.UI.seed.result' => ['{created} obblighi creati, {skipped} già presenti.', '{created} obligations created, {skipped} already existed.', '{created} Pflichten erstellt, {skipped} waren bereits vorhanden.', '{created} obligations créées, {skipped} déjà présentes.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function cockpit(): array
    {
        return [
            'STATSURVEY.UI.cockpit.subtitle' => ['Controlla i valori calcolati, apri un numero per vedere formula e record di origine e correggilo con una motivazione.', 'Review the computed values, open a number to see its formula and source records, and correct it with a reason.', 'Berechnete Werte prüfen, eine Zahl öffnen, um Formel und Quelldatensätze zu sehen, und sie mit Begründung korrigieren.', 'Vérifiez les valeurs calculées, ouvrez un chiffre pour voir sa formule et ses enregistrements source, et corrigez-le avec un motif.'],
            'STATSURVEY.UI.cockpit.exportBlocked' => ['L’esportazione è bloccata finché restano errori di plausibilità: correggi i campi segnalati e ricontrolla.', 'The export is blocked while plausibility errors remain: correct the flagged fields and check again.', 'Der Export ist gesperrt, solange Plausibilitätsfehler bestehen: Korrigieren Sie die markierten Felder und prüfen Sie erneut.', 'L’export est bloqué tant que des erreurs de plausibilité subsistent : corrigez les champs signalés et vérifiez à nouveau.'],
            'STATSURVEY.UI.cockpit.errors' => ['Errori ({count})', 'Errors ({count})', 'Fehler ({count})', 'Erreurs ({count})'],
            'STATSURVEY.UI.cockpit.warnings' => ['Avvisi ({count})', 'Warnings ({count})', 'Warnungen ({count})', 'Avertissements ({count})'],
            'STATSURVEY.UI.cockpit.passed' => ['Controlli superati ({count})', 'Checks passed ({count})', 'Bestandene Prüfungen ({count})', 'Contrôles réussis ({count})'],
            'STATSURVEY.UI.cockpit.ok' => ['OK', 'OK', 'OK', 'OK'],
            'STATSURVEY.UI.cockpit.expectedActual' => ['(atteso {expected}, rilevato {actual})', '(expected {expected}, actual {actual})', '(erwartet {expected}, tatsächlich {actual})', '(attendu {expected}, constaté {actual})'],
            'STATSURVEY.UI.cockpit.computed' => ['Calcolato', 'Computed', 'Berechnet', 'Calculé'],
            'STATSURVEY.UI.cockpit.flagged' => ['Da verificare', 'To review', 'Zu prüfen', 'À vérifier'],
            'STATSURVEY.UI.cockpit.openDrilldown' => ['Apri il dettaglio di {field}: {value}', 'Open the detail of {field}: {value}', 'Details zu {field} öffnen: {value}', 'Ouvrir le détail de {field} : {value}'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function drawer(): array
    {
        return [
            'STATSURVEY.UI.drawer.officialValue' => ['Valore ufficiale', 'Official value', 'Offizieller Wert', 'Valeur officielle'],
            'STATSURVEY.UI.drawer.overridden' => ['Corretto a mano', 'Manually overridden', 'Manuell korrigiert', 'Corrigé manuellement'],
            'STATSURVEY.UI.drawer.formula' => ['Formula e mappatura', 'Formula and mapping', 'Formel und Zuordnung', 'Formule et correspondance'],
            'STATSURVEY.UI.drawer.noMapping' => ['Questo campo non ha una regola di mappatura: il valore non è calcolato dai dati.', 'This field has no mapping rule: its value is not computed from the data.', 'Für dieses Feld gibt es keine Zuordnungsregel: Der Wert wird nicht aus den Daten berechnet.', 'Ce champ n’a pas de règle de correspondance : sa valeur n’est pas calculée à partir des données.'],
            'STATSURVEY.UI.drawer.noFilters' => ['Nessun filtro', 'No filters', 'Keine Filter', 'Aucun filtre'],
            'STATSURVEY.UI.drawer.records' => ['Record sottostanti', 'Underlying records', 'Zugrunde liegende Datensätze', 'Enregistrements sous-jacents'],
            'STATSURVEY.UI.lineage.GL_LINES' => ['Righe di contabilità generale', 'General ledger lines', 'Hauptbuchzeilen', 'Lignes du grand livre'],
            'STATSURVEY.UI.lineage.PAYSLIPS' => ['Cedolini paga', 'Payslips', 'Lohnabrechnungen', 'Fiches de paie'],
            'STATSURVEY.UI.lineage.ASSETS' => ['Cespiti', 'Fixed assets', 'Anlagegüter', 'Immobilisations'],
            'STATSURVEY.UI.lineage.INVOICES' => ['Fatture', 'Invoices', 'Rechnungen', 'Factures'],
            'STATSURVEY.UI.lineage.ORDERS' => ['Ordini', 'Orders', 'Aufträge', 'Commandes'],
            'STATSURVEY.UI.lineage.VACANCIES' => ['Posizioni aperte', 'Vacancies', 'Offene Stellen', 'Postes vacants'],
            'STATSURVEY.UI.lineage.STAYS' => ['Soggiorni', 'Stays', 'Aufenthalte', 'Séjours'],
            'STATSURVEY.UI.lineage.POS_SALES' => ['Vendite di cassa', 'Point-of-sale sales', 'Kassenverkäufe', 'Ventes en caisse'],
            'STATSURVEY.UI.lineage.TIME' => ['Ore e presenze', 'Time and attendance', 'Zeiterfassung', 'Temps et présences'],
            'STATSURVEY.UI.override.title' => ['Correzione manuale', 'Manual override', 'Manuelle Korrektur', 'Correction manuelle'],
            'STATSURVEY.UI.override.current' => ['Correzione attiva', 'Active override', 'Aktive Korrektur', 'Correction active'],
            'STATSURVEY.UI.override.value' => ['Valore corretto', 'Corrected value', 'Korrigierter Wert', 'Valeur corrigée'],
            'STATSURVEY.UI.override.reason' => ['Motivazione', 'Reason', 'Begründung', 'Motif'],
            'STATSURVEY.UI.override.reasonHint' => ['Obbligatoria: resta nella traccia di audit del valore ufficiale.', 'Required: it stays in the audit trail of the official value.', 'Pflichtfeld: Sie bleibt im Audit-Trail des offiziellen Werts.', 'Obligatoire : il reste dans la piste d’audit de la valeur officielle.'],
            'STATSURVEY.UI.override.save' => ['Applica la correzione', 'Apply the override', 'Korrektur anwenden', 'Appliquer la correction'],
            'STATSURVEY.UI.override.clear' => ['Rimuovi la correzione', 'Clear the override', 'Korrektur entfernen', 'Supprimer la correction'],
            'STATSURVEY.UI.override.saved' => ['Correzione applicata: i controlli di plausibilità sono stati rieseguiti.', 'Override applied: the plausibility checks were run again.', 'Korrektur angewendet: Die Plausibilitätsprüfungen wurden erneut ausgeführt.', 'Correction appliquée : les contrôles de plausibilité ont été relancés.'],
            'STATSURVEY.UI.override.cleared' => ['Correzione rimossa: torna il valore calcolato.', 'Override removed: the computed value applies again.', 'Korrektur entfernt: Der berechnete Wert gilt wieder.', 'Correction supprimée : la valeur calculée s’applique à nouveau.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function submission(): array
    {
        return [
            'STATSURVEY.UI.submission.open' => ['Trasmissione e ricevuta', 'Submission and receipt', 'Übermittlung und Bestätigung', 'Transmission et accusé de réception'],
            'STATSURVEY.UI.submission.title' => ['Trasmissione e ricevuta di protocollo', 'Submission and protocol receipt', 'Übermittlung und Eingangsbestätigung', 'Transmission et accusé de réception'],
            'STATSURVEY.UI.submission.exportTitle' => ['File ufficiale', 'Official file', 'Offizielle Datei', 'Fichier officiel'],
            'STATSURVEY.UI.submission.blockedTitle' => ['Esportazione bloccata', 'Export blocked', 'Export gesperrt', 'Export bloqué'],
            'STATSURVEY.UI.submission.blockedExplanation' => ['I controlli di plausibilità hanno trovato errori: il file ufficiale non può essere scaricato finché non li correggi.', 'The plausibility checks found errors: the official file cannot be downloaded until you correct them.', 'Die Plausibilitätsprüfungen haben Fehler gefunden: Die offizielle Datei kann erst nach deren Korrektur heruntergeladen werden.', 'Les contrôles de plausibilité ont relevé des erreurs : le fichier officiel ne peut pas être téléchargé tant que vous ne les avez pas corrigées.'],
            'STATSURVEY.UI.submission.confirmWarnings' => ['Ci sono avvisi di plausibilità. Scaricare comunque il file ufficiale?', 'There are plausibility warnings. Download the official file anyway?', 'Es gibt Plausibilitätswarnungen. Die offizielle Datei trotzdem herunterladen?', 'Il y a des avertissements de plausibilité. Télécharger quand même le fichier officiel ?'],
            'STATSURVEY.UI.submission.receiptTitle' => ['Ricevuta di protocollo', 'Protocol receipt', 'Eingangsbestätigung', 'Accusé de réception'],
            'STATSURVEY.UI.submission.submittedAt' => ['Data di trasmissione', 'Submission date', 'Übermittlungsdatum', 'Date de transmission'],
            'STATSURVEY.UI.submission.acknowledged' => ['Ricevuta dall’ente', 'Acknowledged by the authority', 'Von der Behörde bestätigt', 'Reçu par l’autorité'],
            'STATSURVEY.UI.submission.receiptFile' => ['File della ricevuta (PDF, XML, PNG o JPG, max 5 MB)', 'Receipt file (PDF, XML, PNG or JPG, max 5 MB)', 'Bestätigungsdatei (PDF, XML, PNG oder JPG, max. 5 MB)', 'Fichier de l’accusé (PDF, XML, PNG ou JPG, max. 5 Mo)'],
            'STATSURVEY.UI.submission.receiptAttached' => ['Ricevuta allegata', 'Receipt attached', 'Bestätigung angehängt', 'Accusé joint'],
            'STATSURVEY.UI.submission.fileTooLarge' => ['Il file supera i 5 MB.', 'The file is larger than 5 MB.', 'Die Datei ist grösser als 5 MB.', 'Le fichier dépasse 5 Mo.'],
            'STATSURVEY.UI.submission.fileType' => ['Formato non ammesso: usa PDF, XML, PNG o JPG.', 'File type not allowed: use PDF, XML, PNG or JPG.', 'Dateityp nicht zulässig: PDF, XML, PNG oder JPG verwenden.', 'Type de fichier non autorisé : utilisez PDF, XML, PNG ou JPG.'],
            'STATSURVEY.UI.submission.register' => ['Registra la ricevuta', 'Register the receipt', 'Bestätigung erfassen', 'Enregistrer l’accusé'],
            'STATSURVEY.UI.submission.registered' => ['Ricevuta registrata.', 'Receipt registered.', 'Bestätigung erfasst.', 'Accusé enregistré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function mapping(): array
    {
        return [
            'STATSURVEY.UI.mapping.subtitle' => ['Quali dati del gestionale alimentano ciascun campo di ogni rilevazione. Le regole di sistema sono di sola lettura.', 'Which ERP data feeds each field of every survey. System rules are read-only.', 'Welche ERP-Daten jedes Feld jeder Erhebung speisen. Systemregeln sind schreibgeschützt.', 'Quelles données de l’ERP alimentent chaque champ de chaque enquête. Les règles système sont en lecture seule.'],
            'STATSURVEY.UI.mapping.new' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'STATSURVEY.UI.mapping.createTitle' => ['Nuova regola di mappatura', 'New mapping rule', 'Neue Zuordnungsregel', 'Nouvelle règle de correspondance'],
            'STATSURVEY.UI.mapping.editTitle' => ['Modifica la regola di mappatura', 'Edit the mapping rule', 'Zuordnungsregel bearbeiten', 'Modifier la règle de correspondance'],
            'STATSURVEY.UI.mapping.viewTitle' => ['Regola di mappatura di sistema', 'System mapping rule', 'System-Zuordnungsregel', 'Règle de correspondance système'],
            'STATSURVEY.UI.mapping.systemReadOnly' => ['Questa è una regola di sistema: puoi consultarla ma non modificarla né eliminarla.', 'This is a system rule: you can read it but not change or delete it.', 'Dies ist eine Systemregel: Sie kann gelesen, aber nicht geändert oder gelöscht werden.', 'Il s’agit d’une règle système : vous pouvez la consulter mais pas la modifier ni la supprimer.'],
            'STATSURVEY.UI.mapping.system' => ['Sistema', 'System', 'System', 'Système'],
            'STATSURVEY.UI.mapping.custom' => ['Personalizzata', 'Custom', 'Benutzerdefiniert', 'Personnalisée'],
            'STATSURVEY.UI.mapping.fieldCode' => ['Codice del campo', 'Field code', 'Feldcode', 'Code du champ'],
            'STATSURVEY.UI.mapping.signPositive' => ['+1 (positivo)', '+1 (positive)', '+1 (positiv)', '+1 (positif)'],
            'STATSURVEY.UI.mapping.signNegative' => ['−1 (negativo)', '−1 (negative)', '−1 (negativ)', '−1 (négatif)'],
            'STATSURVEY.UI.mapping.filtersHint' => ['Oggetto JSON, ad esempio {"account_prefix": "3"}. Vuoto significa nessun filtro.', 'JSON object, for example {"account_prefix": "3"}. Empty means no filter.', 'JSON-Objekt, zum Beispiel {"account_prefix": "3"}. Leer bedeutet kein Filter.', 'Objet JSON, par exemple {"account_prefix": "3"}. Vide signifie aucun filtre.'],
            'STATSURVEY.UI.mapping.filtersInvalid' => ['Il testo non è un oggetto JSON valido.', 'The text is not a valid JSON object.', 'Der Text ist kein gültiges JSON-Objekt.', 'Le texte n’est pas un objet JSON valide.'],
            'STATSURVEY.UI.mapping.confirmDelete' => ['Eliminare questa regola di mappatura?', 'Delete this mapping rule?', 'Diese Zuordnungsregel löschen?', 'Supprimer cette règle de correspondance ?'],
        ];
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
}
