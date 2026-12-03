<?php

declare(strict_types=1);

return [
    'alert' => [
        'subject' => 'Chargen kurz vor Ablauf (:count)',
        'greeting' => 'Restlaufzeit-Warnung',
        'intro' => ':count Charge(n) haben eine neue Warnstufe erreicht.',
        'line' => 'Charge :lot von :item: :stage, noch :days Tag(e) (:date).',
        'action' => 'Verfalldatum-Dashboard öffnen',
        'stage' => [
            'yellow' => 'beobachten / Verkaufsförderung',
            'removal' => 'Entnahmedatum erreicht',
            'red' => 'dringende Abverkaufsaktion',
        ],
    ],
    'errors' => [
        'hard_block' => 'Diese Entnahme verletzt eine Restlaufzeit- oder FEFO-Regel und erfordert die Ausnahme eines Verantwortlichen.',
        'confirmation_required' => 'Diese Entnahme verletzt eine Restlaufzeit- oder FEFO-Regel: Bestätigen Sie sie mit der Freigabe eines Verantwortlichen.',
        'override_not_authorized' => 'Die Ausnahme wurde nicht von einem Verantwortlichen freigegeben.',
    ],
];
