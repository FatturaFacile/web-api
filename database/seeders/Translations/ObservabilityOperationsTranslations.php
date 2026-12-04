<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the observability operations (Issue #261): golden signals dashboard, trace and log explorer, alert rules / incidents / runbooks /
 * maintenance console, SLO report and the public status page. The codes the API reports are keys too: OBSERVABILITY.OPS.COMPONENT.<UPPER>,
 * OBSERVABILITY.OPS.SEVERITY.<UPPER>, OBSERVABILITY.OPS.INCIDENT_STATUS.<UPPER>, OBSERVABILITY.OPS.METRIC.<UPPER>, OBSERVABILITY.OPS.CHANNEL.<UPPER>,
 * OBSERVABILITY.OPS.SLO.STATUS.<UPPER>, OBSERVABILITY.OPS.STATUS_PAGE.OVERALL.<UPPER>. Each entry is [it, en, de, fr]; technical acronyms
 * (SLO, SDI, p50/p95/p99, 5xx) stay untranslated.
 */
final class ObservabilityOperationsTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::signals(),
            self::explorer(),
            self::alerting(),
            self::fields(),
            self::codes(),
            self::statusPage(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.OBSERVABILITY_SIGNALS' => ['Segnali principali e SLO', 'Golden signals and SLO', 'Golden Signals und SLO', 'Signaux clés et SLO'],
            'NAV.OBSERVABILITY_EXPLORER' => ['Esplora tracce e log', 'Trace and log explorer', 'Trace- und Log-Explorer', 'Explorateur de traces et de journaux'],
            'NAV.OBSERVABILITY_ALERTING' => ['Allarmi, incidenti e runbook', 'Alerts, incidents and runbooks', 'Alarme, Vorfälle und Runbooks', 'Alertes, incidents et runbooks'],
            'PAGE_TITLE.OBSERVABILITY_SIGNALS' => ['Segnali principali (latenza, traffico, errori, saturazione)', 'Golden signals (latency, traffic, errors, saturation)', 'Golden Signals (Latenz, Traffic, Fehler, Sättigung)', 'Signaux clés (latence, trafic, erreurs, saturation)'],
            'PAGE_TITLE.OBSERVABILITY_EXPLORER' => ['Esplora tracce distribuite e log', 'Distributed trace and log explorer', 'Explorer für verteilte Traces und Logs', 'Explorateur de traces distribuées et de journaux'],
            'PAGE_TITLE.OBSERVABILITY_ALERTING' => ['Regole di allarme, incidenti e runbook', 'Alert rules, incidents and runbooks', 'Alarmregeln, Vorfälle und Runbooks', 'Règles d\'alerte, incidents et runbooks'],
            'OBSERVABILITY.OPS.TAG.PUBLIC' => ['Pubblico', 'Public', 'Öffentlich', 'Public'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function signals(): array
    {
        return [
            'OBSERVABILITY.OPS.SIGNALS.SUBTITLE' => ['Latenza p50/p95/p99, traffico, errori 5xx e saturazione, aggiornati ogni 30 secondi.', 'p50/p95/p99 latency, traffic, 5xx errors and saturation, refreshed every 30 seconds.', 'Latenz p50/p95/p99, Traffic, 5xx-Fehler und Sättigung, alle 30 Sekunden aktualisiert.', 'Latence p50/p95/p99, trafic, erreurs 5xx et saturation, actualisés toutes les 30 secondes.'],
            'OBSERVABILITY.OPS.SIGNALS.NO_DATA' => ['Nessuna metrica registrata nella finestra: gli istantanee vengono create ogni minuto dallo scheduler.', 'No metrics recorded in this window: snapshots are taken every minute by the scheduler.', 'Keine Metriken im Zeitfenster: Der Scheduler erstellt jede Minute einen Schnappschuss.', 'Aucune métrique enregistrée dans cette fenêtre : le planificateur crée un instantané chaque minute.'],
            'OBSERVABILITY.OPS.SIGNALS.P50' => ['Latenza p50', 'Latency p50', 'Latenz p50', 'Latence p50'],
            'OBSERVABILITY.OPS.SIGNALS.P95' => ['Latenza p95', 'Latency p95', 'Latenz p95', 'Latence p95'],
            'OBSERVABILITY.OPS.SIGNALS.P99' => ['Latenza p99', 'Latency p99', 'Latenz p99', 'Latence p99'],
            'OBSERVABILITY.OPS.SIGNALS.TRAFFIC' => ['Richieste al secondo', 'Requests per second', 'Anfragen pro Sekunde', 'Requêtes par seconde'],
            'OBSERVABILITY.OPS.SIGNALS.ERROR_RATE' => ['Tasso di errori 5xx', '5xx error rate', '5xx-Fehlerrate', 'Taux d\'erreurs 5xx'],
            'OBSERVABILITY.OPS.SIGNALS.QUEUE_DEPTH' => ['Job in coda', 'Queued jobs', 'Jobs in der Warteschlange', 'Jobs en file d\'attente'],
            'OBSERVABILITY.OPS.SIGNALS.WORKERS' => ['Worker attivi', 'Active workers', 'Aktive Worker', 'Workers actifs'],
            'OBSERVABILITY.OPS.SIGNALS.CACHE_HIT' => ['Cache hit', 'Cache hit ratio', 'Cache-Trefferquote', 'Taux de succès du cache'],
            'OBSERVABILITY.OPS.SIGNALS.LATENCY' => ['Latenza (ms)', 'Latency (ms)', 'Latenz (ms)', 'Latence (ms)'],
            'OBSERVABILITY.OPS.SIGNALS.TRAFFIC_AND_ERRORS' => ['Traffico ed errori', 'Traffic and errors', 'Traffic und Fehler', 'Trafic et erreurs'],
            'OBSERVABILITY.OPS.SIGNALS.SATURATION' => ['Saturazione (coda e connessioni DB)', 'Saturation (queue and DB connections)', 'Sättigung (Warteschlange und DB-Verbindungen)', 'Saturation (file et connexions BD)'],
            'OBSERVABILITY.OPS.SIGNALS.LAST_SNAPSHOT' => ['Ultimo rilevamento:', 'Last snapshot:', 'Letzter Schnappschuss:', 'Dernier instantané :'],
            'OBSERVABILITY.OPS.SLO.TITLE' => ['Obiettivi di servizio (SLO) e budget di errore', 'Service level objectives (SLO) and error budget', 'Service-Level-Ziele (SLO) und Fehlerbudget', 'Objectifs de niveau de service (SLO) et budget d\'erreur'],
            'OBSERVABILITY.OPS.SLO.AVAILABILITY' => ['Disponibilità', 'Availability', 'Verfügbarkeit', 'Disponibilité'],
            'OBSERVABILITY.OPS.SLO.TARGET' => ['Obiettivo', 'Target', 'Ziel', 'Objectif'],
            'OBSERVABILITY.OPS.SLO.LATENCY_COMPLIANCE' => ['Richieste entro la soglia di latenza', 'Requests within the latency target', 'Anfragen innerhalb des Latenzziels', 'Requêtes dans l\'objectif de latence'],
            'OBSERVABILITY.OPS.SLO.ERROR_BUDGET' => ['Budget di errore residuo', 'Error budget remaining', 'Verbleibendes Fehlerbudget', 'Budget d\'erreur restant'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function explorer(): array
    {
        return [
            'OBSERVABILITY.OPS.EXPLORER.SUBTITLE' => ['Cerca richieste, query lente e righe di log per ID di correlazione, ID di traccia, azienda, stato e periodo.', 'Search requests, slow queries and log lines by correlation ID, trace ID, tenant, status and time frame.', 'Anfragen, langsame Abfragen und Logzeilen nach Korrelations-ID, Trace-ID, Mandant, Status und Zeitraum durchsuchen.', 'Recherchez requêtes, requêtes lentes et lignes de journal par ID de corrélation, ID de trace, entreprise, statut et période.'],
            'OBSERVABILITY.OPS.EXPLORER.LAST_FAILURE' => ['L\'ultima chiamata fallita di questa sessione può essere cercata direttamente.', 'The last failed call of this session can be searched directly.', 'Der letzte fehlgeschlagene Aufruf dieser Sitzung kann direkt gesucht werden.', 'Le dernier appel en échec de cette session peut être recherché directement.'],
            'OBSERVABILITY.OPS.EXPLORER.SEARCH_FAILURE' => ['Cerca questa chiamata', 'Search this call', 'Diesen Aufruf suchen', 'Rechercher cet appel'],
            'OBSERVABILITY.OPS.EXPLORER.CORRELATION_ID' => ['ID di correlazione', 'Correlation ID', 'Korrelations-ID', 'ID de corrélation'],
            'OBSERVABILITY.OPS.EXPLORER.TRACE_ID' => ['ID di traccia', 'Trace ID', 'Trace-ID', 'ID de trace'],
            'OBSERVABILITY.OPS.EXPLORER.TENANT_ID' => ['ID azienda', 'Tenant ID', 'Mandanten-ID', 'ID de l\'entreprise'],
            'OBSERVABILITY.OPS.EXPLORER.ROUTE' => ['Percorso', 'Route', 'Route', 'Route'],
            'OBSERVABILITY.OPS.EXPLORER.STATUS' => ['Stato HTTP', 'HTTP status', 'HTTP-Status', 'Statut HTTP'],
            'OBSERVABILITY.OPS.EXPLORER.SEARCH' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'OBSERVABILITY.OPS.EXPLORER.HINT' => ['Inserisci almeno un criterio per cercare.', 'Enter at least one criterion to search.', 'Geben Sie mindestens ein Kriterium ein.', 'Saisissez au moins un critère de recherche.'],
            'OBSERVABILITY.OPS.EXPLORER.EMPTY' => ['Nessun risultato per questi criteri.', 'No result for these criteria.', 'Keine Ergebnisse für diese Kriterien.', 'Aucun résultat pour ces critères.'],
            'OBSERVABILITY.OPS.EXPLORER.TAB_REQUESTS' => ['Richieste', 'Requests', 'Anfragen', 'Requêtes'],
            'OBSERVABILITY.OPS.EXPLORER.TAB_QUERIES' => ['Query lente', 'Slow queries', 'Langsame Abfragen', 'Requêtes lentes'],
            'OBSERVABILITY.OPS.EXPLORER.TAB_LOGS' => ['Log', 'Logs', 'Logs', 'Journaux'],
            'OBSERVABILITY.OPS.COL.TIME' => ['Ora', 'Time', 'Zeit', 'Heure'],
            'OBSERVABILITY.OPS.COL.REQUEST' => ['Richiesta', 'Request', 'Anfrage', 'Requête'],
            'OBSERVABILITY.OPS.COL.DURATION_MS' => ['Durata (ms)', 'Duration (ms)', 'Dauer (ms)', 'Durée (ms)'],
            'OBSERVABILITY.OPS.COL.DB_QUERIES' => ['Query DB', 'DB queries', 'DB-Abfragen', 'Requêtes BD'],
            'OBSERVABILITY.OPS.COL.LEVEL' => ['Livello', 'Level', 'Stufe', 'Niveau'],
            'OBSERVABILITY.OPS.COL.MESSAGE' => ['Messaggio', 'Message', 'Nachricht', 'Message'],
            'OBSERVABILITY.OPS.ACTION.CLEAR' => ['Azzera', 'Clear', 'Zurücksetzen', 'Effacer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function alerting(): array
    {
        return [
            'OBSERVABILITY.OPS.ALERTING.SUBTITLE' => ['Regole di allarme con soglie, incidenti attivi, runbook di intervento e finestre di manutenzione.', 'Alert rules with thresholds, active incidents, remediation runbooks and maintenance windows.', 'Alarmregeln mit Schwellenwerten, aktive Vorfälle, Runbooks zur Behebung und Wartungsfenster.', 'Règles d\'alerte avec seuils, incidents actifs, runbooks de remédiation et fenêtres de maintenance.'],
            'OBSERVABILITY.OPS.ALERTING.TAB_INCIDENTS' => ['Incidenti', 'Incidents', 'Vorfälle', 'Incidents'],
            'OBSERVABILITY.OPS.ALERTING.TAB_RULES' => ['Regole', 'Rules', 'Regeln', 'Règles'],
            'OBSERVABILITY.OPS.ALERTING.TAB_RUNBOOKS' => ['Runbook', 'Runbooks', 'Runbooks', 'Runbooks'],
            'OBSERVABILITY.OPS.ALERTING.TAB_MAINTENANCE' => ['Manutenzione', 'Maintenance', 'Wartung', 'Maintenance'],
            'OBSERVABILITY.OPS.ALERTING.RULE_FORM' => ['Regola di allarme', 'Alert rule', 'Alarmregel', 'Règle d\'alerte'],
            'OBSERVABILITY.OPS.ALERTING.RUNBOOK_FORM' => ['Runbook', 'Runbook', 'Runbook', 'Runbook'],
            'OBSERVABILITY.OPS.ALERTING.MAINTENANCE_FORM' => ['Finestra di manutenzione', 'Maintenance window', 'Wartungsfenster', 'Fenêtre de maintenance'],
            'OBSERVABILITY.OPS.ALERTING.PUBLISH_FORM' => ['Pubblicazione sulla pagina di stato', 'Publication on the status page', 'Veröffentlichung auf der Statusseite', 'Publication sur la page de statut'],
            'OBSERVABILITY.OPS.ACTION.ACKNOWLEDGE' => ['Prendi in carico', 'Acknowledge', 'Bestätigen', 'Prendre en charge'],
            'OBSERVABILITY.OPS.ACTION.RESOLVE' => ['Risolvi', 'Resolve', 'Beheben', 'Résoudre'],
            'OBSERVABILITY.OPS.ACTION.PUBLISH' => ['Pubblica', 'Publish', 'Veröffentlichen', 'Publier'],
            'OBSERVABILITY.OPS.ACTION.RUNBOOK' => ['Runbook', 'Runbook', 'Runbook', 'Runbook'],
            'OBSERVABILITY.OPS.ACTION.NEW_RULE' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'OBSERVABILITY.OPS.ACTION.NEW_RUNBOOK' => ['Nuovo runbook', 'New runbook', 'Neues Runbook', 'Nouveau runbook'],
            'OBSERVABILITY.OPS.ACTION.NEW_MAINTENANCE' => ['Pianifica manutenzione', 'Schedule maintenance', 'Wartung planen', 'Planifier une maintenance'],
            'OBSERVABILITY.OPS.ACTION.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'OBSERVABILITY.OPS.ACTION.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'OBSERVABILITY.OPS.ACTION.VIEW' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'OBSERVABILITY.OPS.ACTION.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'OBSERVABILITY.OPS.ACTION.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'OBSERVABILITY.OPS.ACTION.ADD_CHANNEL' => ['Aggiungi canale', 'Add channel', 'Kanal hinzufügen', 'Ajouter un canal'],
            'OBSERVABILITY.OPS.COL.INCIDENT' => ['Incidente', 'Incident', 'Vorfall', 'Incident'],
            'OBSERVABILITY.OPS.COL.SEVERITY' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'OBSERVABILITY.OPS.COL.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'OBSERVABILITY.OPS.COL.COMPONENT' => ['Componente', 'Component', 'Komponente', 'Composant'],
            'OBSERVABILITY.OPS.COL.VALUE' => ['Valore / soglia', 'Value / threshold', 'Wert / Schwellenwert', 'Valeur / seuil'],
            'OBSERVABILITY.OPS.COL.OPENED' => ['Aperto il', 'Opened', 'Eröffnet', 'Ouvert le'],
            'OBSERVABILITY.OPS.COL.RULE' => ['Regola', 'Rule', 'Regel', 'Règle'],
            'OBSERVABILITY.OPS.COL.RULES' => ['Regole', 'Rules', 'Regeln', 'Règles'],
            'OBSERVABILITY.OPS.COL.CONDITION' => ['Condizione', 'Condition', 'Bedingung', 'Condition'],
            'OBSERVABILITY.OPS.COL.OPEN_INCIDENTS' => ['Incidenti aperti', 'Open incidents', 'Offene Vorfälle', 'Incidents ouverts'],
            'OBSERVABILITY.OPS.COL.ENABLED' => ['Attiva', 'Enabled', 'Aktiv', 'Active'],
            'OBSERVABILITY.OPS.COL.RUNBOOK' => ['Runbook', 'Runbook', 'Runbook', 'Runbook'],
            'OBSERVABILITY.OPS.COL.STEPS' => ['Passi', 'Steps', 'Schritte', 'Étapes'],
            'OBSERVABILITY.OPS.COL.TITLE' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'OBSERVABILITY.OPS.COL.STARTS' => ['Inizio', 'Starts', 'Beginn', 'Début'],
            'OBSERVABILITY.OPS.COL.ENDS' => ['Fine', 'Ends', 'Ende', 'Fin'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'OBSERVABILITY.OPS.FIELD.METRIC' => ['Metrica', 'Metric', 'Metrik', 'Métrique'],
            'OBSERVABILITY.OPS.FIELD.OPERATOR' => ['Operatore', 'Operator', 'Operator', 'Opérateur'],
            'OBSERVABILITY.OPS.FIELD.THRESHOLD' => ['Soglia', 'Threshold', 'Schwellenwert', 'Seuil'],
            'OBSERVABILITY.OPS.FIELD.WINDOW' => ['Finestra di valutazione (minuti)', 'Evaluation window (minutes)', 'Auswertungsfenster (Minuten)', 'Fenêtre d\'évaluation (minutes)'],
            'OBSERVABILITY.OPS.FIELD.COOLDOWN' => ['Pausa tra le notifiche (minuti)', 'Cooldown between notifications (minutes)', 'Pause zwischen Benachrichtigungen (Minuten)', 'Délai entre notifications (minutes)'],
            'OBSERVABILITY.OPS.FIELD.CONSECUTIVE' => ['Violazioni consecutive', 'Consecutive breaches', 'Aufeinanderfolgende Verletzungen', 'Dépassements consécutifs'],
            'OBSERVABILITY.OPS.FIELD.TENANT' => ['Limita a un\'azienda (ID, facoltativo)', 'Limit to one tenant (ID, optional)', 'Auf einen Mandanten beschränken (ID, optional)', 'Limiter à une entreprise (ID, facultatif)'],
            'OBSERVABILITY.OPS.FIELD.CHANNELS' => ['Canali di notifica', 'Notification channels', 'Benachrichtigungskanäle', 'Canaux de notification'],
            'OBSERVABILITY.OPS.FIELD.SUMMARY' => ['Sintesi', 'Summary', 'Zusammenfassung', 'Résumé'],
            'OBSERVABILITY.OPS.FIELD.STEPS' => ['Passi di intervento (uno per riga: titolo | dettaglio)', 'Remediation steps (one per line: title | detail)', 'Behebungsschritte (einer pro Zeile: Titel | Detail)', 'Étapes de remédiation (une par ligne : titre | détail)'],
            'OBSERVABILITY.OPS.FIELD.DIAGNOSTICS' => ['Controlli diagnostici (etichetta | comando)', 'Diagnostic checks (label | command)', 'Diagnoseprüfungen (Bezeichnung | Befehl)', 'Vérifications de diagnostic (libellé | commande)'],
            'OBSERVABILITY.OPS.FIELD.ESCALATION' => ['Escalation (livello | contatto | dopo minuti)', 'Escalation (level | contact | after minutes)', 'Eskalation (Stufe | Kontakt | nach Minuten)', 'Escalade (niveau | contact | après minutes)'],
            'OBSERVABILITY.OPS.FIELD.ROTATION' => ['Turno di reperibilità', 'On-call rotation', 'Bereitschaftsrotation', 'Rotation d\'astreinte'],
            'OBSERVABILITY.OPS.FIELD.TIMEZONE' => ['Fuso orario', 'Time zone', 'Zeitzone', 'Fuseau horaire'],
            'OBSERVABILITY.OPS.FIELD.HANDOFF' => ['Cambio turno', 'Handoff', 'Übergabe', 'Passation'],
            'OBSERVABILITY.OPS.FIELD.MEMBERS' => ['Reperibili (nome | contatto)', 'On-call members (name | contact)', 'Bereitschaftsmitglieder (Name | Kontakt)', 'Membres d\'astreinte (nom | contact)'],
            'OBSERVABILITY.OPS.FIELD.MESSAGE' => ['Messaggio', 'Message', 'Nachricht', 'Message'],
            'OBSERVABILITY.OPS.FIELD.COMPONENTS' => ['Componenti interessati (vuoto = tutta la piattaforma)', 'Affected components (empty = whole platform)', 'Betroffene Komponenten (leer = gesamte Plattform)', 'Composants concernés (vide = toute la plateforme)'],
            'OBSERVABILITY.OPS.FIELD.SHOW_PUBLIC' => ['Mostra sulla pagina di stato pubblica', 'Show on the public status page', 'Auf der öffentlichen Statusseite anzeigen', 'Afficher sur la page de statut publique'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function codes(): array
    {
        return [
            'OBSERVABILITY.OPS.COMPONENT.CORE_API' => ['API principale', 'Core API', 'Core-API', 'API principale'],
            'OBSERVABILITY.OPS.COMPONENT.ELECTRONIC_INVOICING' => ['Fatturazione elettronica (SDI)', 'Electronic invoicing (SDI)', 'Elektronische Rechnungsstellung (SDI)', 'Facturation électronique (SDI)'],
            'OBSERVABILITY.OPS.COMPONENT.AUTHENTICATION' => ['Autenticazione', 'Authentication', 'Authentifizierung', 'Authentification'],
            'OBSERVABILITY.OPS.COMPONENT.BACKGROUND_WORKERS' => ['Elaborazioni in background', 'Background workers', 'Hintergrundverarbeitung', 'Traitements en arrière-plan'],
            'OBSERVABILITY.OPS.COMPONENT.DATABASE' => ['Database', 'Database', 'Datenbank', 'Base de données'],
            'OBSERVABILITY.OPS.SEVERITY.INFO' => ['Informativo', 'Info', 'Information', 'Information'],
            'OBSERVABILITY.OPS.SEVERITY.WARNING' => ['Avviso', 'Warning', 'Warnung', 'Avertissement'],
            'OBSERVABILITY.OPS.SEVERITY.CRITICAL' => ['Critico', 'Critical', 'Kritisch', 'Critique'],
            'OBSERVABILITY.OPS.INCIDENT_STATUS.OPEN' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'OBSERVABILITY.OPS.INCIDENT_STATUS.ACKNOWLEDGED' => ['Preso in carico', 'Acknowledged', 'Bestätigt', 'Pris en charge'],
            'OBSERVABILITY.OPS.INCIDENT_STATUS.RESOLVED' => ['Risolto', 'Resolved', 'Behoben', 'Résolu'],
            'OBSERVABILITY.OPS.METRIC.HTTP_P95_MS' => ['Latenza HTTP p95 (ms)', 'HTTP latency p95 (ms)', 'HTTP-Latenz p95 (ms)', 'Latence HTTP p95 (ms)'],
            'OBSERVABILITY.OPS.METRIC.HTTP_P99_MS' => ['Latenza HTTP p99 (ms)', 'HTTP latency p99 (ms)', 'HTTP-Latenz p99 (ms)', 'Latence HTTP p99 (ms)'],
            'OBSERVABILITY.OPS.METRIC.HTTP_ERROR_RATE' => ['Tasso di errori HTTP 5xx (%)', 'HTTP 5xx error rate (%)', 'HTTP-5xx-Fehlerrate (%)', 'Taux d\'erreurs HTTP 5xx (%)'],
            'OBSERVABILITY.OPS.METRIC.QUEUE_DEPTH' => ['Job in coda', 'Queue depth', 'Warteschlangentiefe', 'Profondeur de la file'],
            'OBSERVABILITY.OPS.METRIC.QUEUE_FAILURE_RATE' => ['Tasso di job falliti (%)', 'Failed job rate (%)', 'Rate fehlgeschlagener Jobs (%)', 'Taux de jobs en échec (%)'],
            'OBSERVABILITY.OPS.METRIC.WORKERS_ACTIVE' => ['Worker attivi', 'Active workers', 'Aktive Worker', 'Workers actifs'],
            'OBSERVABILITY.OPS.METRIC.DB_SLOW_QUERIES' => ['Query lente', 'Slow queries', 'Langsame Abfragen', 'Requêtes lentes'],
            'OBSERVABILITY.OPS.METRIC.DB_CONNECTION_SATURATION' => ['Saturazione connessioni DB (%)', 'DB connection saturation (%)', 'DB-Verbindungssättigung (%)', 'Saturation des connexions BD (%)'],
            'OBSERVABILITY.OPS.METRIC.CONNECTORS_DOWN' => ['Connettori non raggiungibili', 'Connectors down', 'Nicht erreichbare Konnektoren', 'Connecteurs injoignables'],
            'OBSERVABILITY.OPS.METRIC.HEALTH_CHECK_FAILURES' => ['Controlli di salute falliti', 'Health check failures', 'Fehlgeschlagene Health-Checks', 'Échecs des contrôles de santé'],
            'OBSERVABILITY.OPS.CHANNEL.EMAIL' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'OBSERVABILITY.OPS.CHANNEL.WEBHOOK' => ['Webhook', 'Webhook', 'Webhook', 'Webhook'],
            'OBSERVABILITY.OPS.CHANNEL.SLACK' => ['Slack', 'Slack', 'Slack', 'Slack'],
            'OBSERVABILITY.OPS.CHANNEL.TEAMS' => ['Microsoft Teams', 'Microsoft Teams', 'Microsoft Teams', 'Microsoft Teams'],
            'OBSERVABILITY.OPS.SLO.STATUS' => ['Stato SLO', 'SLO status', 'SLO-Status', 'Statut SLO'],
            'OBSERVABILITY.OPS.SLO.STATUS.MEETING' => ['Rispettato', 'Meeting target', 'Eingehalten', 'Respecté'],
            'OBSERVABILITY.OPS.SLO.STATUS.AT_RISK' => ['A rischio', 'At risk', 'Gefährdet', 'À risque'],
            'OBSERVABILITY.OPS.SLO.STATUS.BREACHED' => ['Violato', 'Breached', 'Verletzt', 'Non respecté'],
            'OBSERVABILITY.OPS.SLO.STATUS.NO_DATA' => ['Nessun dato', 'No data', 'Keine Daten', 'Aucune donnée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function statusPage(): array
    {
        return [
            'OBSERVABILITY.OPS.STATUS_PAGE.TITLE' => ['Stato della piattaforma FatturaFacile', 'FatturaFacile platform status', 'Status der FatturaFacile-Plattform', 'État de la plateforme FatturaFacile'],
            'OBSERVABILITY.OPS.STATUS_PAGE.UNAVAILABLE' => ['Lo stato non è al momento disponibile. Riprova tra poco.', 'The status is not available right now. Please try again shortly.', 'Der Status ist derzeit nicht verfügbar. Bitte versuchen Sie es gleich erneut.', 'Le statut n\'est pas disponible pour le moment. Réessayez dans quelques instants.'],
            'OBSERVABILITY.OPS.STATUS_PAGE.OVERALL.OPERATIONAL' => ['Tutti i sistemi sono operativi', 'All systems operational', 'Alle Systeme sind betriebsbereit', 'Tous les systèmes sont opérationnels'],
            'OBSERVABILITY.OPS.STATUS_PAGE.OVERALL.DEGRADED' => ['Alcuni servizi sono degradati', 'Some services are degraded', 'Einige Dienste sind eingeschränkt', 'Certains services sont dégradés'],
            'OBSERVABILITY.OPS.STATUS_PAGE.OVERALL.OUTAGE' => ['Disservizio in corso', 'Service outage in progress', 'Dienststörung im Gange', 'Panne de service en cours'],
            'OBSERVABILITY.OPS.STATUS_PAGE.OVERALL.MAINTENANCE' => ['Manutenzione programmata in corso', 'Scheduled maintenance in progress', 'Geplante Wartung läuft', 'Maintenance planifiée en cours'],
            'OBSERVABILITY.OPS.STATUS_PAGE.COMPONENTS' => ['Componenti del servizio', 'Service components', 'Dienstkomponenten', 'Composants du service'],
            'OBSERVABILITY.OPS.STATUS_PAGE.UPTIME_90' => ['Disponibilità degli ultimi 90 giorni', 'Uptime over the last 90 days', 'Verfügbarkeit der letzten 90 Tage', 'Disponibilité des 90 derniers jours'],
            'OBSERVABILITY.OPS.STATUS_PAGE.ERROR_BUDGET' => ['Budget di errore residuo', 'Error budget remaining', 'Verbleibendes Fehlerbudget', 'Budget d\'erreur restant'],
            'OBSERVABILITY.OPS.STATUS_PAGE.UPCOMING_MAINTENANCE' => ['Manutenzione programmata', 'Scheduled maintenance', 'Geplante Wartung', 'Maintenance planifiée'],
            'OBSERVABILITY.OPS.STATUS_PAGE.INCIDENT_HISTORY' => ['Cronologia degli incidenti', 'Incident history', 'Vorfallhistorie', 'Historique des incidents'],
            'OBSERVABILITY.OPS.STATUS_PAGE.NO_INCIDENTS' => ['Nessun incidente negli ultimi 90 giorni.', 'No incidents in the last 90 days.', 'Keine Vorfälle in den letzten 90 Tagen.', 'Aucun incident au cours des 90 derniers jours.'],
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
