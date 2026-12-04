<?php

declare(strict_types=1);

return [
    'messages' => [
        'ok' => 'Operazione riuscita',
        'policy_saved' => 'La policy di ottimizzazione è stata salvata.',
        'recalculated' => 'L’ottimizzazione delle scorte è stata ricalcolata.',
        'transfer_approved' => 'Il trasferimento è stato approvato e l’ordine di trasferimento è stato creato.',
        'transfer_rejected' => 'Il suggerimento di trasferimento è stato rifiutato: la quantità resta nel suggerimento di ordine d’acquisto.',
        'transfers_bulk_approved' => 'I suggerimenti di trasferimento selezionati sono stati elaborati.',
        'simulated' => 'La simulazione è stata calcolata. La policy non è stata modificata.',
        'simulation_applied' => 'I livelli di servizio simulati sono stati applicati alla policy.',
    ],
    'errors' => [
        'transfer_not_pending' => 'Si può decidere solo un suggerimento di trasferimento in attesa (è :status).',
        'source_stock_insufficient' => 'Il magazzino di origine non ha più la merce: :available disponibili, :requested richiesti.',
        'warehouse_unknown' => 'Il magazzino di origine o di destinazione del suggerimento non esiste più.',
        'transfer_suggestion_unknown' => 'Il suggerimento di trasferimento non esiste.',
        'transfer_order_refused' => 'Non è stato possibile creare l’ordine di trasferimento per questo suggerimento.',
        'abc_shares_invalid' => 'Le quote A, B e C devono sommare 100 %.',
    ],
];
