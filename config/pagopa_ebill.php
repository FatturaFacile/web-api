<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| PagoPA national node & Swiss eBill multi-biller hub (Mod 351 / Issue #597)
|--------------------------------------------------------------------------
|
| Every label of the hub lives in the translation store (seeders PagoPaEbillHubUiFrontendTranslations and PagoPaEbillHubCatalogTranslations, groups PAGOPA
| and EBILL_HUB). The identifier algorithms (IUV, notice number) follow SANP v3.x as described in Modules\PagoPaEbillHub\Domain\Services\SanpCodes; the
| barcode codeline and the App IO endpoint are REFERENCE values the creditor institution and its technical partner must check before going live.
*/

return [
    // Private disk of the notice PDFs and of the postal print queue.
    'disk' => env('PAGOPA_EBILL_DISK', 'local'),

    // How long a recipient directory answer is trusted before the next live lookup.
    'recipient_cache_hours' => (int) env('PAGOPA_EBILL_RECIPIENT_CACHE_HOURS', 24),

    // App IO REST base URL (Ocp-Apim-Subscription-Key header carries the service key of the creditor institution).
    'app_io_base_url' => env('PAGOPA_APP_IO_BASE_URL', 'https://api.io.pagopa.it/api/v1'),
];
