<?php

declare(strict_types=1);

return [
    'title' => 'F24 payment summary',
    'notice' => 'Working paper, not valid for payment: pay with the telematic file or the official form of the Agenzia delle Entrate.',
    'taxpayer' => 'Taxpayer',
    'fiscal_code' => 'Fiscal code',
    'name' => 'Name',
    'payment_date' => 'Payment date',
    'status' => 'Status',
    'tax_code' => 'Tax code',
    'institution' => 'Institution',
    'reference' => 'Reference',
    'period' => 'Period',
    'debit' => 'Debit',
    'credit' => 'Credit',
    'section_total' => 'Section total',
    'total_debit' => 'Total debit',
    'total_credit' => 'Total credit',
    'total_payable' => 'Total payable',
    'statuses' => [
        'draft' => 'Draft',
        'validated' => 'Validated',
        'generated' => 'File generated',
        'paid' => 'Paid',
    ],
    'sections' => [
        'erario' => 'Tax office',
        'inps' => 'INPS',
        'regioni' => 'Regions and local authorities',
        'imu' => 'IMU and local taxes',
        'inail' => 'INAIL',
    ],
];
