<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Records retrieved.',
        'dashboard' => 'Security dashboard retrieved.',
        'session_revoked' => 'The session has been ended.',
        'sessions_revoked' => 'The sessions have been ended.',
        'chain_verified' => 'The hash chains have been verified.',
        'telemetry_ingested' => 'The errors have been received.',
        'export_generated' => 'The inspection package has been generated.',
    ],
    'errors' => [
        'tenant_required' => 'An active company is required.',
        'user_required' => 'A signed-in user is required.',
        'session_not_yours' => 'You can only end your own sessions.',
        'session_revoked_title' => 'Session ended',
        'session_revoked_detail' => 'This session was ended. Sign in again.',
    ],
    'alerts' => [
        'brute_force' => [
            'title' => 'Possible brute-force attack',
            'body' => ':count failed sign-ins from :ip in the last :minutes minutes.',
        ],
        'impossible_travel' => [
            'title' => 'Impossible travel detected',
            'body' => 'A sign-in from :ip (:to) followed one from :from, :distance km away, at :speed km/h. The session was blocked.',
        ],
    ],
];
