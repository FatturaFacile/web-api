<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'saved' => 'Enregistré.',
        'deleted' => 'Supprimé.',
        'synced' => 'Inducteurs synchronisés depuis l’ERP.',
        'simulated' => 'Simulation BAB terminée.',
        'closed' => 'Période clôturée et écritures analytiques comptabilisées.',
        'computed' => 'Coûts ABC calculés.',
        'generated' => 'Évaluation générée.',
    ],
    'errors' => [
        'reciprocal_matrix_singular' => 'La matrice réciproque n’a pas de solution : les centres de service se refacturent leurs coûts en boucle sans issue vers la production.',
        'period_already_closed' => 'La période :month/:year est déjà clôturée avec cette méthodologie.',
        'no_production_center' => 'Au moins un centre de coûts de production directe actif est requis.',
        'cost_center_cycle' => 'Le centre parent choisi créerait un cycle dans la hiérarchie.',
        'cost_center_has_children' => 'Le centre de coûts a des centres enfants.',
        'cost_center_in_use' => 'Le centre de coûts figure dans des résultats de période et ne peut pas être supprimé.',
        'global_driver_read_only' => 'Les inducteurs par défaut sont en lecture seule.',
        'matrix_self_allocation' => 'Un centre ne peut pas répartir des coûts sur lui-même.',
        'run_not_found' => 'Aucune exécution BAB trouvée pour la période.',
        'valuation_not_found' => 'Aucune évaluation générée pour la période.',
        'unsupported_export_format' => 'Format d’export non pris en charge.',
        'invalid_export_request' => 'L’année, le mois, la méthodologie et le format (csv, xlsx, pdf, json) sont obligatoires.',
    ],
    'enums' => [
        'item_type' => [
            'WIP_SEMILAVORATO' => 'Encours (WIP)',
            'FINISHED_GOOD' => 'Produit fini',
        ],
    ],
    'export' => [
        'product_label' => 'Article',
        'item_type' => 'Type',
        'quantity' => 'Quantité',
        'completion_percentage' => 'Avancement %',
        'direct_cost_component' => 'Composante directe',
        'indirect_industrial_overhead_component' => 'Frais généraux industriels incorporés',
        'excluded_sub_activity_cost' => 'Coûts de sous-activité (exclus)',
        'excluded_admin_commercial_cost' => 'Frais administratifs et commerciaux (exclus)',
        'unit_valuation' => 'Valeur unitaire',
        'total_valuation' => 'Valeur totale',
        'title_IT_OIC13' => 'Évaluation des stocks OIC 13 — :month/:year',
        'title_CH_BAB_FER' => 'Évaluation des stocks CO / Swiss GAAP FER (Herstellkosten) — :month/:year',
    ],
];
