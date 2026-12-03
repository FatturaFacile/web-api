<?php

declare(strict_types=1);

return [
    'time_bank' => [
        'opening_exists' => 'Der Anfangssaldo dieses Mitarbeitenden wurde bereits gebucht.',
        'zero_minutes' => 'Der Betrag darf nicht null sein.',
        'insufficient_balance' => 'Das Zeitkonto deckt den beantragten Zeitausgleich nicht.',
    ],
    'payroll' => [
        'qr_iban_invalid' => 'Die QR-IBAN ist ungültig: Sie braucht eine gültige Prüfsumme und eine IID von 30000 bis 31999.',
    ],
    'employee_status' => [
        'invalid_transition' => 'Der Mitarbeitende kann nicht von ":from" zu ":to" wechseln.',
        'end_before_start' => 'Das Ende des Zeitraums darf nicht vor dem Beginn liegen.',
    ],
    'permit' => [
        'not_for_eu_citizen' => 'Für EU/EWR- oder Schweizer Staatsangehörige wird keine Aufenthaltsbewilligung erfasst.',
    ],
    'document' => [
        'history_immutable' => 'Die Versionshistorie eines Vertrags, Nachtrags oder einer Lohnabrechnung kann nicht gelöscht werden.',
        'not_versioned_type' => 'Nur Verträge, Nachträge und Lohnabrechnungen haben Versionen.',
        'not_latest_version' => 'Nur die neueste Version eines Dokuments kann ersetzt werden.',
    ],
];
