<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'simulated' => 'Le scénario a été recalculé.',
        'results_saved' => 'Le scénario et ses résultats ont été enregistrés.',
        'plan_created' => 'Le plan a été créé avec ses scénarios prédéfinis.',
        'plan_saved' => 'Le plan a été enregistré.',
        'plan_deleted' => 'Le plan a été supprimé.',
        'opening_saved' => 'Le bilan d’ouverture a été enregistré.',
        'scenario_saved' => 'Le scénario a été enregistré.',
        'scenario_deleted' => 'Le scénario a été supprimé.',
    ],
    'errors' => [
        'no_ledger_history' => 'La comptabilité ne contient aucune écriture : saisissez manuellement les soldes d’ouverture.',
        'opening_required' => 'Les soldes d’ouverture sont obligatoires.',
        'preset_not_deletable' => 'Les scénarios prédéfinis ne peuvent pas être supprimés.',
        'range_order' => 'Le premier mois de la surcharge ne peut pas suivre le dernier.',
        'write_required' => 'L’enregistrement d’un scénario nécessite un accès en écriture au module de planification financière.',
        'unknown_driver' => 'Le driver « :driver » n’existe pas.',
        'driver_out_of_range' => 'Le driver « :driver » doit être compris entre :min et :max.',
    ],
];
