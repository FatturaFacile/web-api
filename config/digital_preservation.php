<?php

declare(strict_types=1);

return [
    /*
    | Storage disk of the built-in WORM vault. Production should point it at an object-lock enabled bucket.
    */
    'disk' => env('PRESERVATION_WORM_DISK', 'preservation_worm'),

    /*
    | PDF/A conversion driver: ghostscript, libreoffice or simulated (test double, NOT real PDF/A conformance).
    */
    'pdfa_driver' => env('PRESERVATION_PDFA_DRIVER', 'ghostscript'),
    'ghostscript_binary' => env('PRESERVATION_GHOSTSCRIPT_BINARY', 'gs'),
    'libreoffice_binary' => env('PRESERVATION_LIBREOFFICE_BINARY', 'soffice'),

    /*
    | Without a configured RFC 3161 authority a local, non-qualified test authority signs the time stamp. It is allowed by
    | default only in the local and testing environments; elsewhere a real TSA is required unless the variable opts in.
    */
    'allow_local_tsa' => filter_var(env('PRESERVATION_ALLOW_LOCAL_TSA', in_array(env('APP_ENV', 'production'), ['local', 'testing'], true)), FILTER_VALIDATE_BOOLEAN),

    /*
    | Statutory minimum, in years (Italian CAD/AgID and Swiss CO Art. 958f).
    */
    'minimum_retention_years' => 10,

    /*
    | Retries of the HTTP calls to a conservator: attempts and wait in milliseconds.
    */
    'connector_retries' => 3,
    'connector_retry_wait_ms' => 200,

    /*
    | Swiss GeBüV/Olico rule set (used when the jurisdiction of a batch is CH or DUAL).
    | `check_interval_days`: a periodic availability/readability/integrity check older than this is reported as due.
    | `conservator_base_url`: API of the Swiss conservator; a tenant can override it with the `base_url` credential.
    */
    'swiss' => [
        'check_interval_days' => (int) env('PRESERVATION_SWISS_CHECK_INTERVAL_DAYS', 365),
        'conservator_base_url' => env('PRESERVATION_SWISS_CONSERVATOR_URL', ''),
    ],
];
