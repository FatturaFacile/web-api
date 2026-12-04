<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Elenco recuperato con successo.',
        'loaded' => 'Dati recuperati con successo.',
        'policy_saved' => 'La policy di governance IA è stata salvata.',
        'routing_saved' => 'La regola di instradamento è stata salvata.',
        'routing_deleted' => 'La regola di instradamento è stata rimossa.',
        'routing_tested' => 'Il test di connessione è stato completato.',
        'budget_saved' => 'Il budget è stato salvato.',
        'budget_deleted' => 'Il budget è stato rimosso.',
        'opt_out_saved' => 'L\'opposizione è stata registrata ed è efficace subito.',
        'opt_out_revoked' => 'L\'opposizione è stata revocata.',
        'hitl_approved' => 'Il risultato IA è stato approvato.',
        'hitl_rejected' => 'Il risultato IA è stato respinto.',
        'redaction_tested' => 'L\'anteprima di redazione è stata generata. Nessun modello è stato chiamato.',
        'chain_verified' => 'La catena di hash del registro è stata verificata.',
        'exported' => 'Il registro è stato esportato.',
    ],
    'errors' => [
        'no_sovereign_route' => ['title' => 'Nessuna rotta IA conforme', 'detail' => 'Nessuna rotta attiva rispetta le regole di sovranità della classe di dati :class. La richiesta è stata bloccata.'],
        'budget_exceeded' => ['title' => 'Budget IA esaurito', 'detail' => 'Il budget :level con blocco rigido del mese è esaurito.'],
        'ai_disabled' => ['title' => 'Trattamento IA disattivato', 'detail' => 'L\'azienda ha disattivato il trattamento IA.'],
        'opted_out' => ['title' => 'Opposizione al trattamento IA', 'detail' => 'Un soggetto (:subject) coinvolto nella richiesta si è opposto al trattamento IA.'],
        'provider_unavailable' => ['title' => 'Provider IA non disponibile', 'detail' => 'Il provider :provider non ha risposto. Riprovare più tardi.'],
        'audit_immutable' => ['title' => 'Registro in sola aggiunta', 'detail' => 'I record del registro di trasparenza IA non possono essere modificati o rimossi.'],
        'cloud_provider_not_local' => ['title' => 'Rotta non valida', 'detail' => 'Un provider cloud non può essere indicato come eseguito su infrastruttura aziendale.'],
        'unsafe_primary_route' => ['title' => 'Rotta non consentita', 'detail' => 'La rotta primaria invierebbe dati :class fuori da un deployment sovrano (on-premise, oppure CH/UE con zero data retention).'],
        'unsafe_fallback_route' => ['title' => 'Fallback non consentito', 'detail' => 'La rotta di fallback invierebbe dati :class fuori da un deployment sovrano (on-premise, oppure CH/UE con zero data retention).'],
        'subject_not_found' => ['title' => 'Soggetto non trovato', 'detail' => 'Il soggetto (:subject) non esiste in questa azienda.'],
        'hitl_not_pending' => ['title' => 'Revisione già decisa', 'detail' => 'Questo risultato IA non è in attesa di una decisione umana.'],
        'hitl_notes_required' => ['title' => 'Note obbligatorie', 'detail' => 'Spiegare il motivo del rifiuto del risultato IA.'],
        'hitl_required' => ['title' => 'Approvazione umana richiesta', 'detail' => 'Il risultato IA deve essere approvato da un revisore prima di modificare qualsiasi dato.'],
    ],
];
