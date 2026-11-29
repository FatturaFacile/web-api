<?php

declare(strict_types=1);

return [
    'adjustment' => [
        'approve_only_pending' => 'La rettifica è :status: si può approvare solo una rettifica in attesa.',
        'reject_only_pending' => 'La rettifica è :status: si può rifiutare solo una rettifica in attesa.',
        'managed_by_count_approvals' => 'Questa rettifica contiene le differenze di un inventario fisico e si decide tramite i livelli di approvazione di quell\'inventario.',
    ],
    'lot_restricted_status' => 'Il lotto :lot è in stato [:status] e non può essere prelevato, movimentato, consumato o spedito.',
    'lot_expired' => 'Il lotto :lot è scaduto e non può essere prelevato, movimentato, consumato o spedito.',
    'serial_restricted_status' => 'La matricola :serial è in stato [:status] e non può essere prelevata, movimentata, consumata o spedita.',
    'lot_tracking_required' => 'Il numero di lotto è obbligatorio per l’articolo tracciato :sku.',
    'serial_tracking_required' => 'Il numero di serie è obbligatorio per l’articolo serializzato :sku.',
    'lot_cycle_detected' => 'Un lotto non può essere componente di se stesso, direttamente o tramite altri lotti.',
];
