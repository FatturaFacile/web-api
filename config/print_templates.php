<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | PDF engine of the print templates (Mod 010)
    |--------------------------------------------------------------------------
    | "auto" prints with headless Chromium when its binary is configured and exists, otherwise with dompdf. Force an engine with "chromium" or "dompdf".
    */
    'engine' => env('PRINT_TEMPLATE_ENGINE', 'auto'),
    'chromium_binary' => env('PRINT_CHROMIUM_BINARY'),
    'chromium_timeout' => (int) env('PRINT_CHROMIUM_TIMEOUT', 40),
    'chromium_no_sandbox' => (bool) env('PRINT_CHROMIUM_NO_SANDBOX', false),
];
