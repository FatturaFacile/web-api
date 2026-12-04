<?php

declare(strict_types=1);

return [
    'messages' => [
        'ok' => 'Opération réussie',
        'policy_saved' => 'La politique d’optimisation a été enregistrée.',
        'recalculated' => 'L’optimisation des stocks a été recalculée.',
        'transfer_approved' => 'Le transfert a été approuvé et l’ordre de transfert a été créé.',
        'transfer_rejected' => 'La suggestion de transfert a été rejetée : la quantité reste dans la suggestion de commande d’achat.',
        'transfers_bulk_approved' => 'Les suggestions de transfert sélectionnées ont été traitées.',
        'simulated' => 'La simulation a été calculée. La politique n’a pas été modifiée.',
        'simulation_applied' => 'Les niveaux de service simulés ont été appliqués à la politique.',
    ],
    'errors' => [
        'transfer_not_pending' => 'Seule une suggestion de transfert en attente peut être décidée (elle est :status).',
        'source_stock_insufficient' => 'L’entrepôt d’origine n’a plus la marchandise : :available disponibles, :requested demandés.',
        'warehouse_unknown' => 'L’entrepôt d’origine ou de destination de la suggestion n’existe plus.',
        'transfer_suggestion_unknown' => 'La suggestion de transfert n’existe pas.',
        'transfer_order_refused' => 'L’ordre de transfert n’a pas pu être créé pour cette suggestion.',
        'abc_shares_invalid' => 'Les parts A, B et C doivent totaliser 100 %.',
    ],
];
