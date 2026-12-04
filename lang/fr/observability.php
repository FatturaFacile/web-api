<?php

declare(strict_types=1);

return [
    'alerts' => [
        'event_opened' => 'ALERTE DÉCLENCHÉE',
        'event_reminder' => 'ALERTE TOUJOURS ACTIVE',
        'event_resolved' => 'ALERTE RÉSOLUE',
        'notification_line' => '[:event] [:severity] :title (valeur :value, seuil :threshold)',
        'email_subject' => '[FatturaFacile] [:severity] :title',
    ],
    'messages' => [
        'created' => 'L\'enregistrement a été créé.',
        'deleted' => 'L\'enregistrement a été supprimé.',
        'listed' => 'Enregistrements récupérés avec succès.',
        'loaded' => 'Enregistrement récupéré avec succès.',
        'saved' => 'Les paramètres d\'observabilité ont été enregistrés.',
        'probed' => 'Les connecteurs institutionnels ont été vérifiés.',
    ],
    'errors' => [
        'invalid_email' => 'Saisissez une adresse e-mail valide.',
        'invalid_webhook' => 'Le webhook doit être une adresse HTTPS publique (ni localhost, ni hôte interne, ni IP privée).',
        'metric_not_tenant_scoped' => 'Cette métrique concerne toute la plateforme et ne peut pas être limitée à une seule entreprise.',
        'not_found_title' => 'Introuvable',
        'not_found' => 'L\'enregistrement n\'existe pas.',
        'incident_conflict_title' => 'Opération impossible',
        'incident_not_publishable' => 'L\'incident n\'existe pas ou concerne une seule entreprise : il ne peut pas figurer sur la page de statut publique.',
        'incident_transition' => 'L\'incident n\'existe pas ou son état ne permet pas cette modification.',
        'unknown_component' => 'Le composant de statut n\'existe pas.',
        'unknown_connector_title' => 'Connecteur inconnu',
        'unknown_connector' => 'Le connecteur institutionnel n\'existe pas.',
    ],
    'hints' => [
        'not_postgres' => 'pg_stat_statements n\'est disponible que sur PostgreSQL ; cet environnement utilise un autre moteur de base de données.',
        'extension_missing' => 'L\'extension pg_stat_statements n\'est pas activée. Ajoutez pg_stat_statements à shared_preload_libraries, redémarrez PostgreSQL et exécutez CREATE EXTENSION pg_stat_statements; dans la base de données de l\'application.',
        'permission_denied' => 'L\'utilisateur de la base de données ne peut pas lire pg_stat_statements. Attribuez le rôle pg_read_all_stats à l\'utilisateur de l\'application.',
    ],
];
