<?php

declare(strict_types=1);

return [
    /*
    | When an import declaration is accepted by customs, the items become MRN lot proposals of the customs warehouse. With this
    | switch on they are also registered at once, but only when the tenant has exactly one usable customs warehouse authorization
    | and the item carries product, quantity and origin. Off by default: a declaration may be for free circulation, so the
    | warehouse keeper normally confirms each proposal.
    */
    'auto_register_from_customs' => filter_var(env('BONDED_AUTO_REGISTER_FROM_CUSTOMS', false), FILTER_VALIDATE_BOOLEAN),

    /*
    | VAT rate (percent) engaged on the guarantee by an automatic registration; no automatic registration without it.
    */
    'auto_register_vat_rate_percent' => env('BONDED_AUTO_REGISTER_VAT_RATE') === null ? null : (float) env('BONDED_AUTO_REGISTER_VAT_RATE'),
];
