<?php

declare(strict_types=1);

/**
 * Testi dell'API dell'orchestratore AI (Mod 119 / Issue #365). Le etichette della console stanno nell'archivio traduzioni (gruppo AI_ORCH).
 *
 * @return array<string, array<string, string>>
 */
return [
    'messages' => [
        'listed' => 'Politiche di instradamento AI caricate.',
        'policy_saved' => 'Politica di instradamento AI salvata.',
        'connectivity_tested' => 'Test di connessione completato.',
        'residency_saved' => 'Modalità di residenza dei dati salvata.',
        'budget_saved' => 'Budget mensile AI salvato.',
        'consumption' => 'Consumi e costi AI caricati.',
        'dispatched' => 'Richiesta AI completata.',
        'rag_indexed' => 'Record indicizzato per la ricerca nella conoscenza.',
        'rag_searched' => 'Ricerca nella conoscenza completata.',
    ],
    'errors' => [
        'tenant_not_found' => 'L’azienda non esiste.',
        'routing_policy_missing' => 'Nessuna politica di instradamento AI attiva per :capability.',
        'residency_blocked' => 'La modalità di residenza dei dati :mode non consente il provider :provider.',
        'residency_conflicts' => 'La modalità :mode non può essere applicata: queste funzioni usano ancora un provider che non consente: :capabilities.',
        'budget_exceeded' => 'Il budget mensile AI è esaurito (:spent di :cap :currency) e nessun modello locale può subentrare.',
        'budget_cap_invalid' => 'Il budget mensile deve essere un importo positivo con al massimo due decimali.',
        'provider_unavailable' => 'Il provider AI :provider è temporaneamente non disponibile.',
        'provider_auth_failed' => 'Il provider AI :provider ha rifiutato le credenziali.',
        'model_not_found' => 'Il provider AI :provider non conosce il modello configurato.',
        'provider_error' => 'Il provider AI :provider ha restituito un errore.',
        'provider_bad_response' => 'Il provider AI :provider ha restituito una risposta inattesa.',
        'provider_not_supported' => 'Il provider AI :provider non è supportato.',
        'capability_not_supported' => 'Il provider :provider non può servire la funzione :capability.',
        'api_key_required' => 'Il provider :provider richiede una chiave API.',
        'endpoint_invalid' => 'L’URL dell’endpoint non è valido: usare http(s), nessuna credenziale nell’URL e https per un provider cloud.',
        'fallback_same_as_primary' => 'Il fallback deve differire dal provider, dal modello o dall’endpoint primario.',
        'prompt_required' => 'Il prompt è obbligatorio.',
        'vision_input_required' => 'Serve almeno un’immagine per la lettura dei documenti.',
        'embedding_input_required' => 'Serve almeno un testo per gli embedding.',
        'embedding_empty' => 'Il provider ha restituito un embedding vuoto.',
        'embedding_dimension_exceeded' => 'L’embedding ha :dimension dimensioni, più delle :maximum dell’indice.',
        'rag_entity_invalid' => 'Il tipo o l’id del record non è valido.',
        'rag_permission_invalid' => 'Il permesso richiesto non è un nome di permesso valido.',
        'rag_too_many_chunks' => 'Il testo è troppo lungo: richiederebbe più di :maximum frammenti.',
    ],
];
