<?php

declare(strict_types=1);

return [
    'alert' => [
        'subject' => 'Lotti in prossimità della scadenza (:count)',
        'greeting' => 'Avviso di vita utile',
        'intro' => ':count lotto/i ha raggiunto una nuova soglia di allerta.',
        'line' => 'Lotto :lot di :item: :stage, mancano :days giorno/i (:date).',
        'action' => 'Apri il cruscotto scadenze',
        'stage' => [
            'yellow' => 'da monitorare / spinta promozionale',
            'removal' => 'data di rimozione raggiunta',
            'red' => 'smaltimento urgente',
        ],
    ],
    'errors' => [
        'hard_block' => 'Questo prelievo viola una regola di vita utile o FEFO e richiede la deroga di un responsabile.',
        'confirmation_required' => 'Questo prelievo viola una regola di vita utile o FEFO: confermalo con l’autorizzazione di un responsabile.',
        'override_not_authorized' => 'La deroga non è stata autorizzata da un responsabile.',
    ],
];
