<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Responsibility centers and transfer pricing (Mod 226 / Issue #472)
|--------------------------------------------------------------------------
*/

return [
    // Width of the warning zone inside the interquartile range, in percent of Q3 - Q1, measured inwards from Q1 and Q3.
    'corridor_buffer_pct' => (float) env('TP_CORRIDOR_BUFFER_PCT', 10),

    // Default contractual mark-up of a cost plus agreement (percent), proposed by the form.
    'default_markup_pct' => 5.0,

    // Keywords (lower case, any language) that classify a cost as shareholder activity (OECD chapter VII): never recharged.
    'shareholder_keywords' => [
        'board meeting', 'board of directors', 'shareholder', 'general meeting', 'group consolidation', 'statutory consolidation', 'investor relations',
        'verwaltungsrat', 'aktionär', 'generalversammlung', 'konzernabschluss',
        'consiglio di amministrazione', 'assemblea dei soci', 'azionista', 'bilancio consolidato', 'relazioni con gli investitori',
        'conseil d’administration', 'actionnaire', 'assemblée générale', 'comptes consolidés',
    ],

    // Keywords that classify a cost as pass-through: third party cost incurred on behalf of the subsidiaries, recharged without mark-up.
    'pass_through_keywords' => [
        'pass-through', 'pass through', 'on behalf of', 'rebilled at cost', 're-invoiced at cost',
        'weiterverrechnet', 'durchlaufposten', 'ribaltato senza ricarico', 'addebito a costo', 'refacturé à l’identique', 'sans marge',
    ],
];
