<?php

declare(strict_types=1);

return [
    'errors' => [
        'device_inactive' => 'Il magazzino verticale è disattivato: non si possono inviare richieste.',
        'device_in_use' => 'Il magazzino verticale ha ancora richieste aperte: attendile o annullale prima.',
        'zone_other_warehouse' => 'La zona non appartiene al magazzino del magazzino verticale.',
        'gateway_silent' => 'Il gateway del magazzino verticale non ha risposto.',
        'gateway_failed' => 'Il magazzino verticale ha segnalato un errore.',
        'not_retryable' => 'Una richiesta in stato :status non può essere reinviata: solo una fallita lo può.',
        'already_closed' => 'La richiesta è già in stato :status.',
        'cancel_refused' => 'Il gateway del magazzino verticale ha rifiutato di ritirare la richiesta.',
    ],
];
