<?php

declare(strict_types=1);

return [
    'factor' => [
        'unit_not_allowed' => 'L\'unité :unit n\'est pas valide pour le type d\'activité :type.',
        'in_use' => 'Le facteur est utilisé par :count enregistrements d\'activité : créez une nouvelle version au lieu de modifier sa valeur, son unité ou son type d\'activité.',
        'missing_for_activity' => 'Aucun facteur d\'émission actif n\'existe pour :type dans la région :region.',
        'type_mismatch' => 'Le facteur d\'émission concerne :expected, pas :type.',
        'inactive' => 'Le facteur d\'émission n\'est pas actif.',
        'unit_mismatch' => 'Le facteur est exprimé par :factor_unit, la quantité en :unit.',
        'latest_version_only' => 'Seule la dernière version d\'un facteur peut être versionnée à nouveau.',
    ],
    'period' => [
        'overlap' => 'La période chevauche la période de reporting :name.',
        'closed' => 'La période de reporting :name est clôturée.',
        'not_recalculable' => 'La période de reporting :name est :status : le recalcul automatique n\'est possible que dans une période ouverte.',
        'status_expected' => 'La période de reporting est :status : attendu :expected.',
    ],
    'activity' => [
        'locked' => 'La période de reporting :name est clôturée : ses données d\'activité ne peuvent plus changer.',
    ],
    'target' => [
        'status_expected' => 'L\'objectif est :status : attendu :expected.',
        'locked' => 'Seul un objectif en brouillon peut changer de périmètre, d\'année de référence, d\'année cible et de pourcentage.',
        'year_order' => 'L\'année cible doit être postérieure à l\'année de référence.',
        'baseline_missing' => 'Aucune émission n\'est enregistrée pour :scope en :year : la référence ne peut pas être figée.',
        'not_yet_decidable' => 'L\'année cible :year n\'est pas terminée et l\'objectif n\'est pas encore atteint.',
    ],
    'kpi' => [
        'inactive' => 'Le KPI n\'est pas actif.',
        'period_closed' => 'La période de reporting :name est clôturée : les valeurs des KPI ne peuvent plus changer.',
    ],
    'materiality' => [
        'locked' => 'Une évaluation de matérialité approuvée ne peut pas être modifiée.',
        'no_topics' => 'L\'évaluation nécessite au moins un sujet avant l\'approbation.',
        'status_expected' => 'L\'évaluation est :status : attendu :expected.',
    ],
    'esrs' => [
        'datapoint_unknown' => 'Le point de données n\'existe pas dans le catalogue de l\'entreprise.',
        'approval_reserved' => 'L\'approbation d\'une valeur est réservée aux propriétaires, administrateurs et approbateurs.',
        'omission_reason_required' => 'Un point de données non applicable exige le motif de l\'omission.',
        'value_required' => 'Le point de données :code exige une valeur avant d\'être revu ou approuvé.',
    ],
    'supplier_request' => [
        'supplier_unknown' => 'Le fournisseur n\'existe pas dans l\'entreprise active.',
        'submission_invalid' => 'L\'envoi n\'est pas un document valide de ce fournisseur pour l\'exigence de déclaration d\'émissions.',
        'not_scope3' => 'Le type d\'activité :type n\'appartient pas au Scope 3.',
        'category_mismatch' => 'Le type d\'activité :type n\'appartient pas à la catégorie Scope 3 :category.',
        'status_expected' => 'La demande est :status : attendu :expected.',
    ],
    'entry' => [
        'verified_locked' => 'Une écriture vérifiée ne peut pas être modifiée : supprimer d\'abord la vérification.',
        'outside_period' => 'La date est en dehors de la période de reporting :name.',
    ],
    'utility_bill' => [
        'unsupported_unit' => 'L\'unité :unit n\'est pas valable pour le type d\'énergie :energy.',
        'outside_period' => 'La fin de la période de facturation est en dehors de la période de reporting :name.',
        'verified' => 'La facture a déjà été importée et son écriture est vérifiée : supprimer d\'abord la vérification.',
    ],
    'report' => [
        'unsupported' => 'Norme ou format de rapport non pris en charge.',
    ],
];
