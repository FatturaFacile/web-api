<?php

declare(strict_types=1);

return [
    'alerts' => [
        'event_opened' => 'ALLARME APERTO',
        'event_reminder' => 'ALLARME ANCORA APERTO',
        'event_resolved' => 'ALLARME RISOLTO',
        'notification_line' => '[:event] [:severity] :title (valore :value, soglia :threshold)',
        'email_subject' => '[FatturaFacile] [:severity] :title',
    ],
    'messages' => [
        'created' => 'Il record è stato creato.',
        'deleted' => 'Il record è stato eliminato.',
        'listed' => 'Record recuperati con successo.',
        'loaded' => 'Record recuperato con successo.',
        'saved' => 'Le impostazioni di osservabilità sono state salvate.',
        'probed' => 'I connettori istituzionali sono stati verificati.',
    ],
    'errors' => [
        'invalid_email' => 'Inserisci un indirizzo e-mail valido.',
        'invalid_webhook' => 'Il webhook deve essere un indirizzo HTTPS pubblico (niente localhost, host interni o IP privati).',
        'metric_not_tenant_scoped' => 'Questa metrica riguarda l\'intera piattaforma e non può essere limitata a una sola azienda.',
        'not_found_title' => 'Non trovato',
        'not_found' => 'Il record non esiste.',
        'incident_conflict_title' => 'Operazione non possibile',
        'incident_not_publishable' => 'L\'incidente non esiste o riguarda una sola azienda, quindi non può comparire sulla pagina di stato pubblica.',
        'incident_transition' => 'L\'incidente non esiste o il suo stato non consente questa modifica.',
        'unknown_component' => 'Il componente di stato non esiste.',
        'unknown_connector_title' => 'Connettore sconosciuto',
        'unknown_connector' => 'Il connettore istituzionale non esiste.',
    ],
    'hints' => [
        'not_postgres' => 'pg_stat_statements è disponibile solo su PostgreSQL; questo ambiente usa un altro motore di database.',
        'extension_missing' => 'L\'estensione pg_stat_statements non è abilitata. Aggiungi pg_stat_statements a shared_preload_libraries, riavvia PostgreSQL ed esegui CREATE EXTENSION pg_stat_statements; nel database dell\'applicazione.',
        'permission_denied' => 'L\'utente del database non può leggere pg_stat_statements. Assegna il ruolo pg_read_all_stats all\'utente dell\'applicazione.',
    ],
];
