<?php

declare(strict_types=1);

return [
    'errors' => [
        'title' => 'Requête refusée',
        'rate_limited' => 'Trop de requêtes pour votre forfait. Réessayez dans :seconds secondes.',
        'concurrent_limit' => 'Votre organisation exécute déjà :limit tâches lourdes en parallèle. La tâche attend un emplacement libre.',
        'queue_full' => 'Trop de tâches en attente (limite :limit). Attendez que certaines se terminent.',
        'payload_too_large' => 'La requête dépasse les :kb Ko autorisés par votre forfait.',
        'batch_too_large' => 'Le lot dépasse les :rows lignes autorisées par votre forfait.',
        'export_too_large' => 'L\'export dépasse les :rows lignes autorisées par votre forfait. Affinez les filtres.',
        'stream_too_large' => 'Le jeu de données est trop volumineux pour un téléchargement direct (plus de :rows lignes). Utilisez l\'export en arrière-plan.',
        'unknown_resource' => 'Jeu de données :resource inconnu.',
        'unknown_format' => 'Format :format non pris en charge.',
        'unknown_task_type' => 'Type de tâche :type inconnu.',
        'task_not_ready' => 'Le résultat de la tâche n\'est pas encore disponible.',
        'artifact_gone' => 'Le fichier n\'est plus disponible.',
        'duplicate_in_file' => 'Doublon dans le fichier : :key.',
    ],
    'messages' => [
        'tasks_loaded' => 'Tâches récupérées avec succès.',
        'task_loaded' => 'Tâche récupérée avec succès.',
        'task_cancel_requested' => 'La tâche sera arrêtée.',
        'task_accepted' => 'La tâche a été acceptée et s\'exécute en arrière-plan.',
        'sources_loaded' => 'Jeux de données récupérés avec succès.',
        'data_loaded' => 'Données récupérées avec succès.',
        'limits_loaded' => 'Limites récupérées avec succès.',
        'kpis_loaded' => 'Indicateurs récupérés avec succès.',
    ],
    'titles' => [
        'export' => 'Export de :resource',
        'import' => 'Import de :resource',
    ],
];
