<?php

declare(strict_types=1);

return [
    'messages' => [
        'lookup_done' => 'Ricerca nei registri completata.',
        'duplicates_checked' => 'Controllo dei duplicati completato.',
        'preview_loaded' => 'Anteprima di unione caricata.',
        'merged' => 'Le anagrafiche sono state unite.',
        'listed' => 'Elenco recuperato con successo.',
        'candidate_resolved' => 'La decisione è stata registrata.',
        'batch_queued' => 'L’arricchimento e la scansione dei duplicati sono stati messi in coda.',
    ],
    'errors' => [
        'title' => 'Regola dei dati anagrafici violata',
        'detect_needs_a_key' => 'Inserisci almeno un nome, una partita IVA, un codice fiscale, un IBAN, un’email o un telefono.',
        'partner_not_found' => 'Una delle anagrafiche non esiste, appartiene a un’altra azienda o è già stata unita.',
        'candidate_not_found' => 'Candidato duplicato non trovato.',
        'candidate_already_resolved' => 'Questo candidato è già stato risolto.',
        'candidate_not_mergeable' => 'Questo candidato non ha una seconda anagrafica registrata, quindi non può essere unito.',
        'resolution_action_invalid' => 'Scegli Merge, KeepBoth o Discard.',
        'merge_nothing_to_absorb' => 'Scegli almeno un’anagrafica da unire a quella che sopravvive.',
        'merge_into_itself' => 'Un’anagrafica non può essere unita a se stessa.',
        'merge_survivor_not_in_candidate' => 'L’anagrafica che sopravvive deve essere una delle due del candidato.',
        'merge_field_not_mergeable' => 'Il campo :field non può essere scelto in un’unione.',
        'merge_resolution_source_invalid' => 'Il valore del campo :field deve provenire da una delle anagrafiche da unire.',
        'merge_reference_blocked' => 'Le anagrafiche non possono essere unite: un riferimento non può essere spostato (:detail).',
    ],
];
