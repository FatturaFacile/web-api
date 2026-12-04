<?php

declare(strict_types=1);

return [
    'time_bank' => [
        'opening_exists' => 'Il saldo iniziale di questo dipendente è già stato registrato.',
        'zero_minutes' => 'L\'importo non può essere zero.',
        'insufficient_balance' => 'Il saldo della banca ore non copre il permesso richiesto.',
    ],
    'payroll' => [
        'qr_iban_invalid' => 'Il QR-IBAN non è valido: richiede un checksum corretto e un IID da 30000 a 31999.',
    ],
    'employee_status' => [
        'invalid_transition' => 'Il dipendente non può passare da ":from" a ":to".',
        'end_before_start' => 'La fine del periodo non può precedere l\'inizio.',
    ],
    'permit' => [
        'not_for_eu_citizen' => 'Il permesso di soggiorno non si registra per un cittadino UE/SEE/svizzero.',
    ],
    'document' => [
        'history_immutable' => 'Lo storico delle versioni di un contratto, di un addendum o di una busta paga non si elimina.',
        'not_versioned_type' => 'Solo contratti, addendum e buste paga hanno versioni.',
        'not_latest_version' => 'Solo l\'ultima versione di un documento può essere sostituita.',
    ],
];
