<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the security console (Mod 113, issue #359): navigation and page titles, the KPI cards, the access map and audit log, the active
 * sessions, the technical logs and trace inspector, the compliance export and the hash chain verification, and the labels of every enumeration.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms and names (Garante Privacy, IFPDT, nLPD, OFDo, SIEM, SHA-256, OpenTelemetry, IP, HTTP) stay untranslated.
 * Placeholders are written {name}.
 */
final class SiemAccessLogsFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::kpis(),
            self::columns(),
            self::access(),
            self::sessions(),
            self::technical(),
            self::compliance(),
            self::enumerations(),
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
            'SIEM.NAV.CONSOLE' => ['Sicurezza e log tecnici', 'Security and technical logs', 'Sicherheit und technische Protokolle', 'Sécurité et journaux techniques'],
            'SIEM.NAV.MY_SESSIONS' => ['I miei dispositivi', 'My devices', 'Meine Geräte', 'Mes appareils'],
            'PAGE_TITLE.SIEM' => ['Sicurezza, sessioni attive e log tecnici', 'Security, active sessions and technical logs', 'Sicherheit, aktive Sitzungen und technische Protokolle', 'Sécurité, sessions actives et journaux techniques'],
            'PAGE_TITLE.SIEM_MY_SESSIONS' => ['I miei dispositivi connessi', 'My signed-in devices', 'Meine angemeldeten Geräte', 'Mes appareils connectés'],
            'SIEM.SUBTITLE' => ['Accessi, sessioni, errori tecnici e verifica dell\'integrità dei log (SIEM)', 'Sign-ins, sessions, technical errors and log integrity verification (SIEM)', 'Anmeldungen, Sitzungen, technische Fehler und Integritätsprüfung der Protokolle (SIEM)', 'Connexions, sessions, erreurs techniques et vérification de l\'intégrité des journaux (SIEM)'],
            'SIEM.TAB.ACCESS' => ['Accessi e mappa', 'Access log and map', 'Zugriffe und Karte', 'Accès et carte'],
            'SIEM.TAB.SESSIONS' => ['Sessioni attive', 'Active sessions', 'Aktive Sitzungen', 'Sessions actives'],
            'SIEM.TAB.TECHNICAL' => ['Log tecnici e trace', 'Technical logs and traces', 'Technische Protokolle und Traces', 'Journaux techniques et traces'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'SIEM.ACTION.RELOAD' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'SIEM.ACTION.COMPLIANCE' => ['Conformità e integrità', 'Compliance and integrity', 'Compliance und Integrität', 'Conformité et intégrité'],
            'SIEM.ACTION.SEARCH' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'SIEM.ACTION.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'SIEM.ERROR.FORBIDDEN' => ['Non hai i permessi per vedere questa sezione.', 'You do not have permission to see this section.', 'Sie haben keine Berechtigung für diesen Bereich.', 'Vous n\'avez pas l\'autorisation de voir cette section.'],
            'SIEM.ERROR.VALIDATION' => ['I dati inseriti non sono validi.', 'The data entered is not valid.', 'Die eingegebenen Daten sind ungültig.', 'Les données saisies ne sont pas valides.'],
            'SIEM.ERROR.GENERIC' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L\'opération a échoué. Réessayez.'],
            'SIEM.NOTICE.SESSION_REVOKED' => ['La sessione è stata terminata.', 'The session has been ended.', 'Die Sitzung wurde beendet.', 'La session a été terminée.'],
            'SIEM.NOTICE.SESSIONS_REVOKED' => ['Gli altri dispositivi sono stati disconnessi.', 'The other devices have been signed out.', 'Die anderen Geräte wurden abgemeldet.', 'Les autres appareils ont été déconnectés.'],
            'SIEM.NOTICE.EXPORT_READY' => ['Il pacchetto per l\'ispezione è pronto.', 'The inspection package is ready.', 'Das Prüfpaket ist bereit.', 'Le dossier d\'inspection est prêt.'],
            'SIEM.FILTER.EVENT_TYPE' => ['Tipo di evento', 'Event type', 'Ereignistyp', 'Type d\'événement'],
            'SIEM.FILTER.PLATFORM' => ['Piattaforma', 'Platform', 'Plattform', 'Plateforme'],
            'SIEM.FILTER.IP' => ['Indirizzo IP', 'IP address', 'IP-Adresse', 'Adresse IP'],
            'SIEM.FILTER.ANOMALIES_ONLY' => ['Solo anomalie', 'Anomalies only', 'Nur Anomalien', 'Anomalies uniquement'],
            'SIEM.FILTER.SYSADMIN_ONLY' => ['Solo azioni degli amministratori', 'Administrator actions only', 'Nur Administratoraktionen', 'Actions des administrateurs uniquement'],
            'SIEM.FILTER.TRACE_ID' => ['TraceId OpenTelemetry (32 caratteri esadecimali)', 'OpenTelemetry TraceId (32 hex characters)', 'OpenTelemetry-TraceId (32 Hex-Zeichen)', 'TraceId OpenTelemetry (32 caractères hexadécimaux)'],
            'SIEM.FILTER.COMPONENT' => ['Componente', 'Component', 'Komponente', 'Composant'],
            'SIEM.FILTER.SEVERITY' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'SIEM.STATUS.ACTIVE' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'SIEM.STATUS.REVOKED' => ['Terminata', 'Ended', 'Beendet', 'Terminée'],
            'SIEM.STATUS.EXPIRED' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'],
            'SIEM.STATUS.ALL' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'SIEM.TAG.ADMIN' => ['Amministratore', 'Administrator', 'Administrator', 'Administrateur'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function kpis(): array
    {
        return [
            'SIEM.KPI.ACTIVE_SESSIONS' => ['Sessioni attive', 'Active sessions', 'Aktive Sitzungen', 'Sessions actives'],
            'SIEM.KPI.FAILED_LOGINS' => ['Accessi falliti (24 h)', 'Failed sign-ins (24 h)', 'Fehlgeschlagene Anmeldungen (24 Std.)', 'Connexions échouées (24 h)'],
            'SIEM.KPI.SECURITY_ALERTS' => ['Allarmi di sicurezza (24 h)', 'Security alerts (24 h)', 'Sicherheitswarnungen (24 Std.)', 'Alertes de sécurité (24 h)'],
            'SIEM.KPI.ALERTS_DETAIL' => ['{bruteForce} brute-force · {travel} viaggi impossibili', '{bruteForce} brute-force · {travel} impossible travel', '{bruteForce} Brute-Force · {travel} unmögliche Reisen', '{bruteForce} force brute · {travel} déplacements impossibles'],
            'SIEM.KPI.HTTP_ERRORS' => ['Errori HTTP 4xx / 5xx (24 h)', 'HTTP 4xx / 5xx errors (24 h)', 'HTTP-Fehler 4xx / 5xx (24 Std.)', 'Erreurs HTTP 4xx / 5xx (24 h)'],
            'SIEM.KPI.ERRORS_PER_HOUR' => ['{rate} errori all\'ora', '{rate} errors per hour', '{rate} Fehler pro Stunde', '{rate} erreurs par heure'],
            'SIEM.KPI.DEAD_LETTER' => ['Job falliti in coda (24 h)', 'Failed jobs in the dead-letter queue (24 h)', 'Fehlgeschlagene Jobs in der Dead-Letter-Queue (24 Std.)', 'Jobs échoués en file d\'attente morte (24 h)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'SIEM.COL.EVENT' => ['Evento', 'Event', 'Ereignis', 'Événement'],
            'SIEM.COL.USER' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'SIEM.COL.IP_GEO' => ['IP e posizione', 'IP and location', 'IP und Standort', 'IP et localisation'],
            'SIEM.COL.PLATFORM' => ['Piattaforma', 'Platform', 'Plattform', 'Plateforme'],
            'SIEM.COL.DEVICE' => ['Dispositivo', 'Device', 'Gerät', 'Appareil'],
            'SIEM.COL.TIMESTAMP' => ['Data e ora', 'Timestamp', 'Zeitstempel', 'Horodatage'],
            'SIEM.COL.HASH_CHAIN' => ['Catena hash', 'Hash chain', 'Hash-Kette', 'Chaîne de hachage'],
            'SIEM.COL.STARTED' => ['Inizio', 'Started', 'Beginn', 'Début'],
            'SIEM.COL.LAST_ACTIVITY' => ['Ultima attività', 'Last activity', 'Letzte Aktivität', 'Dernière activité'],
            'SIEM.COL.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'SIEM.COL.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'SIEM.COL.SEVERITY' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'SIEM.COL.COMPONENT' => ['Componente', 'Component', 'Komponente', 'Composant'],
            'SIEM.COL.MESSAGE' => ['Messaggio', 'Message', 'Meldung', 'Message'],
            'SIEM.COL.ROUTE' => ['Rotta', 'Route', 'Route', 'Route'],
            'SIEM.COL.HTTP' => ['HTTP', 'HTTP', 'HTTP', 'HTTP'],
            'SIEM.COL.TRACE_ID' => ['TraceId', 'TraceId', 'TraceId', 'TraceId'],
            'SIEM.COL.SPAN_ID' => ['Span', 'Span', 'Span', 'Span'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function access(): array
    {
        return [
            'SIEM.MAP.TITLE' => ['Origine degli accessi (ultime 24 ore)', 'Origin of the sign-ins (last 24 hours)', 'Herkunft der Anmeldungen (letzte 24 Stunden)', 'Origine des connexions (dernières 24 heures)'],
            'SIEM.MAP.EMPTY' => ['Nessun accesso geolocalizzato nelle ultime 24 ore.', 'No geolocated sign-in in the last 24 hours.', 'Keine geolokalisierte Anmeldung in den letzten 24 Stunden.', 'Aucune connexion géolocalisée au cours des dernières 24 heures.'],
            'SIEM.MAP.ANOMALOUS' => ['Viaggio impossibile', 'Impossible travel', 'Unmögliche Reise', 'Déplacement impossible'],
            'SIEM.ACCESS.TITLE' => ['Registro degli accessi', 'Access audit log', 'Zugriffsprotokoll', 'Journal des accès'],
            'SIEM.ACCESS.EMPTY' => ['Nessun evento di accesso trovato.', 'No access event found.', 'Kein Zugriffsereignis gefunden.', 'Aucun événement d\'accès trouvé.'],
            'SIEM.HASH.VERIFIED' => ['Verificato', 'Verified', 'Geprüft', 'Vérifié'],
            'SIEM.HASH.TAMPERED' => ['Alterato', 'Tampered', 'Manipuliert', 'Altéré'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sessions(): array
    {
        return [
            'SIEM.SESSIONS.MINE_TITLE' => ['I miei dispositivi connessi', 'My signed-in devices', 'Meine angemeldeten Geräte', 'Mes appareils connectés'],
            'SIEM.SESSIONS.MINE_SUBTITLE' => ['Web, desktop e mobile con cui hai effettuato l\'accesso. Termina le sessioni che non riconosci.', 'The web, desktop and mobile apps you are signed in with. End the sessions you do not recognise.', 'Web, Desktop und Mobile, mit denen Sie angemeldet sind. Beenden Sie Sitzungen, die Sie nicht kennen.', 'Les applications web, bureau et mobile avec lesquelles vous êtes connecté. Terminez les sessions que vous ne reconnaissez pas.'],
            'SIEM.SESSIONS.CURRENT' => ['Sessione corrente', 'Current session', 'Aktuelle Sitzung', 'Session actuelle'],
            'SIEM.SESSIONS.EMPTY' => ['Nessuna sessione trovata.', 'No session found.', 'Keine Sitzung gefunden.', 'Aucune session trouvée.'],
            'SIEM.SESSIONS.KILL' => ['Termina sessione', 'Kill session', 'Sitzung beenden', 'Terminer la session'],
            'SIEM.SESSIONS.KILL_CONFIRM' => ['Terminare questa sessione? Il dispositivo verrà disconnesso subito.', 'End this session? The device is signed out immediately.', 'Diese Sitzung beenden? Das Gerät wird sofort abgemeldet.', 'Terminer cette session ? L\'appareil est déconnecté immédiatement.'],
            'SIEM.SESSIONS.REVOKE_ALL' => ['Disconnetti tutti i dispositivi', 'Sign out all devices', 'Alle Geräte abmelden', 'Déconnecter tous les appareils'],
            'SIEM.SESSIONS.REVOKE_ALL_OK' => ['Disconnetti', 'Sign out', 'Abmelden', 'Déconnecter'],
            'SIEM.SESSIONS.REVOKE_ALL_MESSAGE' => ['Verranno disconnesse {count} sessioni; resterà attiva solo quella in uso. L\'azione non si può annullare.', '{count} sessions will be signed out; only the one in use stays active. This cannot be undone.', '{count} Sitzungen werden abgemeldet; nur die aktuell verwendete bleibt aktiv. Dies kann nicht rückgängig gemacht werden.', '{count} sessions seront déconnectées ; seule celle en cours d\'utilisation reste active. Cette action est irréversible.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function technical(): array
    {
        return [
            'SIEM.TECH.TREND_TITLE' => ['Errori HTTP, query lente e job falliti', 'HTTP errors, slow queries and failed jobs', 'HTTP-Fehler, langsame Abfragen und fehlgeschlagene Jobs', 'Erreurs HTTP, requêtes lentes et jobs échoués'],
            'SIEM.TECH.TREND_EMPTY' => ['Nessun errore nel periodo selezionato.', 'No error in the selected period.', 'Keine Fehler im gewählten Zeitraum.', 'Aucune erreur sur la période sélectionnée.'],
            'SIEM.TECH.HTTP_4XX' => ['HTTP 4xx', 'HTTP 4xx', 'HTTP 4xx', 'HTTP 4xx'],
            'SIEM.TECH.HTTP_5XX' => ['HTTP 5xx', 'HTTP 5xx', 'HTTP 5xx', 'HTTP 5xx'],
            'SIEM.TECH.SLOW_QUERIES' => ['Query PostgreSQL lente', 'Slow PostgreSQL queries', 'Langsame PostgreSQL-Abfragen', 'Requêtes PostgreSQL lentes'],
            'SIEM.TECH.FAILED_JOBS' => ['Job falliti (dead-letter)', 'Failed jobs (dead-letter)', 'Fehlgeschlagene Jobs (Dead-Letter)', 'Jobs échoués (dead-letter)'],
            'SIEM.TECH.BUCKET_HOUR' => ['Per ora', 'By hour', 'Pro Stunde', 'Par heure'],
            'SIEM.TECH.BUCKET_DAY' => ['Per giorno', 'By day', 'Pro Tag', 'Par jour'],
            'SIEM.TECH.TRACE_INVALID' => ['Il TraceId deve avere 32 caratteri esadecimali.', 'The TraceId must have 32 hexadecimal characters.', 'Die TraceId muss aus 32 Hexadezimalzeichen bestehen.', 'Le TraceId doit comporter 32 caractères hexadécimaux.'],
            'SIEM.TECH.EMPTY' => ['Nessun errore tecnico trovato.', 'No technical error found.', 'Kein technischer Fehler gefunden.', 'Aucune erreur technique trouvée.'],
            'SIEM.TECH.OPEN_TRACE' => ['Apri trace', 'Open trace', 'Trace öffnen', 'Ouvrir la trace'],
            'SIEM.TRACE.TITLE' => ['Ispettore trace OpenTelemetry', 'OpenTelemetry trace inspector', 'OpenTelemetry-Trace-Inspektor', 'Inspecteur de trace OpenTelemetry'],
            'SIEM.TRACE.EMPTY' => ['Nessun errore registrato per questa trace.', 'No error recorded for this trace.', 'Für diese Trace wurde kein Fehler erfasst.', 'Aucune erreur enregistrée pour cette trace.'],
            'SIEM.TRACE.STACK' => ['Stack trace (ripulito)', 'Stack trace (sanitized)', 'Stacktrace (bereinigt)', 'Trace de la pile (nettoyée)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function compliance(): array
    {
        return [
            'SIEM.COMPLIANCE.TITLE' => ['Conformità, integrità ed esportazione', 'Compliance, integrity and export', 'Compliance, Integrität und Export', 'Conformité, intégrité et export'],
            'SIEM.COMPLIANCE.VERIFY_TITLE' => ['Verifica della catena SHA-256', 'SHA-256 chain verification', 'Prüfung der SHA-256-Kette', 'Vérification de la chaîne SHA-256'],
            'SIEM.COMPLIANCE.VERIFY_HELP' => ['Ogni registrazione contiene l\'hash della precedente: una modifica o una cancellazione interrompe la catena.', 'Every record holds the hash of the previous one: an edit or a deletion breaks the chain.', 'Jeder Eintrag enthält den Hash des vorherigen: Eine Änderung oder Löschung unterbricht die Kette.', 'Chaque enregistrement contient le hachage du précédent : une modification ou une suppression rompt la chaîne.'],
            'SIEM.COMPLIANCE.VERIFY' => ['Verifica integrità', 'Verify integrity', 'Integrität prüfen', 'Vérifier l\'intégrité'],
            'SIEM.COMPLIANCE.CHAIN_INTACT' => ['Catene integre: nessuna alterazione rilevata.', 'Chains intact: no tampering detected.', 'Ketten intakt: keine Manipulation festgestellt.', 'Chaînes intactes : aucune altération détectée.'],
            'SIEM.COMPLIANCE.CHAIN_BROKEN' => ['Catena interrotta: i log potrebbero essere stati alterati.', 'Chain broken: the logs may have been tampered with.', 'Kette unterbrochen: Die Protokolle könnten manipuliert worden sein.', 'Chaîne rompue : les journaux ont pu être altérés.'],
            'SIEM.COMPLIANCE.ACCESS_CHAIN' => ['Registro degli accessi', 'Access audit log', 'Zugriffsprotokoll', 'Journal des accès'],
            'SIEM.COMPLIANCE.JOURNAL_CHAIN' => ['Giornale dei dati personali', 'Personal data journal', 'Journal der Personendaten', 'Journal des données personnelles'],
            'SIEM.COMPLIANCE.RECORDS' => ['{count} registrazioni', '{count} records', '{count} Einträge', '{count} enregistrements'],
            'SIEM.COMPLIANCE.BROKEN_AT' => ['interrotta alla registrazione {sequence}', 'broken at record {sequence}', 'unterbrochen bei Eintrag {sequence}', 'rompue à l\'enregistrement {sequence}'],
            'SIEM.COMPLIANCE.EXPORT_TITLE' => ['Pacchetto per l\'ispezione', 'Inspection package', 'Prüfpaket', 'Dossier d\'inspection'],
            'SIEM.COMPLIANCE.EXPORT_HELP' => ['Genera un pacchetto firmato con il registro degli accessi degli amministratori, la verifica della catena e il manifesto SHA-256.', 'Generates a signed package with the administrator access log, the chain verification and the SHA-256 manifest.', 'Erstellt ein signiertes Paket mit dem Zugriffsprotokoll der Administratoren, der Kettenprüfung und dem SHA-256-Manifest.', 'Génère un dossier signé avec le journal des accès des administrateurs, la vérification de la chaîne et le manifeste SHA-256.'],
            'SIEM.COMPLIANCE.JURISDICTION_IT' => ['Italia (Garante Privacy)', 'Italy (Garante Privacy)', 'Italien (Garante Privacy)', 'Italie (Garante Privacy)'],
            'SIEM.COMPLIANCE.JURISDICTION_CH' => ['Svizzera (nLPD / IFPDT)', 'Switzerland (nLPD / IFPDT)', 'Schweiz (nDSG / EDÖB)', 'Suisse (nLPD / PFPDT)'],
            'SIEM.COMPLIANCE.REGULATION_IT' => ['Provvedimento del Garante del 27/11/2008 sugli amministratori di sistema e art. 32 GDPR: registro completo e inalterabile, conservato almeno 6 mesi.', 'Garante Privacy decision of 27/11/2008 on system administrators and GDPR art. 32: a complete, unalterable log kept for at least 6 months.', 'Beschluss des Garante Privacy vom 27.11.2008 zu Systemadministratoren und Art. 32 DSGVO: vollständiges, unveränderliches Protokoll, mindestens 6 Monate aufbewahrt.', 'Décision du Garante Privacy du 27/11/2008 sur les administrateurs système et art. 32 RGPD : journal complet et inaltérable, conservé au moins 6 mois.'],
            'SIEM.COMPLIANCE.REGULATION_CH' => ['nLPD e OFDo art. 4: journalisation automatica di lettura, modifica, cancellazione ed esportazione dei dati personali sensibili, conservata almeno un anno.', 'nLPD and OFDo art. 4: automatic logging of the reading, change, deletion and export of sensitive personal data, kept for at least one year.', 'nDSG und DSV Art. 4: automatische Protokollierung von Lesen, Ändern, Löschen und Exportieren besonders schützenswerter Personendaten, mindestens ein Jahr aufbewahrt.', 'nLPD et OPDo art. 4 : journalisation automatique de la lecture, de la modification, de la suppression et de l\'exportation des données personnelles sensibles, conservée au moins un an.'],
            'SIEM.COMPLIANCE.GENERATE' => ['Genera pacchetto firmato', 'Generate signed package', 'Signiertes Paket erstellen', 'Générer le dossier signé'],
            'SIEM.COMPLIANCE.EXPORT_READY' => ['Pacchetto generato', 'Package generated', 'Paket erstellt', 'Dossier généré'],
            'SIEM.COMPLIANCE.DOWNLOAD' => ['Scarica il pacchetto', 'Download the package', 'Paket herunterladen', 'Télécharger le dossier'],
            'SIEM.COMPLIANCE.JOURNAL_TITLE' => ['Ultime operazioni sui dati personali', 'Latest personal data operations', 'Letzte Vorgänge mit Personendaten', 'Dernières opérations sur les données personnelles'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'SIEM.EVENT.LOGIN_SUCCESS' => ['Accesso riuscito', 'Sign-in succeeded', 'Anmeldung erfolgreich', 'Connexion réussie'],
            'SIEM.EVENT.LOGIN_FAILED' => ['Accesso fallito', 'Sign-in failed', 'Anmeldung fehlgeschlagen', 'Connexion échouée'],
            'SIEM.EVENT.MFA_CHALLENGE_FAILED' => ['Secondo fattore fallito', 'Second factor failed', 'Zweiter Faktor fehlgeschlagen', 'Second facteur échoué'],
            'SIEM.EVENT.TOKEN_REFRESHED' => ['Token rinnovato', 'Token refreshed', 'Token erneuert', 'Jeton renouvelé'],
            'SIEM.EVENT.LOGOUT' => ['Disconnessione', 'Sign-out', 'Abmeldung', 'Déconnexion'],
            'SIEM.EVENT.SESSION_REVOKED' => ['Sessione terminata', 'Session ended', 'Sitzung beendet', 'Session terminée'],
            'SIEM.EVENT.IMPOSSIBLE_TRAVEL_ALERT' => ['Allarme viaggio impossibile', 'Impossible travel alert', 'Warnung: unmögliche Reise', 'Alerte de déplacement impossible'],
            'SIEM.PLATFORM.WEB' => ['Web', 'Web', 'Web', 'Web'],
            'SIEM.PLATFORM.WPF_DESKTOP' => ['Desktop WPF', 'WPF desktop', 'WPF-Desktop', 'Bureau WPF'],
            'SIEM.PLATFORM.FLUTTER_MOBILE' => ['Mobile Flutter', 'Flutter mobile', 'Flutter-Mobile', 'Mobile Flutter'],
            'SIEM.PLATFORM.PUBLIC_API' => ['API pubblica', 'Public API', 'Öffentliche API', 'API publique'],
            'SIEM.ANOMALY.BRUTE_FORCE' => ['Brute-force', 'Brute force', 'Brute-Force', 'Force brute'],
            'SIEM.ANOMALY.IMPOSSIBLE_TRAVEL' => ['Viaggio impossibile', 'Impossible travel', 'Unmögliche Reise', 'Déplacement impossible'],
            'SIEM.COMPONENT.CORE_API_LARAVEL' => ['API Laravel', 'Laravel API', 'Laravel-API', 'API Laravel'],
            'SIEM.COMPONENT.DOT_NET_MICROSERVICE' => ['Microservizio .NET', '.NET microservice', '.NET-Microservice', 'Microservice .NET'],
            'SIEM.COMPONENT.ANGULAR_WEB' => ['Web Angular', 'Angular web', 'Angular-Web', 'Web Angular'],
            'SIEM.COMPONENT.WPF_CLIENT' => ['Client WPF', 'WPF client', 'WPF-Client', 'Client WPF'],
            'SIEM.COMPONENT.FLUTTER_MOBILE' => ['Mobile Flutter', 'Flutter mobile', 'Flutter-Mobile', 'Mobile Flutter'],
            'SIEM.COMPONENT.QUEUE_WORKER' => ['Worker di coda', 'Queue worker', 'Queue-Worker', 'Worker de file d\'attente'],
            'SIEM.SEVERITY.WARNING' => ['Avviso', 'Warning', 'Warnung', 'Avertissement'],
            'SIEM.SEVERITY.ERROR' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'SIEM.SEVERITY.CRITICAL' => ['Critico', 'Critical', 'Kritisch', 'Critique'],
            'SIEM.JOURNAL_ACTION.READ' => ['Lettura', 'Read', 'Lesen', 'Lecture'],
            'SIEM.JOURNAL_ACTION.UPDATE' => ['Modifica', 'Update', 'Ändern', 'Modification'],
            'SIEM.JOURNAL_ACTION.DELETE' => ['Cancellazione', 'Delete', 'Löschen', 'Suppression'],
            'SIEM.JOURNAL_ACTION.EXPORT' => ['Esportazione', 'Export', 'Export', 'Exportation'],
            'SIEM.CHAIN.VALID' => ['valida', 'valid', 'gültig', 'valide'],
            'SIEM.CHAIN.BROKEN' => ['interrotta', 'broken', 'unterbrochen', 'rompue'],
            'SIEM.CHAIN.EMPTY' => ['vuota', 'empty', 'leer', 'vide'],
        ];
    }
}
