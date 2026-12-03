<?php

declare(strict_types=1);

/**
 * Error messages of the omnichannel messaging API (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'compliance' => [
        'opted_out' => 'Questo numero ha revocato il consenso a questi messaggi (STOP). Non si può inviare nulla finché non viene registrato un nuovo consenso.',
        'ch_not_mobile' => 'Solo i cellulari svizzeri (+41 75–79) possono ricevere SMS e messaggi WhatsApp.',
        'ch_marketing_opt_in_required' => 'In Svizzera i messaggi di marketing richiedono il consenso esplicito e preventivo del destinatario (LCSl art. 3 cpv. 1 lett. o, nLPD).',
        'ch_no_relationship' => 'Per questo numero non risulta alcun rapporto con il cliente né un consenso transazionale.',
        'it_not_mobile' => 'Solo i cellulari italiani (+39 3xx) possono ricevere SMS e messaggi WhatsApp.',
        'it_marketing_opt_in_required' => 'In Italia i messaggi di marketing richiedono un consenso specifico (GDPR, Codice Privacy art. 130), distinto da quello per i messaggi transazionali.',
        'it_no_relationship' => 'Per questo numero non risulta alcun rapporto con il cliente né un consenso transazionale.',
        'it_alias_spoofing_blocked' => 'Il mittente alfanumerico non è registrato presso AGCOM (Delibera 42/13/CIR) e non è configurato un mittente numerico certificato: l\'SMS è stato bloccato.',
        'intl_marketing_opt_in_required' => 'I messaggi di marketing richiedono il consenso esplicito del destinatario.',
        'intl_no_relationship' => 'Per questo numero non risulta alcun rapporto con il cliente né un consenso transazionale.',
    ],
    'no_document_for_entity' => 'Questo documento non ha un PDF da allegare.',
    'template_not_found' => 'Il modello di messaggio non esiste.',
    'template_not_approved' => 'Il modello di messaggio non è approvato o non è attivo.',
    'account_inactive' => 'L\'account di messaggistica manca o non è attivo.',
    'account_channel_mismatch' => 'L\'account non usa il canale del modello.',
    'telegram_chat_unknown' => 'Questo cliente non ha ancora avviato una chat con il bot Telegram.',
    'recipient_phone_invalid' => 'Il numero di telefono manca o non è valido.',
    'payment_link_unavailable' => 'Non è possibile creare un link di pagamento per questo documento.',
    'variables_missing' => 'Alcuni segnaposto del modello non hanno un valore.',
    'whatsapp_window_closed' => 'La finestra WhatsApp di 24 ore è chiusa: si può inviare solo un modello approvato (finestra di :hours ore).',
    'placeholders_not_sequential' => 'I segnaposto devono essere {{1}}, {{2}}, {{3}} senza salti.',
    'connection_ok' => 'Connessione riuscita.',
    'connection_failed' => 'Connessione non riuscita: :reason',
    'webhook' => [
        'unknown_account' => 'Account di messaggistica sconosciuto.',
        'invalid_signature' => 'Firma del webhook non valida.',
        'invalid_verify_token' => 'Token di verifica non valido.',
    ],
];
