<?php

declare(strict_types=1);

return [
    'alerts' => [
        'event_opened' => 'ALERT OPENED',
        'event_reminder' => 'ALERT STILL OPEN',
        'event_resolved' => 'ALERT RESOLVED',
        'notification_line' => '[:event] [:severity] :title (observed :value, threshold :threshold)',
        'email_subject' => '[FatturaFacile] [:severity] :title',
    ],
    'messages' => [
        'created' => 'The record was created.',
        'deleted' => 'The record was deleted.',
        'listed' => 'Records retrieved successfully.',
        'loaded' => 'Record retrieved successfully.',
        'saved' => 'The observability settings were saved.',
        'probed' => 'The institutional connectors were checked.',
    ],
    'errors' => [
        'invalid_email' => 'Enter a valid e-mail address.',
        'invalid_webhook' => 'The webhook must be a public HTTPS address (no localhost, internal host or private IP).',
        'metric_not_tenant_scoped' => 'This metric is platform-wide and cannot be limited to one company.',
        'not_found_title' => 'Not found',
        'not_found' => 'The record does not exist.',
        'incident_conflict_title' => 'Operation not possible',
        'incident_not_publishable' => 'The incident does not exist or belongs to a single company, so it cannot be shown on the public status page.',
        'incident_transition' => 'The incident does not exist or its state does not allow this change.',
        'unknown_component' => 'The status component does not exist.',
        'unknown_connector_title' => 'Unknown connector',
        'unknown_connector' => 'The institutional connector does not exist.',
    ],
    'hints' => [
        'not_postgres' => 'pg_stat_statements is available only on PostgreSQL; this environment uses another database engine.',
        'extension_missing' => 'The pg_stat_statements extension is not enabled. Add pg_stat_statements to shared_preload_libraries, restart PostgreSQL and run CREATE EXTENSION pg_stat_statements; in the application database.',
        'permission_denied' => 'The database user cannot read pg_stat_statements. Grant the pg_read_all_stats role to the application user.',
    ],
];
