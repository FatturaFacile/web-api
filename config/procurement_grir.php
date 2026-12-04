<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | GR/IR period closing (Mod 048)
    |--------------------------------------------------------------------------
    | The accounts of the month-end accrual of the goods received not invoiced, by accounting standard. A company can
    | override its own mapping (grir_account_mappings, tenant_id of the company); the seeder GrIrAccountMappingSeeder
    | writes these defaults as global rows. A company is mapped to a standard by its country: countries not listed use
    | `fallback_standard`.
    |
    | The accrual moves the clearing balance that the goods receipts credit (debit: clearing account) to the accrued
    | liability account the balance sheet shows ("fatture da ricevere" under OIC 19, "passive Rechnungsabgrenzung" under
    | Art. 959a OR / Swiss GAAP FER 3). The reversal of the first day of the next period restores the clearing balance, so
    | the supplier invoice posts against it as usual.
    */
    'country_standards' => [
        'CH' => 'swiss_or',
        'LI' => 'swiss_or',
        'IT' => 'oic',
        'SM' => 'oic',
    ],

    'fallback_standard' => 'oic',

    'standards' => [
        'swiss_or' => [
            'clearing_account_code' => '2010',
            'clearing_account_name' => 'GR/IR Clearing Account',
            'accrued_account_code' => '2300',
            'accrued_account_name' => 'Passive Rechnungsabgrenzung (Kreditoren nicht fakturiert, Art. 959a OR)',
        ],
        'oic' => [
            'clearing_account_code' => '2010',
            'clearing_account_name' => 'GR/IR Clearing Account',
            'accrued_account_code' => '2020',
            'accrued_account_name' => 'Fatture da ricevere (OIC 19)',
        ],
    ],
];
