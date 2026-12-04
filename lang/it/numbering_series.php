<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Sezionali recuperati con successo.',
        'types_listed' => 'Tipi di documento recuperati con successo.',
        'created' => 'Il sezionale è stato aperto.',
        'updated' => 'Il sezionale è stato aggiornato.',
    ],
    'errors' => [
        'exists' => 'Esiste già un sezionale per questo tipo di documento e questo anno fiscale.',
        'in_use' => 'Questo sezionale ha già emesso dei numeri: prefisso e prossimo numero non si possono cambiare, così la numerazione resta progressiva e senza buchi.',
        'padding_shrinks' => 'La larghezza del numero può aumentare ma non diminuire.',
    ],
];
