<?php

declare(strict_types=1);

/**
 * Error messages of the omnichannel messaging API (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'compliance' => [
        'opted_out' => 'This number opted out of these messages (STOP). Nothing can be sent until a new opt-in is recorded.',
        'ch_not_mobile' => 'Only Swiss mobile numbers (+41 75 to 79) can receive SMS and WhatsApp messages.',
        'ch_marketing_opt_in_required' => 'Marketing messages in Switzerland need the prior explicit consent of the recipient (UCA art. 3 para. 1 let. o, nLPD).',
        'ch_no_relationship' => 'No customer relationship or transactional opt-in is on file for this number.',
        'it_not_mobile' => 'Only Italian mobile numbers (+39 3xx) can receive SMS and WhatsApp messages.',
        'it_marketing_opt_in_required' => 'Marketing messages in Italy need a specific consent (GDPR, Codice Privacy art. 130), separate from transactional messages.',
        'it_no_relationship' => 'No customer relationship or transactional opt-in is on file for this number.',
        'it_alias_spoofing_blocked' => 'The alphanumeric sender is not registered at AGCOM (Delibera 42/13/CIR) and no certified numeric sender is configured: the SMS was blocked.',
        'intl_marketing_opt_in_required' => 'Marketing messages need the explicit consent of the recipient.',
        'intl_no_relationship' => 'No customer relationship or transactional opt-in is on file for this number.',
    ],
    'no_document_for_entity' => 'This record has no PDF to attach.',
    'template_not_found' => 'The message template does not exist.',
    'template_not_approved' => 'The message template is not approved or not active.',
    'account_inactive' => 'The messaging account is missing or inactive.',
    'account_channel_mismatch' => 'The account does not use the channel of the template.',
    'telegram_chat_unknown' => 'This customer has not started a chat with the Telegram bot yet.',
    'recipient_phone_invalid' => 'The phone number is missing or not valid.',
    'payment_link_unavailable' => 'No payment link can be created for this record.',
    'variables_missing' => 'Some placeholders of the template have no value.',
    'whatsapp_window_closed' => 'The 24 hour WhatsApp window is closed: only an approved template can be sent (window of :hours hours).',
    'placeholders_not_sequential' => 'Placeholders must run {{1}}, {{2}}, {{3}} without gaps.',
    'connection_ok' => 'Connection successful.',
    'connection_failed' => 'Connection failed: :reason',
    'webhook' => [
        'unknown_account' => 'Unknown messaging account.',
        'invalid_signature' => 'Invalid webhook signature.',
        'invalid_verify_token' => 'Invalid verify token.',
    ],
];
