<?php

declare(strict_types=1);

return [
    'alerts' => [
        'event_opened' => 'ALARM AUSGELÖST',
        'event_reminder' => 'ALARM WEITERHIN OFFEN',
        'event_resolved' => 'ALARM BEHOBEN',
        'notification_line' => '[:event] [:severity] :title (Messwert :value, Schwellenwert :threshold)',
        'email_subject' => '[FatturaFacile] [:severity] :title',
    ],
    'messages' => [
        'created' => 'Der Datensatz wurde angelegt.',
        'deleted' => 'Der Datensatz wurde gelöscht.',
        'listed' => 'Datensätze erfolgreich abgerufen.',
        'loaded' => 'Datensatz erfolgreich abgerufen.',
        'saved' => 'Die Observability-Einstellungen wurden gespeichert.',
        'probed' => 'Die institutionellen Konnektoren wurden geprüft.',
    ],
    'errors' => [
        'invalid_email' => 'Geben Sie eine gültige E-Mail-Adresse ein.',
        'invalid_webhook' => 'Der Webhook muss eine öffentliche HTTPS-Adresse sein (kein localhost, interner Host oder private IP).',
        'metric_not_tenant_scoped' => 'Diese Metrik gilt für die gesamte Plattform und kann nicht auf ein einzelnes Unternehmen beschränkt werden.',
        'not_found_title' => 'Nicht gefunden',
        'not_found' => 'Der Datensatz existiert nicht.',
        'incident_conflict_title' => 'Vorgang nicht möglich',
        'incident_not_publishable' => 'Der Vorfall existiert nicht oder betrifft nur ein Unternehmen und kann deshalb nicht auf der öffentlichen Statusseite erscheinen.',
        'incident_transition' => 'Der Vorfall existiert nicht oder sein Status erlaubt diese Änderung nicht.',
        'unknown_component' => 'Die Statuskomponente existiert nicht.',
        'unknown_connector_title' => 'Unbekannter Konnektor',
        'unknown_connector' => 'Der institutionelle Konnektor existiert nicht.',
    ],
    'hints' => [
        'not_postgres' => 'pg_stat_statements ist nur unter PostgreSQL verfügbar; diese Umgebung verwendet eine andere Datenbank-Engine.',
        'extension_missing' => 'Die Erweiterung pg_stat_statements ist nicht aktiviert. Fügen Sie pg_stat_statements zu shared_preload_libraries hinzu, starten Sie PostgreSQL neu und führen Sie CREATE EXTENSION pg_stat_statements; in der Anwendungsdatenbank aus.',
        'permission_denied' => 'Der Datenbankbenutzer darf pg_stat_statements nicht lesen. Weisen Sie dem Anwendungsbenutzer die Rolle pg_read_all_stats zu.',
    ],
];
