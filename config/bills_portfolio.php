<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | Bills of exchange and checks portfolio (Mod 229)
    |--------------------------------------------------------------------------
    */

    // The endorsement of an effect to a supplier leaves a contingent liability (memo accounts) until the effect is paid, as the endorser answers for it.
    'endorsement_contingent_liability' => true,

    // Language of the printed bill when the request names none.
    'form_language' => 'it',

    // Supported countries of the stamp duty rules and the country used when the company has none.
    'default_country' => 'IT',
];
