<?php

declare(strict_types=1);

return [
    /*
    |--------------------------------------------------------------------------
    | Certified mail gateway (Mod 306 / Issue #552)
    |--------------------------------------------------------------------------
    */

    // PEM bundle of the accredited PEC providers (AgID list) and of the recognized Swiss providers the signatures of the envelopes are checked against.
    // Without a bundle the system trust store is used; a signature that does not chain to a trusted authority is reported as `untrusted_ca`, never rejected.
    'trusted_ca_file' => env('CERTIFIED_MAIL_TRUSTED_CA_FILE'),

    // Private disk that keeps the preserved envelopes (.eml, postacert.eml, daticert.xml, .p7s) and the attachments.
    'disk' => env('CERTIFIED_MAIL_DISK', 'local'),

    // An act nobody took charge of within this time is escalated to the legal / administrative managers (critical acts are escalated at once).
    'escalation_after_hours' => (int) env('CERTIFIED_MAIL_ESCALATION_HOURS', 24),

    // Roles that receive the escalations, besides the users granted the `certified_mail.manage` permission.
    'escalation_roles' => ['owner', 'admin'],

    // Characters of text kept per attachment for the search and the analysis.
    'attachment_text_limit' => 200000,

    // Largest attachment the text extraction reads (bytes).
    'attachment_extract_max_bytes' => 15 * 1024 * 1024,

    // Largest message the gateway stores (bytes): larger ones are skipped and reported.
    'max_message_bytes' => 60 * 1024 * 1024,

    // Mailbox presets of the setup wizard: code => [provider_type, jurisdiction, imap host/port, smtp host/port].
    'presets' => [
        'aruba' => ['provider_type' => 'pec_it', 'jurisdiction' => 'IT', 'imap_host' => 'imaps.pec.aruba.it', 'imap_port' => 993, 'smtp_host' => 'smtps.pec.aruba.it', 'smtp_port' => 465],
        'legalmail' => ['provider_type' => 'pec_it', 'jurisdiction' => 'IT', 'imap_host' => 'mbox.cert.legalmail.it', 'imap_port' => 993, 'smtp_host' => 'sendm.cert.legalmail.it', 'smtp_port' => 465],
        'namirial' => ['provider_type' => 'pec_it', 'jurisdiction' => 'IT', 'imap_host' => 'imaps.sicurezzapostale.it', 'imap_port' => 993, 'smtp_host' => 'smtps.sicurezzapostale.it', 'smtp_port' => 465],
        'register' => ['provider_type' => 'pec_it', 'jurisdiction' => 'IT', 'imap_host' => 'imaps.pec.register.it', 'imap_port' => 993, 'smtp_host' => 'smtps.pec.register.it', 'smtp_port' => 465],
        'postecert' => ['provider_type' => 'pec_it', 'jurisdiction' => 'IT', 'imap_host' => 'imaps.postecert.it', 'imap_port' => 993, 'smtp_host' => 'relay.postecert.it', 'smtp_port' => 465],
        'custom' => ['provider_type' => 'pec_it', 'jurisdiction' => 'IT', 'imap_host' => null, 'imap_port' => 993, 'smtp_host' => null, 'smtp_port' => 465],
        'incamail' => ['provider_type' => 'incamail_ch', 'jurisdiction' => 'CH', 'imap_host' => null, 'imap_port' => 993, 'smtp_host' => null, 'smtp_port' => 465],
        'privasphere' => ['provider_type' => 'privasphere_ch', 'jurisdiction' => 'CH', 'imap_host' => null, 'imap_port' => 993, 'smtp_host' => null, 'smtp_port' => 465],
    ],
];
