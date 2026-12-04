<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| OpenAPI.com Invoice integration (invoice.openapi.com)
|--------------------------------------------------------------------------
| The bearer token is stored per company (encrypted) in oai_settings; the values below are the system defaults.
*/
return [
    'base_urls' => [
        'production' => env('OPENAPI_INVOICE_BASE_URL', 'https://invoice.openapi.com'),
        'sandbox' => env('OPENAPI_INVOICE_SANDBOX_BASE_URL', 'https://test.invoice.openapi.com'),
    ],

    // HTTP transport.
    'timeout_seconds' => (int) env('OPENAPI_INVOICE_TIMEOUT', 30),
    'connect_timeout_seconds' => (int) env('OPENAPI_INVOICE_CONNECT_TIMEOUT', 10),
    'http_retries' => (int) env('OPENAPI_INVOICE_HTTP_RETRIES', 3),
    // First wait in milliseconds; every further retry doubles it (exponential backoff on 429 / 5xx / network errors).
    'http_retry_base_ms' => (int) env('OPENAPI_INVOICE_HTTP_RETRY_BASE_MS', 400),

    // Queued jobs: seconds between the attempts of a failed transmission or webhook processing.
    'job_backoff_seconds' => [30, 120, 600, 1800],
    'queue' => env('OPENAPI_INVOICE_QUEUE'),

    // Pages of invoices pulled by the periodic sync (limit 100 is the maximum of the API).
    'sync_page_size' => 100,
    'sync_max_pages' => 20,

    // Webhook inbox: callbacks older than this many days are pruned.
    'webhook_retention_days' => 90,
    'api_log_retention_days' => 30,

    // Hosts the signed attachment URLs (`downloadUrl`) may point to.
    'attachment_host_suffixes' => ['openapi.com', 'openapi.it', 'amazonaws.com'],
    'attachment_disk' => env('OPENAPI_INVOICE_ATTACHMENT_DISK'),

    // Agenzia delle Entrate receipt queue: documents sent in this Europe/Rome window are held until midnight.
    'receipts_queue_window' => ['timezone' => 'Europe/Rome', 'from' => '23:55', 'to' => '00:00'],
];
