<?php

declare(strict_types=1);

return [
    'adjustment' => [
        'approve_only_pending' => 'L\'ajustement est :status : seul un ajustement en attente peut être approuvé.',
        'reject_only_pending' => 'L\'ajustement est :status : seul un ajustement en attente peut être rejeté.',
        'managed_by_count_approvals' => 'Cet ajustement porte les écarts d\'un inventaire physique et se décide via les niveaux d\'approbation de cet inventaire.',
    ],
    'lot_restricted_status' => 'Le lot :lot est au statut [:status] et ne peut pas être prélevé, déplacé, consommé ou expédié.',
    'lot_expired' => 'Le lot :lot est expiré et ne peut pas être prélevé, déplacé, consommé ou expédié.',
    'serial_restricted_status' => 'Le numéro de série :serial est au statut [:status] et ne peut pas être prélevé, déplacé, consommé ou expédié.',
    'lot_tracking_required' => 'Le numéro de lot est obligatoire pour l’article suivi :sku.',
    'serial_tracking_required' => 'Le numéro de série est obligatoire pour l’article sérialisé :sku.',
    'lot_cycle_detected' => 'Un lot ne peut pas être un composant de lui-même, directement ou via d’autres lots.',
];
