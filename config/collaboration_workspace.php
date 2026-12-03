<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Collaboration workspace: Microsoft Teams, Slack and Google Workspace (Mod 120 / Issue #366)
|--------------------------------------------------------------------------
|
| The credentials of the three FatturaFacile applications (one Slack app, one Azure bot / Entra application and one Google OAuth client serve every
| company; each company connects its own workspace by OAuth2), the endpoints (overridable for sandboxes and tests) and the ERP records a chat link
| can preview. The secrets come from the environment only.
|
*/

return [
    'oauth' => [
        // Where the providers send the browser back to after the consent: a page of the Angular app that posts the code to the callback endpoint.
        'redirect_uri' => env('COLLABORATION_OAUTH_REDIRECT_URI', rtrim((string) env('FRONTEND_URL', 'https://localhost:4200'), '/').'/integrations/collaboration/oauth-callback'),
        'state_ttl_minutes' => 10,
    ],

    'slack' => [
        'api_base_url' => env('COLLABORATION_SLACK_API_BASE_URL', 'https://slack.com/api'),
        'authorize_url' => env('COLLABORATION_SLACK_AUTHORIZE_URL', 'https://slack.com/oauth/v2/authorize'),
        'openid_authorize_url' => env('COLLABORATION_SLACK_OPENID_AUTHORIZE_URL', 'https://slack.com/openid/connect/authorize'),
        'openid_token_url' => env('COLLABORATION_SLACK_OPENID_TOKEN_URL', 'https://slack.com/api/openid.connect.token'),
        'jwks_uri' => env('COLLABORATION_SLACK_JWKS_URI', 'https://slack.com/openid/connect/keys'),
        'client_id' => env('COLLABORATION_SLACK_CLIENT_ID'),
        'client_secret' => env('COLLABORATION_SLACK_CLIENT_SECRET'),
        'signing_secret' => env('COLLABORATION_SLACK_SIGNING_SECRET'),
        'bot_scopes' => ['chat:write', 'im:write', 'channels:read', 'groups:read', 'app_mentions:read', 'im:history', 'links:read', 'links:write', 'users:read', 'users:read.email'],
        'identity_scopes' => ['openid', 'email', 'profile'],
        // Seconds a signed request stays acceptable: the replay window of the Slack signing protocol.
        'replay_window_seconds' => 300,
    ],

    'teams' => [
        'login_base_url' => env('COLLABORATION_MICROSOFT_LOGIN_BASE_URL', 'https://login.microsoftonline.com'),
        'graph_base_url' => env('COLLABORATION_MICROSOFT_GRAPH_BASE_URL', 'https://graph.microsoft.com/v1.0'),
        'client_id' => env('COLLABORATION_MICROSOFT_CLIENT_ID'),
        'client_secret' => env('COLLABORATION_MICROSOFT_CLIENT_SECRET'),
        // Bot Framework: the audience of the inbound JWT is the application id; the metadata document lists the signing keys.
        'bot_app_id' => env('COLLABORATION_TEAMS_BOT_APP_ID', env('COLLABORATION_MICROSOFT_CLIENT_ID')),
        'bot_openid_metadata_url' => env('COLLABORATION_TEAMS_BOT_OPENID_METADATA_URL', 'https://login.botframework.com/v1/.well-known/openidconfiguration'),
        'bot_issuer' => env('COLLABORATION_TEAMS_BOT_ISSUER', 'https://api.botframework.com'),
        'bot_token_scope' => 'https://api.botframework.com/.default',
        'connect_scopes' => ['openid', 'profile', 'email', 'offline_access', 'User.Read', 'Calendars.ReadWrite'],
        'identity_scopes' => ['openid', 'profile', 'email', 'offline_access', 'User.Read', 'Calendars.ReadWrite'],
        // Seconds of clock skew tolerated on exp / nbf of the Bot Framework token.
        'jwt_leeway_seconds' => 300,
    ],

    'google' => [
        'authorize_url' => env('COLLABORATION_GOOGLE_AUTHORIZE_URL', 'https://accounts.google.com/o/oauth2/v2/auth'),
        'token_url' => env('COLLABORATION_GOOGLE_TOKEN_URL', 'https://oauth2.googleapis.com/token'),
        'jwks_uri' => env('COLLABORATION_GOOGLE_JWKS_URI', 'https://www.googleapis.com/oauth2/v3/certs'),
        'calendar_base_url' => env('COLLABORATION_GOOGLE_CALENDAR_BASE_URL', 'https://www.googleapis.com/calendar/v3'),
        'client_id' => env('COLLABORATION_GOOGLE_CLIENT_ID'),
        'client_secret' => env('COLLABORATION_GOOGLE_CLIENT_SECRET'),
        'scopes' => ['openid', 'email', 'profile', 'https://www.googleapis.com/auth/calendar'],
    ],

    'cards' => [
        // Hours an approval card stays actionable; the escalation of Mod 006 keeps running independently.
        'ttl_hours' => 72,
    ],

    'calendar' => [
        'days_back' => 7,
        'days_forward' => 120,
        'event_marker_key' => 'fatturafacile_event',
    ],

    // ERP records a pasted link previews in a chat: URL path segment => model, module of the permission matrix and the attributes shown.
    'unfurl' => [
        'entities' => [
            'invoices' => ['type' => 'invoice', 'class' => 'App\\Models\\Invoice', 'module' => 'invoicing', 'title' => ['invoice_number'], 'party' => ['contact.company_name', 'contact.name'], 'amount' => ['total_gross', 'total'], 'currency' => ['currency'], 'status' => ['payment_status', 'status']],
            'customers' => ['type' => 'customer', 'class' => 'App\\Models\\Contact', 'module' => 'crm', 'title' => ['company_name', 'name'], 'party' => ['email'], 'amount' => [], 'currency' => [], 'status' => ['type']],
            'tickets' => ['type' => 'ticket', 'class' => 'Modules\\ServiceManagement\\Models\\Ticket', 'module' => 'service', 'title' => ['ticket_number', 'subject', 'title'], 'party' => ['contact.company_name'], 'amount' => [], 'currency' => [], 'status' => ['status']],
            'projects' => ['type' => 'project', 'class' => 'Modules\\Projects\\Models\\Project', 'module' => 'projects', 'title' => ['project_code', 'code', 'name'], 'party' => ['name'], 'amount' => ['budget_amount', 'budget'], 'currency' => ['currency'], 'status' => ['status']],
            'purchase-orders' => ['type' => 'purchase_order', 'class' => 'Modules\\Procurement\\Models\\PurchaseOrder', 'module' => 'procurement', 'title' => ['order_number', 'number'], 'party' => ['supplier.name', 'supplier.company_name'], 'amount' => ['total_gross', 'total_amount', 'total'], 'currency' => ['currency'], 'status' => ['status']],
        ],
    ],
];
