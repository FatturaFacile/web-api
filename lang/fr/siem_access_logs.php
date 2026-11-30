<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Enregistrements récupérés.',
        'dashboard' => 'Tableau de bord de sécurité récupéré.',
        'session_revoked' => 'La session a été terminée.',
        'sessions_revoked' => 'Les sessions ont été terminées.',
        'chain_verified' => 'Les chaînes de hachage ont été vérifiées.',
        'telemetry_ingested' => 'Les erreurs ont été reçues.',
        'export_generated' => 'Le dossier d\'inspection a été généré.',
    ],
    'errors' => [
        'tenant_required' => 'Une entreprise active est requise.',
        'user_required' => 'Un utilisateur connecté est requis.',
        'session_not_yours' => 'Vous ne pouvez terminer que vos propres sessions.',
        'session_revoked_title' => 'Session terminée',
        'session_revoked_detail' => 'Cette session a été terminée. Reconnectez-vous.',
    ],
    'alerts' => [
        'brute_force' => [
            'title' => 'Possible attaque par force brute',
            'body' => ':count connexions échouées depuis :ip au cours des dernières :minutes minutes.',
        ],
        'impossible_travel' => [
            'title' => 'Déplacement impossible détecté',
            'body' => 'Une connexion depuis :ip (:to) a suivi une connexion depuis :from, à :distance km, à :speed km/h. La session a été bloquée.',
        ],
    ],
];
