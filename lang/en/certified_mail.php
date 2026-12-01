<?php

declare(strict_types=1);

$connection = [
    'connection_ok' => 'The connection works.',
    'connection_unreachable' => 'The mail server could not be reached.',
    'connection_refused' => 'The mail server refused the login or the command.',
    'connection_tls_failed' => 'The secure connection (TLS) could not be established.',
    'connection_closed' => 'The mail server closed the connection.',
    'connection_not_configured' => 'The mailbox is not configured completely.',
    'connection_host_not_public' => 'The server must be a public host name.',
    'connection_smtp_failed' => 'The outgoing mail server (SMTP) could not be reached or refused the login.',
];

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'account_saved' => 'The mailbox was saved.',
        'account_deleted' => 'The mailbox was removed.',
        'connection_tested' => 'The connection test finished.',
        'synced' => 'The mailbox was read.',
        'assigned' => 'The message was assigned.',
        'acknowledged' => 'You took charge of the message.',
        'linked' => 'The link was saved.',
        'triaged' => 'The status of the message was changed.',
        'reply_sent' => 'The certified reply was sent.',
        'preserved' => 'The envelope was handed over to the digital preservation.',
        'deadline_resolved' => 'The deadline was marked as resolved.',
        'template_saved' => 'The reply template was saved.',
        'template_deleted' => 'The reply template was removed.',
    ],
    'connection' => $connection,
    'errors' => $connection + [
        'account_not_found' => 'The mailbox does not exist.',
        'message_not_found' => 'The certified message does not exist.',
        'deadline_not_found' => 'The deadline does not exist.',
        'template_not_found' => 'The reply template does not exist.',
        'entity_not_found' => 'The record to link does not exist.',
        'entity_type_invalid' => 'The type of record is not valid.',
        'assignee_not_member' => 'The person is not a member of the company.',
        'triage_invalid' => 'The status cannot be set on an assigned message.',
        'already_preserved' => 'The envelope is already in the digital preservation.',
        'preservation_failed' => 'The envelope could not be handed over to the digital preservation.',
        'account_inactive' => 'The mailbox is not active.',
        'reply_no_recipient' => 'The reply has no recipient.',
        'send_failed' => 'The certified message could not be sent.',
        'file_not_found' => 'The file does not exist.',
        'template_system_readonly' => 'System templates cannot be changed.',
        'provider_unknown' => 'The type of certified channel is not valid.',
        'certificate_invalid' => 'The organization certificate is not a valid PEM certificate.',
        'ingest_failed' => 'A message could not be processed: it will be retried at the next read.',
    ],
    'task' => [
        'subject' => 'Peremptory deadline: :subject',
    ],
    'escalation' => [
        'subject' => 'Certified act not taken in charge: :subject',
        'body' => 'The certified act ":subject" has not been taken in charge (:hours hours). Next deadline: :due. Open it in the certified mail inbox and take charge of it.',
    ],
];
