<?php

declare(strict_types=1);

/*
| Testi dell'API per i listini multivaluta dinamici (Issue #455): messaggi di successo, errori di dominio (restituiti come problemi RFC 7807, il
| codice stabile è tradotto dal client come FXP.ERR.<codice>) e la notifica di uscita dal corridoio di cambio.
*/

return [
    'messages' => [
        'listed' => 'Elenco recuperato correttamente.',
        'shown' => 'Record recuperato correttamente.',
        'profile_saved' => 'Profilo di arrotondamento salvato.',
        'profile_deleted' => 'Profilo di arrotondamento eliminato.',
        'rounding_previewed' => 'Arrotondamento calcolato.',
        'price_list_saved' => 'Listino salvato.',
        'price_list_deleted' => 'Listino eliminato.',
        'item_saved' => 'Voce di listino salvata.',
        'items_generated' => 'Voci di listino generate.',
        'override_reset' => 'Override manuale rimosso: la voce ha di nuovo il prezzo calcolato.',
        'item_deleted' => 'Voce rimossa dal listino.',
        'corridor_saved' => 'Corridoio di cambio salvato.',
        'no_corridor' => 'Il listino non ha un corridoio di cambio.',
        'corridor_evaluated' => 'Corridoio di cambio valutato.',
        'proposal_dismissed' => 'Proposta di riprezzamento scartata.',
        'reprice_previewed' => 'Anteprima del riprezzamento calcolata.',
        'repriced' => 'Listino riprezzato sul nuovo tasso di cambio.',
        'margin_evaluated' => 'Margine valutato al tasso spot di oggi.',
        'margin_unlocked' => 'Avviso di margine sbloccato.',
        'margin_rejected' => 'Avviso di margine rifiutato.',
    ],

    'errors' => [
        'rounding_tier_invalid' => 'Una fascia di arrotondamento usa una strategia non valida (:strategy).',
        'rounding_tier_range' => 'Una fascia di arrotondamento ha il limite superiore (:to) non maggiore dell\'inferiore (:from).',
        'rounding_tier_overlap' => 'Le fasce di arrotondamento si sovrappongono.',
        'rounding_step_required' => 'Il passo di arrotondamento è obbligatorio e deve essere maggiore di zero.',
        'rounding_profile_in_use' => 'Il profilo è usato da almeno un listino e non può essere eliminato.',
        'rounding_profile_read_only' => 'I profili forniti dal sistema sono di sola lettura: duplicalo per modificarlo.',
        'same_currency' => 'La valuta di base e la valuta di destinazione devono essere diverse.',
        'fx_rate_invalid' => 'Il tasso di cambio deve essere maggiore di zero.',
        'base_price_list_required' => 'Con ancoraggio al listino base occorre scegliere il listino.',
        'validity_range_invalid' => 'La data di fine validità precede quella di inizio.',
        'code_taken' => 'Esiste già un listino con il codice :code.',
        'price_invalid' => 'Il prezzo deve essere maggiore di zero.',
        'item_exists' => 'Il prodotto è già presente nel listino.',
        'no_base_amount' => 'Per il prodotto non esiste una base di prezzo (listino base, costo o tasso di cambio recente).',
        'fx_rate_unavailable' => 'Nessun tasso di cambio recente disponibile per la coppia :pair.',
        'currency_unsupported' => 'La valuta non è supportata dai listini dinamici (:from, :to).',
        'price_list_not_found' => 'Listino non trovato.',
        'proposal_not_pending' => 'La proposta è già stata gestita.',
        'override_reason_required' => 'Il motivo dello sblocco è obbligatorio (almeno :min caratteri).',
        'margin_below_minimum' => ':lines riga/righe sotto il margine minimo (più basso :margin% contro :minimum% al tasso spot :rate): serve lo sblocco di un responsabile con il permesso approve-margin-override.',
    ],

    'notifications' => [
        'breach' => [
            'subject' => 'Corridoio di cambio superato: listino :code (:pair)',
            'body' => 'Il tasso spot :spot di :pair è fuori dal corridoio attorno al tasso di riferimento :reference da :days giorni consecutivi (scostamento :deviation%). Una proposta di riprezzamento attende la tua verifica.',
            'action' => 'Apri il listino per vedere l\'anteprima e applicare il riprezzamento guidato.',
        ],
    ],
];
