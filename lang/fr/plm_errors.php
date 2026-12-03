<?php

declare(strict_types=1);

return [
    'order' => [
        'approvers_required' => 'Ajoutez au moins un approbateur avant l’envoi.',
        'affected_required' => 'Ajoutez au moins un article ou une nomenclature concernés avant l’envoi.',
        'not_in_review' => 'La modification n’est pas en révision.',
        'cannot_cancel' => 'Seule une modification en brouillon, en révision ou approuvée peut être annulée.',
        'not_approved' => 'Seule une modification approuvée peut être mise en œuvre.',
        'not_draft' => 'Seule une modification en brouillon peut être changée.',
        'code_taken' => 'Le code :code est déjà utilisé par une autre modification.',
        'already_implemented' => 'Cette modification technique a déjà été mise en œuvre en tant qu’ECN.',
        'department_approvals_required' => 'Les quatre signatures départementales (Études, Qualité, Achats, Production) sont requises.',
        'invalid_stage_transition' => 'Transition d’étape ECR/ECO/ECN non valide.',
    ],
    'approval' => [
        'not_your_turn' => 'Ce n’est pas votre tour de décider sur cette modification.',
        'reject_comment_required' => 'Un rejet nécessite un commentaire.',
    ],
    'revision' => [
        'exists' => 'La révision :revision existe déjà pour cet article.',
        'change_order_required' => 'L’article a déjà une révision publiée : publiez la nouvelle en mettant en œuvre une modification.',
        'not_released' => 'Seule une révision publiée peut devenir obsolète.',
        'not_draft' => 'Seule une révision en brouillon peut être modifiée ou publiée.',
        'invalid_initial_state' => 'Une nouvelle révision ne peut pas être créée directement comme publiée ou obsolète.',
        'invalid_transition' => 'Transition de cycle de vie de révision non valide.',
    ],
    'cad' => [
        'empty_payload' => 'Le contenu CAO est vide.',
        'no_valid_parts' => 'Aucune pièce valide trouvée dans l’export CAO.',
        'invalid_xml' => 'Le fichier XML CAO n’est pas valide.',
    ],
    'diff' => [
        'boms_required' => 'Sélectionnez deux révisions ou nomenclatures valides à comparer.',
    ],
    'document' => [
        'revision_item_mismatch' => 'La révision appartient à un autre article.',
        'code_taken' => 'Le code de document :code est déjà utilisé.',
        'revision_locked' => 'La révision est publiée ou obsolète : les documents liés sont verrouillés. Créez une nouvelle révision via un ordre de modification.',
        'in_review' => 'Le document est en revue : attendez la décision avant d’ajouter un fichier.',
        'approved_cannot_delete' => 'Un document approuvé ne peut pas être supprimé : rendez-le obsolète.',
        'not_draft' => 'Seul un brouillon comportant au moins un fichier peut être soumis.',
        'not_in_review' => 'Le document n’est pas en revue.',
        'not_approved' => 'Seul un document approuvé peut être rendu obsolète.',
        'obsolete' => 'Le document est obsolète et ne peut pas être modifié.',
        'pending_approval' => 'Ces documents de la révision ne sont pas encore approuvés : :codes.',
        'checksum_mismatch' => 'Le fichier stocké ne correspond pas à son checksum : il a peut-être été altéré.',
        'extension_not_allowed' => 'Le type de fichier « .:extension » n’est pas autorisé.',
        'identical_file' => 'Le fichier est identique à la version actuelle.',
    ],
];
