<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Elenco recuperato con successo.',
        'loaded' => 'Dati recuperati con successo.',
        'obligation_saved' => 'L’obbligo di rilevazione è stato salvato.',
        'obligation_deleted' => 'L’obbligo di rilevazione è stato eliminato.',
        'calendar_seeded' => 'Il calendario normativo è stato generato.',
        'run_compiled' => 'La rilevazione è stata compilata e verificata.',
        'field_overridden' => 'Il valore è stato rettificato e i controlli sono stati ripetuti.',
        'override_cleared' => 'La rettifica è stata rimossa e i controlli sono stati ripetuti.',
        'receipt_saved' => 'La ricevuta di invio è stata registrata.',
        'rule_saved' => 'La regola di mappatura è stata salvata.',
        'rule_deleted' => 'La regola di mappatura è stata eliminata.',
    ],
    'errors' => [
        'obligation_not_found' => 'Obbligo di rilevazione non trovato.',
        'run_not_found' => 'Dichiarazione non trovata.',
        'field_not_found' => 'Campo del questionario non trovato.',
        'rule_not_found' => 'Regola di mappatura non trovata.',
        'obligation_frozen' => 'L’obbligo è già stato inviato e non può più essere modificato.',
        'wrong_authority' => 'Questo obbligo appartiene a un altro ente statistico (:authority).',
        'invalid_export_format' => 'Il formato di esportazione :format non è disponibile per questa rilevazione.',
        'survey_authority_mismatch' => 'La rilevazione :survey non appartiene all’ente selezionato.',
        'invalid_reference_period' => 'Il periodo di riferimento :period non corrisponde alla periodicità della rilevazione.',
        'biennial_even_year_required' => 'Questa rilevazione si svolge solo negli anni pari (:year).',
        'duplicate_obligation' => 'L’obbligo :survey per :period esiste già.',
        'override_reason_required' => 'Per una rettifica manuale è obbligatorio indicare il motivo.',
        'export_blocked' => 'Il file ufficiale non può essere generato finché un controllo di plausibilità di livello ERRORE fallisce.',
        'export_required' => 'Genera il file ufficiale prima di registrare l’invio.',
        'run_not_latest' => 'Si può inviare solo l’ultima dichiarazione compilata.',
        'rule_read_only' => 'Le regole di mappatura predefinite di sistema sono in sola lettura: crea una regola aziendale per il campo.',
        'rule_exists' => 'Esiste già una regola aziendale per il campo :field.',
        'field_not_mappable' => 'Il campo :field è un totale calcolato e non può essere mappato.',
    ],
];
