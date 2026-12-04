<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Tenant sandbox and demo provisioning (Mod 105 / Issue #351)
|--------------------------------------------------------------------------
*/

return [
    // Hours a public demo or a clone lives before the hourly purge removes it (the administrator of a clone can ask for another value up to max_ttl_hours).
    'ttl_hours' => (int) env('SANDBOX_TTL_HOURS', 24),
    'max_ttl_hours' => (int) env('SANDBOX_MAX_TTL_HOURS', 24 * 14),

    // Public demos a single IP address may open per hour (the catalog and the status polling have their own, larger limit).
    'launch_per_hour' => (int) env('SANDBOX_LAUNCH_PER_HOUR', 10),

    // Domain of the e-mail addresses of the persona users. The reserved .invalid TLD (RFC 2606) can never receive a message.
    'persona_email_domain' => 'sandbox.invalid',

    // Rows per bulk insert when a template or a production tenant is cloned.
    'clone_chunk_size' => 400,

    // Tables never copied into a sandbox: secrets, credentials, sessions, tokens, integration endpoints, the tamper evident audit chains and the sandbox tables.
    'clone_excluded_table_patterns' => [
        '/^sandbox_/',
        '/^demo_/',
        '/(^|_)audit(_|$)/',
        '/^activity_log/',
        '/(^|_)api_keys?(_|$)/',
        '/(^|_)credentials?$/',
        '/(^|_)secrets?$/',
        '/(^|_)tokens?$/',
        '/webhook/',
        '/(^|_)passkeys?(_|$)/',
        '/webauthn/',
        '/^oauth_/',
        '/open_banking_consents/',
        '/(^|_)outbox(_|$)/',
        '/^tenant_user/',
        '/^tenant_invitations?/',
        '/^user_/',
        '/^trusted_/',
    ],

    // Application hosts an outbound HTTP call may reach from a sandbox (the sink-hole lets them through).
    'internal_hosts' => ['localhost', '127.0.0.1', '::1'],
];
