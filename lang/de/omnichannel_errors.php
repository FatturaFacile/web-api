<?php

declare(strict_types=1);

/**
 * Error messages of the omnichannel messaging API (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'compliance' => [
        'opted_out' => 'Diese Nummer hat sich von diesen Nachrichten abgemeldet (STOPP). Es kann nichts gesendet werden, bis eine neue Einwilligung erfasst ist.',
        'ch_not_mobile' => 'Nur Schweizer Mobilnummern (+41 75 bis 79) können SMS und WhatsApp-Nachrichten empfangen.',
        'ch_marketing_opt_in_required' => 'Marketing-Nachrichten in der Schweiz erfordern die vorgängige ausdrückliche Einwilligung der Empfängerin oder des Empfängers (UWG Art. 3 Abs. 1 Bst. o, nDSG).',
        'ch_no_relationship' => 'Für diese Nummer liegt weder eine Kundenbeziehung noch eine transaktionale Einwilligung vor.',
        'it_not_mobile' => 'Nur italienische Mobilnummern (+39 3xx) können SMS und WhatsApp-Nachrichten empfangen.',
        'it_marketing_opt_in_required' => 'Marketing-Nachrichten in Italien erfordern eine gesonderte Einwilligung (DSGVO, Codice Privacy Art. 130), getrennt von transaktionalen Nachrichten.',
        'it_no_relationship' => 'Für diese Nummer liegt weder eine Kundenbeziehung noch eine transaktionale Einwilligung vor.',
        'it_alias_spoofing_blocked' => 'Der alphanumerische Absender ist bei der AGCOM nicht registriert (Beschluss 42/13/CIR) und es ist kein zertifizierter numerischer Absender konfiguriert: Die SMS wurde blockiert.',
        'intl_marketing_opt_in_required' => 'Marketing-Nachrichten erfordern die ausdrückliche Einwilligung der Empfängerin oder des Empfängers.',
        'intl_no_relationship' => 'Für diese Nummer liegt weder eine Kundenbeziehung noch eine transaktionale Einwilligung vor.',
    ],
    'no_document_for_entity' => 'Zu diesem Datensatz gibt es kein PDF zum Anhängen.',
    'template_not_found' => 'Die Nachrichtenvorlage existiert nicht.',
    'template_not_approved' => 'Die Nachrichtenvorlage ist nicht freigegeben oder nicht aktiv.',
    'account_inactive' => 'Das Messaging-Konto fehlt oder ist inaktiv.',
    'account_channel_mismatch' => 'Das Konto verwendet nicht den Kanal der Vorlage.',
    'telegram_chat_unknown' => 'Dieser Kunde hat noch keinen Chat mit dem Telegram-Bot gestartet.',
    'recipient_phone_invalid' => 'Die Telefonnummer fehlt oder ist ungültig.',
    'payment_link_unavailable' => 'Für diesen Datensatz kann kein Zahlungslink erstellt werden.',
    'variables_missing' => 'Für einige Platzhalter der Vorlage fehlt ein Wert.',
    'whatsapp_window_closed' => 'Das 24-Stunden-Fenster von WhatsApp ist geschlossen: Es kann nur eine freigegebene Vorlage gesendet werden (Fenster von :hours Stunden).',
    'placeholders_not_sequential' => 'Platzhalter müssen {{1}}, {{2}}, {{3}} lückenlos aufeinander folgen.',
    'connection_ok' => 'Verbindung erfolgreich.',
    'connection_failed' => 'Verbindung fehlgeschlagen: :reason',
    'webhook' => [
        'unknown_account' => 'Unbekanntes Messaging-Konto.',
        'invalid_signature' => 'Ungültige Webhook-Signatur.',
        'invalid_verify_token' => 'Ungültiges Verifizierungstoken.',
    ],
];
