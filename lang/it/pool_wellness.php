<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Elenco recuperato con successo.',
        'loaded' => 'Dati recuperati con successo.',
        'installation_saved' => 'L’impianto è stato salvato.',
        'installation_deleted' => 'L’impianto è stato eliminato.',
        'asset_saved' => 'L’apparecchiatura del locale tecnico è stata salvata.',
        'asset_deleted' => 'L’apparecchiatura del locale tecnico è stata rimossa.',
        'contract_saved' => 'Il contratto stagionale è stato salvato.',
        'rule_saved' => 'La regola di dosaggio è stata salvata.',
        'evaluated' => 'Il campione d’acqua è stato valutato.',
        'log_saved' => 'Il campione d’acqua è stato registrato.',
        'payload_ingested' => 'I dati del fotometro sono stati importati come analisi dell’acqua.',
        'campaign_previewed' => 'L’anteprima della campagna è stata calcolata.',
        'campaign_created' => 'Gli interventi della campagna sono stati pianificati.',
        'visit_updated' => 'L’intervento è stato aggiornato.',
        'visit_completed' => 'L’intervento è stato completato, la giacenza del furgone scalata e le righe da fatturare preparate.',
        'entry_saved' => 'La registrazione è stata salvata.',
    ],
    'errors' => [
        'installation_not_found' => 'Impianto non trovato.',
        'asset_not_found' => 'Apparecchiatura del locale tecnico non trovata.',
        'contract_not_found' => 'Contratto stagionale non trovato.',
        'rule_not_found' => 'Regola di dosaggio non trovata.',
        'visit_not_found' => 'Intervento non trovato.',
        'global_rule_read_only' => 'Le regole di dosaggio globali non sono modificabili: aggiungere una regola aziendale con numero di priorità inferiore.',
        'installation_has_open_visits' => 'L’impianto ha interventi pianificati: annullarli prima.',
        'visit_not_open' => 'L’intervento è già completato o annullato.',
        'van_warehouse_required' => 'Scegliere il magazzino del furgone da cui prelevare i prodotti.',
        'invalid_photo' => 'La foto deve essere un’immagine JPEG, PNG o WebP entro il limite di dimensione.',
        'volume_required' => 'Il volume della vasca in metri cubi è obbligatorio.',
        'unrecognized_payload' => 'Nessun parametro noto trovato nei dati ricevuti.',
        'invalid_window' => 'Il periodo della campagna non è valido: la data finale non può precedere quella iniziale e il periodo è limitato.',
    ],
];
