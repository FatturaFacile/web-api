<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Registrazioni recuperate.',
        'dashboard' => 'Cruscotto di sicurezza recuperato.',
        'session_revoked' => 'La sessione è stata terminata.',
        'sessions_revoked' => 'Le sessioni sono state terminate.',
        'chain_verified' => 'Le catene di hash sono state verificate.',
        'telemetry_ingested' => 'Gli errori sono stati ricevuti.',
        'export_generated' => 'Il pacchetto per l\'ispezione è stato generato.',
    ],
    'errors' => [
        'tenant_required' => 'È richiesta un\'azienda attiva.',
        'user_required' => 'È richiesto un utente autenticato.',
        'session_not_yours' => 'Puoi terminare solo le tue sessioni.',
        'session_revoked_title' => 'Sessione terminata',
        'session_revoked_detail' => 'Questa sessione è stata terminata. Accedi di nuovo.',
    ],
    'alerts' => [
        'brute_force' => [
            'title' => 'Possibile attacco brute-force',
            'body' => ':count accessi falliti da :ip negli ultimi :minutes minuti.',
        ],
        'impossible_travel' => [
            'title' => 'Viaggio impossibile rilevato',
            'body' => 'Un accesso da :ip (:to) ha seguito uno da :from, a :distance km di distanza, a :speed km/h. La sessione è stata bloccata.',
        ],
    ],
];
