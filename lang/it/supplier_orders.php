<?php

declare(strict_types=1);

return [
    'errors' => [
        'order_status_not_allowed' => 'Non è possibile proporre modifiche a un ordine in stato :status.',
        'order_not_receivable' => 'Non è possibile creare un avviso di spedizione per un ordine in stato :status.',
        'order_already_confirmed' => 'L’ordine è già confermato.',
        'order_not_confirmable' => 'Un ordine in stato :status non può essere confermato.',
        'confirm_blocked_by_proposal' => 'L’ordine non può essere confermato così com’è finché una proposta di modifica attende una decisione.',
        'proposal_already_open' => 'Una proposta di modifica per questo ordine attende già una decisione.',
        'proposal_no_changes' => 'La proposta non modifica alcuna quantità, prezzo o data.',
        'proposal_line_not_in_order' => 'La riga :line non appartiene a questo ordine.',
        'proposal_line_duplicate' => 'La riga :line compare più volte nella proposta.',
        'proposal_invalid_quantity' => 'Riga :line: la quantità proposta deve essere maggiore di zero.',
        'proposal_quantity_below_received' => 'Riga :line: la quantità non può essere inferiore a quella già ricevuta (:received).',
        'proposal_date_in_past' => 'Riga :line: la data di consegna proposta è nel passato.',
        'proposal_not_pending' => 'La proposta non attende più una decisione (stato :status).',
        'proposal_stale' => 'Le righe dell’ordine sono cambiate dopo l’invio della proposta: rifiutala e chiedi al fornitore una nuova proposta.',
        'contract_exceeded' => 'La modifica supera l’importo residuo dell’accordo quadro.',
        'asn_not_editable' => 'Solo un avviso di spedizione in bozza può essere modificato (stato :status).',
        'asn_not_cancellable' => 'Un avviso di spedizione in stato :status non può più essere annullato.',
        'asn_not_submittable' => 'Solo un avviso di spedizione in bozza può essere inviato (stato :status).',
        'asn_no_lines' => 'L’avviso di spedizione non ha righe.',
        'asn_line_not_in_order' => 'La riga :line non appartiene all’ordine dell’avviso di spedizione.',
        'asn_invalid_quantity' => 'Riga :line: la quantità deve essere maggiore di zero.',
        'asn_quantity_exceeds_open' => 'Riga d’ordine :line: la quantità spedita :quantity supera la quantità ancora aperta (:allowed).',
        'asn_lot_required' => 'Riga :line: l’articolo è gestito a lotti, il numero di lotto del fornitore è obbligatorio.',
        'asn_expiry_required' => 'Riga :line: l’articolo ha una scadenza, la data di scadenza del lotto è obbligatoria.',
        'asn_expiry_before_production' => 'Riga :line: la data di scadenza precede la data di produzione.',
        'asn_expiry_in_past' => 'Riga :line: la data di scadenza del lotto è nel passato.',
        'asn_ddt_duplicate' => 'Il DDT :ddt è già stato usato in un altro avviso di spedizione di questo fornitore.',
        'asn_sscc_invalid' => 'L’SSCC :sscc non è valido: deve avere 18 cifre con il corretto check digit GS1.',
        'asn_sscc_duplicate' => 'L’SSCC :sscc è già in uso.',
        'asn_unit_line_unknown' => 'L’unità logistica :sscc fa riferimento alla riga :line, che non esiste.',
        'asn_unit_quantity_exceeds_line' => 'Riga :line: la quantità imballata nelle unità logistiche supera la quantità spedita.',
        'asn_not_receivable' => 'Un avviso di spedizione in stato :status non può essere ricevuto.',
        'asn_receipt_not_matching' => 'Il ricevimento merci non corrisponde a questo avviso di spedizione.',
        'asn_not_found' => 'Nessun avviso di spedizione corrisponde a questo codice.',
        'asn_sscc_not_on_notice' => 'L’SSCC :sscc non fa parte di questo avviso di spedizione.',
        'attachment_not_on_order' => 'Il file non è allegato a questo ordine.',
        'attachment_line_not_in_order' => 'La riga d’ordine non appartiene a questo ordine.',
        'attachment_file_missing' => 'Il file non è più disponibile.',
    ],

    'validation' => [
        'quantity_positive' => 'La quantità deve essere maggiore di zero.',
        'quantity_decimals' => 'La quantità può avere al massimo 4 decimali.',
        'price_not_negative' => 'Il prezzo non può essere negativo.',
        'price_decimals' => 'Il prezzo può avere al massimo 4 decimali.',
        'date_not_past' => 'La data non può essere nel passato.',
        'date_format' => 'Usa il formato AAAA-MM-GG.',
        'lines_required' => 'Aggiungi almeno una riga.',
        'reason_required' => 'Indica il motivo del rifiuto.',
        'arrival_after_ship' => 'L’arrivo previsto non può precedere la data di spedizione.',
        'file_not_allowed' => 'Il tipo di file non è consentito o il file supera i 20 MB.',
    ],

    'notification' => [
        'proposal_submitted' => [
            'subject' => 'Proposta di modifica sull’ordine :order',
            'body' => ':supplier propone modifiche a :lines riga/righe dell’ordine :order. Verifica e decidi nel portale fornitori.',
        ],
        'proposal_decided' => [
            'approved' => [
                'subject' => 'Modifica approvata sull’ordine :order',
                'body' => 'La tua proposta di modifica sull’ordine :order è stata approvata e l’ordine è stato aggiornato.',
            ],
            'rejected' => [
                'subject' => 'Modifica rifiutata sull’ordine :order',
                'body' => 'La tua proposta di modifica sull’ordine :order è stata rifiutata. L’ordine resta invariato.',
            ],
            'reason' => 'Motivo: :reason',
        ],
        'asn_submitted' => [
            'subject' => 'Avviso di spedizione :asn per l’ordine :order',
            'body' => ':supplier ha annunciato una spedizione per l’ordine :order (avviso :asn, DDT :ddt, arrivo previsto :date).',
        ],
    ],
];
