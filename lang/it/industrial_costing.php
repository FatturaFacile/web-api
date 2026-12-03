<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Elenco recuperato con successo.',
        'loaded' => 'Dati recuperati con successo.',
        'saved' => 'Dati salvati.',
        'deleted' => 'Elemento eliminato.',
        'synced' => 'Driver sincronizzati dall’ERP.',
        'simulated' => 'Simulazione BAB completata.',
        'closed' => 'Periodo chiuso e scritture analitiche registrate.',
        'computed' => 'Costi ABC calcolati.',
        'generated' => 'Valutazione generata.',
    ],
    'errors' => [
        'reciprocal_matrix_singular' => 'La matrice reciproca non ha soluzione: i centri di servizio si ribaltano il costo in circolo senza uscita verso la produzione.',
        'period_already_closed' => 'Il periodo :month/:year è già chiuso con questa metodologia.',
        'no_production_center' => 'Serve almeno un centro di costo di produzione diretta attivo.',
        'cost_center_cycle' => 'Il centro padre scelto genererebbe un ciclo nella gerarchia.',
        'cost_center_has_children' => 'Il centro di costo ha centri figli.',
        'cost_center_in_use' => 'Il centro di costo compare nei risultati di un periodo e non può essere eliminato.',
        'global_driver_read_only' => 'I driver predefiniti sono di sola lettura.',
        'matrix_self_allocation' => 'Un centro non può ribaltare costi su se stesso.',
        'run_not_found' => 'Nessuna esecuzione BAB trovata per il periodo.',
        'valuation_not_found' => 'Nessuna valutazione generata per il periodo.',
        'unsupported_export_format' => 'Formato di esportazione non supportato.',
        'invalid_export_request' => 'Anno, mese, metodologia e formato (csv, xlsx, pdf, json) sono obbligatori.',
    ],
    'enums' => [
        'item_type' => [
            'WIP_SEMILAVORATO' => 'Semilavorato (WIP)',
            'FINISHED_GOOD' => 'Prodotto finito',
        ],
    ],
    'export' => [
        'product_label' => 'Articolo',
        'item_type' => 'Tipo',
        'quantity' => 'Quantità',
        'completion_percentage' => 'Avanzamento %',
        'direct_cost_component' => 'Componente diretta',
        'indirect_industrial_overhead_component' => 'Spese generali industriali capitalizzate',
        'excluded_sub_activity_cost' => 'Oneri di sub-attività (esclusi)',
        'excluded_admin_commercial_cost' => 'Spese amministrative e commerciali (escluse)',
        'unit_valuation' => 'Valore unitario',
        'total_valuation' => 'Valore totale',
        'title_IT_OIC13' => 'Valutazione rimanenze OIC 13 — :month/:year',
        'title_CH_BAB_FER' => 'Valutazione rimanenze CO / Swiss GAAP FER (Herstellkosten) — :month/:year',
    ],
];
