<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Séries de numérotation récupérées avec succès.',
        'types_listed' => 'Types de document récupérés avec succès.',
        'created' => 'La série de numérotation a été ouverte.',
        'updated' => 'La série de numérotation a été mise à jour.',
    ],
    'errors' => [
        'exists' => 'Une série existe déjà pour ce type de document et cet exercice.',
        'in_use' => 'Cette série a déjà attribué des numéros : le préfixe et le prochain numéro ne peuvent pas changer, afin que la numérotation reste progressive et sans trou.',
        'padding_shrinks' => 'La largeur du numéro peut augmenter mais pas diminuer.',
    ],
];
