<?php

declare(strict_types=1);

return [
    'errors' => [
        'device_inactive' => 'Le magasin vertical est désactivé : aucune demande ne peut lui être envoyée.',
        'device_in_use' => 'Le magasin vertical a encore des demandes ouvertes : attendez-les ou annulez-les d\'abord.',
        'zone_other_warehouse' => 'La zone n\'appartient pas à l\'entrepôt du magasin vertical.',
        'gateway_silent' => 'La passerelle du magasin vertical n\'a pas répondu.',
        'gateway_failed' => 'Le magasin vertical a signalé une erreur.',
        'not_retryable' => 'Une demande au statut :status ne peut pas être renvoyée : seule une demande échouée le peut.',
        'already_closed' => 'La demande a déjà le statut :status.',
        'cancel_refused' => 'La passerelle du magasin vertical a refusé de retirer la demande.',
    ],
];
