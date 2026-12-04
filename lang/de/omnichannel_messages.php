<?php

declare(strict_types=1);

/**
 * Confirmations and system audit lines of the omnichannel messaging API (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'account_created' => 'Messaging-Konto verbunden.',
    'account_updated' => 'Messaging-Konto aktualisiert.',
    'account_deleted' => 'Messaging-Konto entfernt.',
    'template_created' => 'Nachrichtenvorlage erstellt.',
    'template_updated' => 'Nachrichtenvorlage aktualisiert.',
    'template_deleted' => 'Nachrichtenvorlage gelöscht.',
    'reply_queued' => 'Antwort zur Zustellung eingereiht.',
    'thread_assigned' => 'Konversation zugewiesen.',
    'thread_status_changed' => 'Konversationsstatus geändert.',
    'message_queued' => 'Nachricht zur Zustellung eingereiht.',
    'consent_recorded' => 'Einwilligung erfasst.',
    'consent_opted_out' => 'Abmeldung erfasst.',
    'payment_link_reply' => 'Sie können die Rechnung :number hier bezahlen: :link',
    'system' => [
        'appointment_confirmed' => 'Der Kunde hat den Termin :entity bestätigt.',
        'appointment_already_cancelled' => 'Der Kunde wollte den Termin :entity bestätigen, der bereits storniert ist.',
        'appointment_reschedule_requested' => 'Der Kunde bittet um Verschiebung des Termins :entity.',
        'reschedule_note' => 'Verschiebung vom Kunden am :date angefragt (Messaging).',
        'order_confirmed' => 'Der Kunde hat die Bestellung :entity bestätigt.',
        'order_already_processed' => 'Der Kunde hat die Bestellung :entity bestätigt, die bereits bearbeitet wurde.',
        'payment_link_sent' => 'Zahlungslink für :entity gesendet.',
        'payment_link_unavailable' => 'Der Kunde möchte :entity bezahlen, aber es ist kein Zahlungslink verfügbar.',
        'no_linked_entity' => 'Der Kunde hat :button gedrückt, aber die Konversation hat keinen passenden Datensatz.',
        'button_pressed' => 'Der Kunde hat die Schaltfläche :button gedrückt.',
        'opted_out' => 'Der Kunde hat sich mit dem Stichwort :keyword abgemeldet. Auf diesem Kanal werden keine weiteren Nachrichten gesendet.',
    ],
];
