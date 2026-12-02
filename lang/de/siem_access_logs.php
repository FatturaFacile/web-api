<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Einträge abgerufen.',
        'dashboard' => 'Sicherheits-Dashboard abgerufen.',
        'session_revoked' => 'Die Sitzung wurde beendet.',
        'sessions_revoked' => 'Die Sitzungen wurden beendet.',
        'chain_verified' => 'Die Hash-Ketten wurden geprüft.',
        'telemetry_ingested' => 'Die Fehler wurden empfangen.',
        'export_generated' => 'Das Prüfpaket wurde erstellt.',
    ],
    'errors' => [
        'tenant_required' => 'Ein aktives Unternehmen ist erforderlich.',
        'user_required' => 'Ein angemeldeter Benutzer ist erforderlich.',
        'session_not_yours' => 'Sie können nur Ihre eigenen Sitzungen beenden.',
        'session_revoked_title' => 'Sitzung beendet',
        'session_revoked_detail' => 'Diese Sitzung wurde beendet. Bitte melden Sie sich erneut an.',
    ],
    'alerts' => [
        'brute_force' => [
            'title' => 'Möglicher Brute-Force-Angriff',
            'body' => ':count fehlgeschlagene Anmeldungen von :ip in den letzten :minutes Minuten.',
        ],
        'impossible_travel' => [
            'title' => 'Unmögliche Reise erkannt',
            'body' => 'Eine Anmeldung von :ip (:to) folgte auf eine aus :from, :distance km entfernt, mit :speed km/h. Die Sitzung wurde gesperrt.',
        ],
    ],
];
