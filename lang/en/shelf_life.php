<?php

declare(strict_types=1);

return [
    'alert' => [
        'subject' => 'Lots approaching expiry (:count)',
        'greeting' => 'Shelf-life alert',
        'intro' => ':count lot(s) reached a new shelf-life alert stage.',
        'line' => 'Lot :lot of :item: :stage, :days day(s) left (:date).',
        'action' => 'Open the shelf-life dashboard',
        'stage' => [
            'yellow' => 'monitor / promotional push',
            'removal' => 'removal alert date reached',
            'red' => 'urgent clearance',
        ],
    ],
    'errors' => [
        'hard_block' => 'This pick breaks a shelf-life or FEFO rule and needs a manager override.',
        'confirmation_required' => 'This pick breaks a shelf-life or FEFO rule: confirm it with a manager authorization.',
        'override_not_authorized' => 'The override was not authorized by a manager.',
    ],
];
