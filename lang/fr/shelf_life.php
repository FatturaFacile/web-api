<?php

declare(strict_types=1);

return [
    'alert' => [
        'subject' => 'Lots proches de la péremption (:count)',
        'greeting' => 'Alerte de durée de vie',
        'intro' => ':count lot(s) ont atteint un nouveau seuil d’alerte.',
        'line' => 'Lot :lot de :item : :stage, encore :days jour(s) (:date).',
        'action' => 'Ouvrir le tableau de bord des péremptions',
        'stage' => [
            'yellow' => 'à surveiller / action promotionnelle',
            'removal' => 'date de retrait atteinte',
            'red' => 'écoulement urgent',
        ],
    ],
    'errors' => [
        'hard_block' => 'Ce prélèvement enfreint une règle de durée de vie ou FEFO et exige la dérogation d’un responsable.',
        'confirmation_required' => 'Ce prélèvement enfreint une règle de durée de vie ou FEFO : confirmez-le avec l’autorisation d’un responsable.',
        'override_not_authorized' => 'La dérogation n’a pas été autorisée par un responsable.',
    ],
];
