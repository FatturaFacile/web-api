<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Voice assistants (Mod 121 / Issue #367)
|--------------------------------------------------------------------------
|
| Amazon Alexa, Google Assistant, Apple Siri Shortcuts and the in-app voice console. Secrets are read from the environment only.
|
*/

return [
    'pin' => [
        'min_length' => 4,
        'max_length' => 6,
        'max_failed_attempts' => 3,
        'lockout_minutes' => 15,
        // How long a verified PIN keeps the elevated session open for sensitive intents.
        'elevation_minutes' => 5,
        // How long a challenged intent waits for the spoken PIN.
        'pending_intent_ttl_seconds' => 120,
    ],

    'session' => [
        'ttl_seconds' => 900,
    ],

    'default_locale' => env('VOICE_ASSISTANT_DEFAULT_LOCALE', 'it-CH'),

    'oauth' => [
        // Account linking (Authorization Code Grant + PKCE S256), one client per platform.
        'code_ttl_seconds' => 120,
        'access_ttl_seconds' => 3600,
        'token_ttl_days' => 90,
        'clients' => [
            'alexa' => [
                'client_id' => env('VOICE_ALEXA_CLIENT_ID', 'fatturafacile-alexa'),
                'client_secret' => env('VOICE_ALEXA_CLIENT_SECRET'),
                // Alexa only redirects to the URLs shown in the developer console (Pitangui / Layla / Tokyo).
                'redirect_uris' => array_values(array_filter(explode(',', (string) env('VOICE_ALEXA_REDIRECT_URIS', 'https://pitangui.amazon.com/api/skill/link/M1,https://layla.amazon.com/api/skill/link/M1,https://alexa.amazon.co.jp/api/skill/link/M1')))),
                'platform' => 'amazon_alexa_skill',
            ],
            'google' => [
                'client_id' => env('VOICE_GOOGLE_CLIENT_ID', 'fatturafacile-google'),
                'client_secret' => env('VOICE_GOOGLE_CLIENT_SECRET'),
                'redirect_uris' => array_values(array_filter(explode(',', (string) env('VOICE_GOOGLE_REDIRECT_URIS', '')))),
                'platform' => 'google_assistant_action',
            ],
            'siri' => [
                'client_id' => env('VOICE_SIRI_CLIENT_ID', 'fatturafacile-siri'),
                'client_secret' => null,
                'redirect_uris' => ['fatturafacile://voice/callback'],
                'platform' => 'apple_siri_app_shortcuts',
            ],
            'mobile' => [
                'client_id' => env('VOICE_MOBILE_CLIENT_ID', 'fatturafacile-mobile-voice'),
                'client_secret' => null,
                'redirect_uris' => ['fatturafacile://voice/callback'],
                'platform' => 'in_app_voice_webrtc',
            ],
        ],
    ],

    'alexa' => [
        'skill_id' => env('VOICE_ALEXA_SKILL_ID'),
        // Signature and timestamp verification of the Alexa requests. Switch off only in local development and tests.
        'verify_signature' => (bool) env('VOICE_ALEXA_VERIFY_SIGNATURE', true),
        'timestamp_tolerance_seconds' => 150,
        'certificate_host' => 's3.amazonaws.com',
        'certificate_path_prefix' => '/echo.api/',
        'certificate_cache_seconds' => 3600,
    ],

    'google' => [
        'project_id' => env('VOICE_GOOGLE_PROJECT_ID'),
        // Shared secret that the Google fulfillment webhook sends in the Authorization header (or the Bearer token of the linked user).
        'webhook_secret' => env('VOICE_GOOGLE_WEBHOOK_SECRET'),
        'verify_secret' => (bool) env('VOICE_GOOGLE_VERIFY_SECRET', false),
    ],

    'speech_to_text' => [
        'default' => env('VOICE_STT_PROVIDER', 'whisper'),
        'max_audio_kilobytes' => 5120,
        'allowed_mimes' => ['webm', 'wav', 'mp3', 'mp4', 'm4a', 'ogg', 'oga', 'mpga', 'flac'],
        'providers' => [
            'whisper' => [
                'api_key' => env('VOICE_WHISPER_API_KEY', env('OPENAI_API_KEY')),
                'endpoint' => env('VOICE_WHISPER_ENDPOINT', 'https://api.openai.com/v1/audio/transcriptions'),
                'model' => env('VOICE_WHISPER_MODEL', 'whisper-1'),
                'timeout_seconds' => 30,
            ],
            'gemini' => [
                'api_key' => env('VOICE_GEMINI_API_KEY', env('GEMINI_API_KEY')),
                'endpoint' => env('VOICE_GEMINI_ENDPOINT', 'https://generativelanguage.googleapis.com/v1beta/models'),
                'model' => env('VOICE_GEMINI_MODEL', 'gemini-2.0-flash'),
                'timeout_seconds' => 30,
            ],
        ],
    ],

    'pick_by_voice' => [
        // The check digits are the last digits of the barcode of the location (or of the production order number), as printed on its label.
        'check_digit_length' => 2,
        // The suffix of the barcode that the operator reads to confirm the item.
        'barcode_suffix_length' => 4,
    ],

    'briefing' => [
        'top_debtors' => 3,
        'payables_window_days' => 7,
    ],

    'intents' => [
        'max_note_length' => 2000,
    ],
];
