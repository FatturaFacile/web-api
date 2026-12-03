<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | Vault (module 25 Documents)
    |--------------------------------------------------------------------------
    | Every file of the DMS is written to the `dms_vault` disk: an encrypting decorator (AES-256-GCM, one random data
    | key per file wrapped by a per-tenant key derived from the master key) around the inner disk. Point
    | DMS_VAULT_INNER_DISK to an S3 compatible disk (`s3`) in production.
    */
    'vault' => [
        'disk' => 'dms_vault',
        'inner_disk' => env('DMS_VAULT_INNER_DISK'),
        'encrypt' => (bool) env('DMS_VAULT_ENCRYPT', true),
        // Base64 key (32 bytes) prefixed with `base64:`; the application key is used when it is empty.
        'master_key' => env('DMS_VAULT_MASTER_KEY'),
    ],

    /*
    |--------------------------------------------------------------------------
    | Storage quota
    |--------------------------------------------------------------------------
    | Default quota of a tenant in bytes (physical, deduplicated); a row in dms_tenant_quotas overrides it. Null means
    | unlimited.
    */
    'quota' => [
        'default_bytes' => env('DMS_DEFAULT_QUOTA_BYTES') !== null ? (int) env('DMS_DEFAULT_QUOTA_BYTES') : 5 * 1024 * 1024 * 1024,
        'warning_ratio' => 0.9,
    ],

    /*
    |--------------------------------------------------------------------------
    | Confidential documents
    |--------------------------------------------------------------------------
    | Roles (besides owners and administrators) that can see documents flagged as confidential.
    */
    'confidential_roles' => ['accountant', 'hr', 'hr_manager'],

    /*
    |--------------------------------------------------------------------------
    | OCR
    |--------------------------------------------------------------------------
    | `driver`: tesseract | google_vision | text. The built-in text engine always stays registered as the last
    | fallback so a missing binary or credential never blocks the pipeline.
    */
    'ocr' => [
        'driver' => env('DMS_OCR_DRIVER', 'text'),
        // Queue OCR for every new file the engines can read (off by default in the testing environment).
        'auto_queue' => (bool) env('DMS_OCR_AUTO_QUEUE', env('APP_ENV') !== 'testing'),
        'max_text_length' => 200000,
        'pdftotext_binary' => env('DMS_PDFTOTEXT_BINARY', 'pdftotext'),
        'pdftoppm_binary' => env('DMS_PDFTOPPM_BINARY', 'pdftoppm'),
        'tesseract' => [
            'binary' => env('DMS_TESSERACT_BINARY', 'tesseract'),
            'languages' => env('DMS_TESSERACT_LANGUAGES', 'ita+deu+fra+eng'),
            'timeout' => (int) env('DMS_TESSERACT_TIMEOUT', 120),
        ],
        'google_vision' => [
            'api_key' => env('DMS_GOOGLE_VISION_API_KEY'),
            'endpoint' => env('DMS_GOOGLE_VISION_ENDPOINT', 'https://vision.googleapis.com/v1/images:annotate'),
            'timeout' => (int) env('DMS_GOOGLE_VISION_TIMEOUT', 60),
        ],
        'image_mime_types' => ['image/jpeg', 'image/png', 'image/tiff', 'image/webp'],
    ],

    /*
    |--------------------------------------------------------------------------
    | Mobile capture
    |--------------------------------------------------------------------------
    */
    'capture' => [
        'max_kilobytes' => 20480,
        'max_dimension' => 3000,
    ],
];
