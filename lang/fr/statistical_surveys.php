<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'obligation_saved' => 'L’obligation de relevé a été enregistrée.',
        'obligation_deleted' => 'L’obligation de relevé a été supprimée.',
        'calendar_seeded' => 'Le calendrier légal a été généré.',
        'run_compiled' => 'Le relevé a été compilé et contrôlé.',
        'field_overridden' => 'La valeur a été corrigée et les contrôles ont été répétés.',
        'override_cleared' => 'La correction a été retirée et les contrôles ont été répétés.',
        'receipt_saved' => 'L’accusé de réception de l’envoi a été enregistré.',
        'rule_saved' => 'La règle de correspondance a été enregistrée.',
        'rule_deleted' => 'La règle de correspondance a été supprimée.',
    ],
    'errors' => [
        'obligation_not_found' => 'Obligation de relevé introuvable.',
        'run_not_found' => 'Déclaration introuvable.',
        'field_not_found' => 'Champ du questionnaire introuvable.',
        'rule_not_found' => 'Règle de correspondance introuvable.',
        'obligation_frozen' => 'L’obligation a déjà été transmise et ne peut plus être modifiée.',
        'wrong_authority' => 'Cette obligation relève d’un autre office statistique (:authority).',
        'invalid_export_format' => 'Le format d’exportation :format n’est pas disponible pour ce relevé.',
        'survey_authority_mismatch' => 'Le relevé :survey ne relève pas de l’office sélectionné.',
        'invalid_reference_period' => 'La période de référence :period ne correspond pas à la périodicité du relevé.',
        'biennial_even_year_required' => 'Ce relevé n’a lieu que les années paires (:year).',
        'duplicate_obligation' => 'L’obligation :survey pour :period existe déjà.',
        'override_reason_required' => 'Un motif est obligatoire pour une correction manuelle.',
        'export_blocked' => 'Le fichier officiel ne peut pas être généré tant qu’un contrôle de plausibilité de niveau ERREUR échoue.',
        'export_required' => 'Générez le fichier officiel avant d’enregistrer l’envoi.',
        'run_not_latest' => 'Seule la dernière déclaration compilée peut être transmise.',
        'rule_read_only' => 'Les règles de correspondance par défaut du système sont en lecture seule : créez une règle d’entreprise pour le champ.',
        'rule_exists' => 'Une règle d’entreprise existe déjà pour le champ :field.',
        'field_not_mappable' => 'Le champ :field est un total calculé et ne peut pas être associé.',
    ],
];
