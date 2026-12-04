<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | Device transport (Mod 086)
    |--------------------------------------------------------------------------
    |
    | `simulated` answers like a healthy device without any connection (local development, CI): nothing reaches a printer, the Agenzia delle
    | Entrate or a payment terminal, and the emissions are marked `Simulated`. `network` talks to the devices (HTTP for the Epson XML service and the
    | cloud services, a TCP socket for the Custom, RCH and ESC/POS printers). A device that sits on a serial or USB port is always handed to the local
    | bridge instead: the server returns the payload and the bridge confirms the print.
    |
    */
    'transport' => env('FISCAL_PRINTERS_TRANSPORT', 'simulated'),

    /*
    | Payment terminals follow the same switch, set apart so that the receipts can be printed for real while the terminals are still simulated.
    */
    'terminal_transport' => env('FISCAL_PRINTERS_TERMINAL_TRANSPORT', env('FISCAL_PRINTERS_TRANSPORT', 'simulated')),

    /*
    | Seconds an unfinished terminal payment waits for the customer before it is marked as timed out.
    */
    'terminal_timeout_seconds' => (int) env('FISCAL_PRINTERS_TERMINAL_TIMEOUT', 120),

    /*
    | Hosts of the cloud payment terminals and of TWINT. The merchant and terminal identifiers live on the device.
    */
    'terminal_cloud' => [
        'sumup' => env('FISCAL_PRINTERS_SUMUP_URL', 'https://api.sumup.com'),
        'stripe' => env('FISCAL_PRINTERS_STRIPE_URL', 'https://api.stripe.com'),
    ],
];
