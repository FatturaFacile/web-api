<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Elenco recuperato con successo.',
        'loaded' => 'Dati recuperati con successo.',
        'simulated' => 'Lo scenario è stato ricalcolato.',
        'results_saved' => 'Lo scenario e i suoi risultati sono stati salvati.',
        'plan_created' => 'Il piano è stato creato con gli scenari preimpostati.',
        'plan_saved' => 'Il piano è stato salvato.',
        'plan_deleted' => 'Il piano è stato eliminato.',
        'opening_saved' => 'La situazione patrimoniale di partenza è stata salvata.',
        'scenario_saved' => 'Lo scenario è stato salvato.',
        'scenario_deleted' => 'Lo scenario è stato eliminato.',
    ],
    'errors' => [
        'no_ledger_history' => 'La contabilità non ha registrazioni: inserisci a mano i saldi di partenza.',
        'opening_required' => 'I saldi di partenza sono obbligatori.',
        'preset_not_deletable' => 'Gli scenari preimpostati non si possono eliminare.',
        'range_order' => 'Il primo mese della variazione non può seguire l’ultimo.',
        'write_required' => 'Per salvare uno scenario serve l’accesso in scrittura al modulo di pianificazione finanziaria.',
        'unknown_driver' => 'Il driver ":driver" non esiste.',
        'driver_out_of_range' => 'Il driver ":driver" deve essere compreso tra :min e :max.',
    ],
];
