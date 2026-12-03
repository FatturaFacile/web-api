<?php

declare(strict_types=1);

return [
    'time_bank' => [
        'opening_exists' => 'The opening balance of this employee has already been booked.',
        'zero_minutes' => 'The amount must not be zero.',
        'insufficient_balance' => 'The time bank balance does not cover the requested time off.',
    ],
    'payroll' => [
        'qr_iban_invalid' => 'The QR-IBAN is not valid: it needs a valid checksum and an IID from 30000 to 31999.',
    ],
    'employee_status' => [
        'invalid_transition' => 'The employee cannot move from ":from" to ":to".',
        'end_before_start' => 'The end of the period cannot precede its start.',
    ],
    'permit' => [
        'not_for_eu_citizen' => 'A residence permit is not recorded for an EU/EEA/Swiss citizen.',
    ],
    'document' => [
        'history_immutable' => 'The version history of a contract, amendment or payslip cannot be deleted.',
        'not_versioned_type' => 'Only contracts, amendments and payslips have versions.',
        'not_latest_version' => 'Only the latest version of a document can be superseded.',
    ],
];
