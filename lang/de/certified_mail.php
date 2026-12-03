<?php

declare(strict_types=1);

$connection = [
    'connection_ok' => 'Die Verbindung funktioniert.',
    'connection_unreachable' => 'Der Mailserver ist nicht erreichbar.',
    'connection_refused' => 'Der Mailserver hat die Anmeldung oder den Befehl abgelehnt.',
    'connection_tls_failed' => 'Die sichere Verbindung (TLS) konnte nicht hergestellt werden.',
    'connection_closed' => 'Der Mailserver hat die Verbindung geschlossen.',
    'connection_not_configured' => 'Das Postfach ist nicht vollständig konfiguriert.',
    'connection_host_not_public' => 'Der Server muss ein öffentlicher Hostname sein.',
    'connection_smtp_failed' => 'Der Postausgangsserver (SMTP) ist nicht erreichbar oder hat die Anmeldung abgelehnt.',
];

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'account_saved' => 'Das Postfach wurde gespeichert.',
        'account_deleted' => 'Das Postfach wurde entfernt.',
        'connection_tested' => 'Der Verbindungstest ist abgeschlossen.',
        'synced' => 'Das Postfach wurde gelesen.',
        'assigned' => 'Die Nachricht wurde zugewiesen.',
        'acknowledged' => 'Sie haben die Nachricht übernommen.',
        'linked' => 'Die Verknüpfung wurde gespeichert.',
        'triaged' => 'Der Status der Nachricht wurde geändert.',
        'reply_sent' => 'Die zertifizierte Antwort wurde gesendet.',
        'preserved' => 'Der Umschlag wurde an die digitale Aufbewahrung übergeben.',
        'deadline_resolved' => 'Die Frist wurde als erledigt markiert.',
        'template_saved' => 'Die Antwortvorlage wurde gespeichert.',
        'template_deleted' => 'Die Antwortvorlage wurde entfernt.',
    ],
    'connection' => $connection,
    'errors' => $connection + [
        'account_not_found' => 'Das Postfach existiert nicht.',
        'message_not_found' => 'Die zertifizierte Nachricht existiert nicht.',
        'deadline_not_found' => 'Die Frist existiert nicht.',
        'template_not_found' => 'Die Antwortvorlage existiert nicht.',
        'entity_not_found' => 'Der zu verknüpfende Datensatz existiert nicht.',
        'entity_type_invalid' => 'Der Datensatztyp ist ungültig.',
        'assignee_not_member' => 'Die Person gehört nicht zum Unternehmen.',
        'triage_invalid' => 'Der Status kann bei einer zugewiesenen Nachricht nicht gesetzt werden.',
        'already_preserved' => 'Der Umschlag befindet sich bereits in der digitalen Aufbewahrung.',
        'preservation_failed' => 'Der Umschlag konnte nicht an die digitale Aufbewahrung übergeben werden.',
        'account_inactive' => 'Das Postfach ist nicht aktiv.',
        'reply_no_recipient' => 'Die Antwort hat keinen Empfänger.',
        'send_failed' => 'Die zertifizierte Nachricht konnte nicht gesendet werden.',
        'file_not_found' => 'Die Datei existiert nicht.',
        'template_system_readonly' => 'Systemvorlagen können nicht geändert werden.',
        'provider_unknown' => 'Der Typ des zertifizierten Kanals ist ungültig.',
        'certificate_invalid' => 'Das Organisationszertifikat ist kein gültiges PEM-Zertifikat.',
        'ingest_failed' => 'Eine Nachricht konnte nicht verarbeitet werden: Sie wird beim nächsten Lesen erneut versucht.',
    ],
    'task' => [
        'subject' => 'Verbindliche Frist: :subject',
    ],
    'escalation' => [
        'subject' => 'Zertifizierter Akt nicht übernommen: :subject',
        'body' => 'Der zertifizierte Akt ":subject" wurde nicht übernommen (:hours Stunden). Nächste Frist: :due. Öffnen Sie ihn im Posteingang für zertifizierte Post und übernehmen Sie ihn.',
    ],
];
