<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | Conversational portal AI bot (Mod 307 / Issue #553)
    |--------------------------------------------------------------------------
    */

    // Chat completion driver: `mock` (deterministic, offline, used by CI and development) or `gateway` (the Enterprise AI gateway of the tenant).
    'driver' => env('PORTAL_CHATBOT_DRIVER', 'mock'),

    // Locales the bot speaks. The Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
    'locales' => ['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'],

    // Largest user message (characters) and number of tool rounds the bot may chain in one turn.
    'max_message_length' => 4000,
    'max_tool_rounds' => 3,

    // Messages a session may send per minute when the channel configuration does not set its own limit.
    'default_rate_limit_per_minute' => 20,

    // Handoff defaults: sentiment from -1 to +1 under which the conversation goes to an operator, fallback turns in a row, and the SLA of the queue by priority (minutes).
    'handoff' => [
        'sentiment_threshold' => -0.4,
        'max_fallback_turns' => 3,
        'max_blocked_inputs' => 2,
        'queue' => 'customer_care',
        'sla_minutes' => ['urgent' => 15, 'high' => 60, 'normal' => 240, 'low' => 1440],
        'human_request_keywords' => [
            'it' => ['operatore', 'persona reale', 'parlare con un umano', 'assistente umano', 'un essere umano', 'parlare con qualcuno'],
            'de' => ['mitarbeiter', 'echten menschen', 'mit einem menschen', 'echte person', 'menschlichen'],
            'fr' => ['un opérateur', 'un humain', 'une vraie personne', 'conseiller humain', 'parler à quelqu'],
            'en' => ['human', 'real person', 'live agent', 'operator', 'speak to someone', 'talk to someone'],
        ],
    ],

    // Tools every party role may call. A channel configuration can only narrow this matrix, never widen it.
    'tool_matrix' => [
        'customer' => ['get_order_and_shipment_status', 'check_item_stock_and_pricing', 'get_account_statement_and_invoices', 'create_support_or_rma_ticket', 'book_service_or_sales_appointment', 'search_technical_docs_and_faqs'],
        'supplier' => ['get_order_and_shipment_status', 'get_account_statement_and_invoices', 'create_support_or_rma_ticket', 'book_service_or_sales_appointment', 'search_technical_docs_and_faqs'],
        'guest' => ['check_item_stock_and_pricing', 'search_technical_docs_and_faqs'],
    ],

    // Arguments that decide whose data a tool reads. The model may never choose them: they are stripped and the attempt is audited as `denied_injection`.
    'scope_arguments' => ['tenant_id', 'account_id', 'customer_id', 'supplier_id', 'contact_id', 'party_id', 'party_role', 'user_id', 'company_id', 'role', 'organization_id'],

    // Service appointments: slots offered to the customer.
    'appointments' => ['slot_minutes' => 60, 'days_ahead' => 14, 'day_start' => '09:00', 'day_end' => '17:00', 'working_days' => [1, 2, 3, 4, 5], 'max_slots' => 6],

    // Signed download links of the cards live this long (minutes).
    'signed_url_minutes' => 15,

    // Knowledge base retrieval.
    'knowledge' => ['max_passages' => 4, 'chunk_characters' => 900, 'min_score' => 0.15],

    // Operator replies relayed to the external channels.
    'channels' => [
        'telegram' => ['api_base' => 'https://api.telegram.org'],
        'whatsapp' => ['api_base' => 'https://graph.facebook.com/v21.0'],
    ],
];
