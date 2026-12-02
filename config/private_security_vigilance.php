<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Private security and vigilance vertical (Mod 282 / Issue #528)
|--------------------------------------------------------------------------
|
| Guards (GPG, DM 269/2010 in Italy; VSSU / cantonal authorisation in Switzerland), NFC / GPS patrol tours, alarm interventions and vigilance contracts.
| Every label lives in the translation store (seeder PrivateSecurityVigilanceTranslations, keys PRIVATE_SECURITY.*).
| The thresholds below are operational defaults of the practice: the security institute must check the regulatory renewal periods of its own prefecture or
| canton before relying on the alerts.
*/

return [
    'compliance' => [
        // A document that expires within this number of days is reported as "expiring soon".
        'expiring_soon_days' => 30,
        // Days before the expiry (0 = the day of the expiry) at which the scheduled scanner raises an alert.
        'alert_thresholds_days' => [30, 15, 7, 0],
    ],

    'patrol' => [
        // Maximum age of a scan accepted from an offline terminal on sync (hours); older scans are still stored, flagged in the notes.
        'offline_sync_max_age_hours' => 72,
    ],

    'alarm' => [
        // Prefix of the progressive report number (PREFIX-YYYY-000001).
        'report_prefix' => 'AL',
    ],

    'billing' => [
        'default_document_type' => 'TD01',
        'recurring_description_key' => 'recurring',
    ],
];
