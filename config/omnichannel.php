<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Omnichannel messaging (Mod 143 / Issue #389)
|--------------------------------------------------------------------------
|
| Gateway endpoints (overridable for sandboxes and tests), the Swiss and Italian telecom rules, the PDF attachment storage and the cascade fallback.
|
*/

return [
    'whatsapp' => [
        'base_url' => env('OMNICHANNEL_WHATSAPP_BASE_URL', 'https://graph.facebook.com'),
        'api_version' => env('OMNICHANNEL_WHATSAPP_API_VERSION', 'v21.0'),
        // Seconds Meta keeps a customer service window open after the last inbound message of the customer.
        'session_window_hours' => 24,
    ],

    'telegram' => [
        'base_url' => env('OMNICHANNEL_TELEGRAM_BASE_URL', 'https://api.telegram.org'),
    ],

    'sms' => [
        'twilio_base_url' => env('OMNICHANNEL_TWILIO_BASE_URL', 'https://api.twilio.com'),
        'skebby_base_url' => env('OMNICHANNEL_SKEBBY_BASE_URL', 'https://api.skebby.it/API/v1.0/REST'),
        'swisscom_base_url' => env('OMNICHANNEL_SWISSCOM_BASE_URL', 'https://api.swisscom.com/messaging/sms'),
        // Numeric (or short code) sender used for +39 numbers when the alphanumeric alias is not registered at AGCOM (Delibera 42/13/CIR).
        'certified_numeric_sender' => env('OMNICHANNEL_CERTIFIED_NUMERIC_SENDER', ''),
        'credits_per_segment' => '1.0000',
    ],

    'http' => [
        'timeout_seconds' => 15,
        'retries' => 3,
        'retry_sleep_ms' => 250,
    ],

    'attachments' => [
        'disk' => env('OMNICHANNEL_ATTACHMENTS_DISK', 'local'),
        'directory' => 'omnichannel',
        // Minutes the signed media URL handed to the gateways stays valid.
        'url_ttl_minutes' => 60,
    ],

    'fallback' => [
        'default_delay_minutes' => 5,
        'min_delay_minutes' => 1,
        'max_delay_minutes' => 1440,
    ],

    'opt_out_keywords' => ['STOP', 'STOPP', 'ARRET', 'UNSUBSCRIBE'],

    'webhooks' => [
        // Seconds an SMS provider callback signature stays valid when it carries a timestamp.
        'tolerance_seconds' => 300,
    ],

    'broadcast' => [
        'channel' => 'tenant.{tenantId}.omnichannel',
    ],
];
