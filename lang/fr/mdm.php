<?php

declare(strict_types=1);

return [
    'messages' => [
        'lookup_done' => 'Recherche dans les registres terminée.',
        'duplicates_checked' => 'Contrôle des doublons terminé.',
        'preview_loaded' => 'Aperçu de la fusion chargé.',
        'merged' => 'Les fiches ont été fusionnées.',
        'listed' => 'Liste récupérée avec succès.',
        'candidate_resolved' => 'La décision a été enregistrée.',
        'batch_queued' => 'L’enrichissement et l’analyse des doublons ont été mis en file d’attente.',
    ],
    'errors' => [
        'title' => 'Règle des données de référence violée',
        'detect_needs_a_key' => 'Saisissez au moins un nom, un numéro de TVA, un code fiscal, un IBAN, un e-mail ou un téléphone.',
        'partner_not_found' => 'L’une des fiches n’existe pas, appartient à une autre entreprise ou a déjà été fusionnée.',
        'candidate_not_found' => 'Candidat doublon introuvable.',
        'candidate_already_resolved' => 'Ce candidat a déjà été traité.',
        'candidate_not_mergeable' => 'Ce candidat n’a pas de seconde fiche enregistrée et ne peut donc pas être fusionné.',
        'resolution_action_invalid' => 'Choisissez Merge, KeepBoth ou Discard.',
        'merge_nothing_to_absorb' => 'Choisissez au moins une fiche à fusionner dans la fiche conservée.',
        'merge_into_itself' => 'Une fiche ne peut pas être fusionnée avec elle-même.',
        'merge_survivor_not_in_candidate' => 'La fiche conservée doit être l’une des deux fiches du candidat.',
        'merge_field_not_mergeable' => 'Le champ :field ne peut pas être choisi dans une fusion.',
        'merge_resolution_source_invalid' => 'La valeur du champ :field doit provenir de l’une des fiches fusionnées.',
        'merge_reference_blocked' => 'Les fiches ne peuvent pas être fusionnées : une référence ne peut pas être déplacée (:detail).',
    ],
];
