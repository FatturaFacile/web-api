<?php

declare(strict_types=1);

$connection = [
    'connection_ok' => 'La connessione funziona.',
    'connection_unreachable' => 'Il server di posta non è raggiungibile.',
    'connection_refused' => 'Il server di posta ha rifiutato il login o il comando.',
    'connection_tls_failed' => 'Non è stato possibile stabilire la connessione sicura (TLS).',
    'connection_closed' => 'Il server di posta ha chiuso la connessione.',
    'connection_not_configured' => 'La casella non è configurata completamente.',
    'connection_host_not_public' => 'Il server deve essere un nome host pubblico.',
    'connection_smtp_failed' => 'Il server di posta in uscita (SMTP) non è raggiungibile o ha rifiutato il login.',
];

return [
    'messages' => [
        'listed' => 'Elenco recuperato correttamente.',
        'loaded' => 'Dati recuperati correttamente.',
        'account_saved' => 'La casella è stata salvata.',
        'account_deleted' => 'La casella è stata rimossa.',
        'connection_tested' => 'La prova di connessione è terminata.',
        'synced' => 'La casella è stata letta.',
        'assigned' => 'Il messaggio è stato assegnato.',
        'acknowledged' => 'Hai preso in carico il messaggio.',
        'linked' => 'Il collegamento è stato salvato.',
        'triaged' => 'Lo stato del messaggio è stato modificato.',
        'reply_sent' => 'La risposta certificata è stata inviata.',
        'preserved' => 'La busta è stata consegnata alla conservazione digitale.',
        'deadline_resolved' => 'La scadenza è stata segnata come risolta.',
        'template_saved' => 'Il modello di risposta è stato salvato.',
        'template_deleted' => 'Il modello di risposta è stato rimosso.',
    ],
    'connection' => $connection,
    'errors' => $connection + [
        'account_not_found' => 'La casella non esiste.',
        'message_not_found' => 'Il messaggio certificato non esiste.',
        'deadline_not_found' => 'La scadenza non esiste.',
        'template_not_found' => 'Il modello di risposta non esiste.',
        'entity_not_found' => 'Il record da collegare non esiste.',
        'entity_type_invalid' => 'Il tipo di record non è valido.',
        'assignee_not_member' => 'La persona non fa parte dell’azienda.',
        'triage_invalid' => 'Lo stato non può essere impostato su un messaggio assegnato.',
        'already_preserved' => 'La busta è già nella conservazione digitale.',
        'preservation_failed' => 'Non è stato possibile consegnare la busta alla conservazione digitale.',
        'account_inactive' => 'La casella non è attiva.',
        'reply_no_recipient' => 'La risposta non ha destinatari.',
        'send_failed' => 'Non è stato possibile inviare il messaggio certificato.',
        'file_not_found' => 'Il file non esiste.',
        'template_system_readonly' => 'I modelli di sistema non possono essere modificati.',
        'provider_unknown' => 'Il tipo di canale certificato non è valido.',
        'certificate_invalid' => 'Il certificato dell’organizzazione non è un certificato PEM valido.',
        'ingest_failed' => 'Un messaggio non ha potuto essere elaborato: sarà riprovato alla prossima lettura.',
    ],
    'task' => [
        'subject' => 'Termine perentorio: :subject',
    ],
    'escalation' => [
        'subject' => 'Atto certificato non preso in carico: :subject',
        'body' => 'L’atto certificato ":subject" non è stato preso in carico (:hours ore). Prossima scadenza: :due. Aprilo nella casella di posta certificata e prendilo in carico.',
    ],
];
