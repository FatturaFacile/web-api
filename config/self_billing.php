<?php

declare(strict_types=1);

return [

    /*
    | Disk of the generated self-billing artefacts (FatturaPA XML, PDF, structured JSON). Defaults to the disk of the
    | supplier portal documents. Files are always stored under self-billing/{tenant}/{supplier}/{run}/, so one company
    | can never reach the files of another.
    */
    'disk' => env('SELF_BILLING_DISK'),

    /*
    | Swiss procedure (Gutschriftsverfahren): the article printed in the statutory sentence of the credit document. It is
    | configuration, not wording, so the tax advisor of the company can correct it without touching the translations.
    */
    'ch' => [
        'legal_article' => env('SELF_BILLING_CH_LEGAL_ARTICLE', '27'),
    ],

    /*
    | Italy: the regime the supplier is declared under when the agreement does not say (RF01 = ordinary).
    */
    'it' => [
        'default_supplier_regime' => 'RF01',
        'payment_mode' => 'MP05',
    ],

    /*
    | Hour of the day (company calendar, 24h) at which the scheduler looks for agreements that are due.
    */
    'schedule_time' => env('SELF_BILLING_SCHEDULE_TIME', '04:40'),

    /*
    | Upper bound of the period a run may cover, in days, to keep a mistyped date from billing years of receipts at once.
    */
    'max_period_days' => 400,
];
