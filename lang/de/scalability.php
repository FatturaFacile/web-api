<?php

declare(strict_types=1);

return [
    'errors' => [
        'title' => 'Anfrage abgelehnt',
        'rate_limited' => 'Zu viele Anfragen für Ihren Plan. Versuchen Sie es in :seconds Sekunden erneut.',
        'concurrent_limit' => 'Ihre Organisation führt bereits :limit schwere Aufgaben gleichzeitig aus. Die Aufgabe wartet auf einen freien Platz.',
        'queue_full' => 'Zu viele Aufgaben warten (Limit :limit). Warten Sie, bis einige abgeschlossen sind.',
        'payload_too_large' => 'Die Anfrage ist grösser als die von Ihrem Plan erlaubten :kb KB.',
        'batch_too_large' => 'Der Stapel hat mehr als die von Ihrem Plan erlaubten :rows Zeilen.',
        'export_too_large' => 'Der Export hat mehr als die von Ihrem Plan erlaubten :rows Zeilen. Engen Sie die Filter ein.',
        'stream_too_large' => 'Der Datensatz ist zu gross für einen direkten Download (über :rows Zeilen). Verwenden Sie den Hintergrundexport.',
        'unknown_resource' => 'Unbekannter Datensatz :resource.',
        'unknown_format' => 'Nicht unterstütztes Format :format.',
        'unknown_task_type' => 'Unbekannter Aufgabentyp :type.',
        'task_not_ready' => 'Das Ergebnis der Aufgabe ist noch nicht verfügbar.',
        'artifact_gone' => 'Die Datei ist nicht mehr verfügbar.',
        'duplicate_in_file' => 'Duplikat in der Datei: :key.',
    ],
    'messages' => [
        'tasks_loaded' => 'Aufgaben erfolgreich abgerufen.',
        'task_loaded' => 'Aufgabe erfolgreich abgerufen.',
        'task_cancel_requested' => 'Die Aufgabe wird gestoppt.',
        'task_accepted' => 'Die Aufgabe wurde angenommen und läuft im Hintergrund.',
        'sources_loaded' => 'Datensätze erfolgreich abgerufen.',
        'data_loaded' => 'Daten erfolgreich abgerufen.',
        'limits_loaded' => 'Limits erfolgreich abgerufen.',
        'kpis_loaded' => 'Kennzahlen erfolgreich abgerufen.',
    ],
    'titles' => [
        'export' => 'Export von :resource',
        'import' => 'Import von :resource',
    ],
];
