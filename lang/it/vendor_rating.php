<?php

declare(strict_types=1);

return [
    'errors' => [
        'weights_must_sum_to_100' => 'I pesi dei quattro KPI devono sommare esattamente 100.',
        'weight_out_of_range' => 'Ogni peso deve essere compreso tra 0 e 100.',
        'thresholds_must_descend' => 'Le soglie devono essere decrescenti: classe A sopra B sopra C, tutte sopra 0 e la classe A al massimo 100.',
        'window_out_of_range' => 'La finestra mobile deve essere compresa tra 1 e 60 mesi.',
    ],
    'validation' => [
        'weights_required' => 'I pesi dei KPI sono obbligatori.',
        'weight_required' => 'Ogni KPI richiede un peso.',
        'weight_numeric' => 'Un peso deve essere un numero.',
        'weight_between' => 'Un peso deve essere compreso tra 0 e 100.',
        'thresholds_required' => 'Le soglie delle classi sono obbligatorie.',
        'threshold_required' => 'Ogni classe richiede una soglia.',
        'threshold_numeric' => 'Una soglia deve essere un numero.',
        'threshold_between' => 'Una soglia deve essere compresa tra 0 e 100.',
        'window_integer' => 'La finestra mobile deve essere un numero intero di mesi.',
        'window_between' => 'La finestra mobile deve essere compresa tra 1 e 60 mesi.',
    ],
    'tiers' => [
        'A' => ['name' => 'Classe A', 'meaning' => 'Fornitore preferenziale / strategico'],
        'B' => ['name' => 'Classe B', 'meaning' => 'Fornitore qualificato / standard'],
        'C' => ['name' => 'Classe C', 'meaning' => 'Condizionato / sotto osservazione'],
        'BLOCKED' => ['name' => 'Bloccato', 'meaning' => 'Punteggio sotto il minimo o blocco critico di conformità'],
    ],
    'kpis' => [
        'delivery' => ['name' => 'Puntualità di consegna (OTIF)', 'description' => 'Quota di righe d\'ordine consegnate in tempo e per intero rispetto a data e quantità promesse.'],
        'quality' => ['name' => 'Qualità della merce in ingresso', 'description' => 'Quota di merce accettata dopo il controllo, ridotta dai rapporti di non conformità (NCR).'],
        'price' => ['name' => 'Competitività di prezzo', 'description' => 'Prezzi ordinati e fatturati rispetto al listino e all\'ordine d\'acquisto.'],
        'compliance' => ['name' => 'Documenti e conformità', 'description' => 'Quota dei documenti richiesti approvati e non scaduti.'],
    ],
    'hints' => [
        'WEAKEST_KPI' => 'Il KPI che le costa più punti è ":kpi" (:value su 100, :points_lost punti persi).',
        'TIP_DELIVERY' => 'Consegni la quantità promessa entro la data promessa e confermi date e quantità sull\'ordine.',
        'TIP_QUALITY' => 'Riduca la merce scartata e i rapporti di non conformità: controlli la merce prima della spedizione.',
        'TIP_PRICE' => 'Fatturi al prezzo unitario ordinato e mantenga aggiornato il listino.',
        'TIP_COMPLIANCE' => 'Carichi i documenti mancanti o scaduti e li mantenga validi.',
        'COMPLIANCE_BLOCKED' => 'Il suo fascicolo è bloccato: il documento obbligatorio ":document" risulta :reason.',
        'DOCUMENT_EXPIRING' => 'Il documento ":document" scade il :date (tra :days giorni): carichi il rinnovo.',
        'KEEP_UP' => 'Nessuna azione necessaria: continui così.',
    ],
    'reasons' => ['missing' => 'mancante', 'rejected' => 'respinto', 'expired' => 'scaduto'],
    'notification' => [
        'downgraded' => [
            'subject' => 'Valutazione fornitore in calo: :supplier',
            'body' => 'La valutazione del fornitore :supplier è passata da :previous a :tier (punteggio :score).',
        ],
    ],
];
