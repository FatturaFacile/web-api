<?php

declare(strict_types=1);

return [
    'channel' => [
        'not_configured' => 'Configura il canale prima di provarlo.',
    ],
    'conversation' => [
        'closed' => 'La conversazione è chiusa.',
    ],
    'campaign' => [
        'not_cancellable' => 'Si può annullare solo una campagna in bozza o pianificata.',
        'segment_not_found' => 'Seleziona un segmento esistente in questa azienda.',
        'locked' => 'Una campagna inviata o in corso non si può più modificare.',
        'segment_required' => 'Scegli prima il segmento del pubblico.',
    ],
    'template' => [
        'not_found' => 'Nessun modello attivo per questo codice e canale.',
        'missing_variables' => 'Variabili mancanti: :variables.',
        'unknown_document_type' => 'Scegli fattura o preventivo come tipo di documento.',
        'stray_braces' => 'I segnaposto si scrivono {{ nome }}, con nome minuscolo; non sono ammesse altre parentesi graffe.',
    ],
    'webhook' => [
        'unknown_channel' => 'Nessun canale email in ingresso trovato.',
        'invalid_signature' => 'Firma non valida o scaduta.',
    ],
];
