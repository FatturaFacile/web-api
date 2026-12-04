<?php

declare(strict_types=1);

/**
 * Messages de l'API de provisionnement de sandbox et de démo du tenant (Mod 105). Les textes des écrans de démo sont des lignes de demo_ui_contents, pas de ce fichier.
 *
 * @return array<string, mixed>
 */
return [
    'errors' => [
        'title' => 'Demande de sandbox refusée',
        'production_tenant' => 'Cette action n\'est pas autorisée sur un tenant de production.',
        'not_a_sandbox' => 'Le tenant actif n\'est pas un environnement sandbox ou de démo.',
        'unknown_blueprint' => 'Le profil de démo ":code" n\'existe pas.',
        'cannot_reset' => 'La sandbox ne peut pas être réinitialisée maintenant : elle est encore en préparation, a expiré ou a été supprimée.',
        'not_ready' => 'L\'environnement n\'est pas encore prêt.',
        'invalid_access_token' => 'Le jeton d\'accès de cet environnement de démo est absent ou incorrect.',
        'unknown_persona' => 'Le rôle ":persona" n\'est pas disponible dans cet environnement.',
        'not_a_member' => 'Vous n\'êtes pas membre de cette sandbox.',
        'source_not_cloneable' => 'Ce tenant ne peut pas être cloné : il n\'existe pas ou est lui-même une sandbox.',
        'snapshot_missing' => 'Le snapshot de démo ":code" n\'est pas disponible.',
    ],
    'messages' => [
        'launched' => 'L\'environnement de démo est en préparation.',
        'clone_opened' => 'La sandbox de test est en préparation.',
        'reset' => 'La sandbox a été remise à son état initial.',
        'purged' => 'La sandbox a été supprimée.',
    ],
];
