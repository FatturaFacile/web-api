<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Datensätze erfolgreich abgerufen.',
        'loaded' => 'Erfolgreich geladen.',
        'session_started' => 'Chat-Sitzung gestartet.',
        'message_sent' => 'Nachricht verarbeitet.',
        'handoff_requested' => 'Ein Mitarbeiter des Kundendienstes wurde angefordert.',
        'rated' => 'Vielen Dank für Ihr Feedback.',
        'payment_started' => 'Zahlungsseite geöffnet.',
        'handoff_claimed' => 'Übergabe übernommen.',
        'reply_sent' => 'Antwort an den Kunden gesendet.',
        'handoff_resolved' => 'Übergabe erledigt.',
        'channel_saved' => 'Chat-Kanal gespeichert.',
        'channel_deleted' => 'Chat-Kanal entfernt.',
        'document_saved' => 'Wissensdokument indexiert.',
        'document_deleted' => 'Wissensdokument entfernt.',
        'reindexed' => 'Wissensbasis neu indexiert.',
    ],

    'errors' => [
        'unauthenticated' => 'Melden Sie sich im Portal an, um den Assistenten zu nutzen.',
        'channel_unavailable' => 'Der Assistent ist auf diesem Kanal nicht verfügbar.',
        'session_closed' => 'Dieses Gespräch ist beendet. Starten Sie ein neues.',
        'handoff_resolved' => 'Diese Übergabe ist bereits erledigt.',
        'handoff_claimed' => 'Ein anderer Mitarbeiter hat diese Übergabe bereits übernommen.',
        'nothing_to_pay' => 'Auf dieser Rechnung ist nichts mehr zu zahlen.',
        'customer_only' => 'Diese Aktion ist nur für angemeldete Kunden verfügbar.',
        'rate_limited' => 'Sie senden Nachrichten zu schnell. Bitte warten Sie einen Moment.',
        'unknown_role' => 'Die Werkzeugmatrix darf nur die Rollen customer, supplier und guest nennen.',
        'default_locale_disabled' => 'Die Standardsprache muss zu den aktivierten Sprachen gehören.',
    ],

    'persona' => ['default_name' => 'Fatti'],

    'greeting' => [
        'customer' => 'Guten Tag, ich bin :name, Ihr Assistent. Ich kann Bestellungen und Sendungen, Rechnungen und Zahlungen, Lagerbestände und Preise prüfen, eine Support- oder Retourenanfrage eröffnen, einen Termin buchen oder aus unseren Handbüchern und FAQ antworten. Wie kann ich helfen?',
        'supplier' => 'Guten Tag, ich bin :name, Ihr Assistent. Ich kann Ihre Bestellungen und Lieferungen, Rechnungen und den Zahlungsstatus prüfen, eine Anfrage eröffnen, einen Termin buchen oder aus unserer Dokumentation antworten. Wie kann ich helfen?',
        'guest' => 'Guten Tag, ich bin :name, der virtuelle Assistent. Ich beantworte Fragen zu Produkten, Garantie und Dienstleistungen und prüfe Lagerbestand und Listenpreise. Für Bestellungen oder Rechnungen melden Sie sich bitte im Portal an.',
    ],

    'system_prompt' => 'Du bist :name, der Kundenassistent des Unternehmens. Ton: :tone. Der Benutzer ist ein :role. Antworte nur mit den Ergebnissen der Werkzeuge; erfinde nie Beträge, Rabatte, Lagermengen, Daten oder Status. Frage den Benutzer nie nach Kennungen und übergib einem Werkzeug nie Kennungen von Kunde, Lieferant oder Firma: Das System weiss, wer angemeldet ist. Wenn du nicht helfen kannst, biete die Übergabe an einen menschlichen Mitarbeiter an.',

    'reply' => [
        'login_required' => 'Um diese Informationen zu sehen, melden Sie sich bitte im Portal an. Als Besucher kann ich Fragen zu Produkten und Garantie beantworten sowie Lagerbestand und Listenpreise prüfen.',
        'not_understood' => 'Das habe ich nicht ganz verstanden. Sie können mich nach Bestellungen und Sendungen, Rechnungen, Lagerbestand und Preisen, Supportanfragen, Terminen oder Produktdokumentation fragen oder einen menschlichen Mitarbeiter verlangen.',
        'blocked' => 'Dabei kann ich nicht helfen. Fragen Sie mich nach Ihren Bestellungen, Rechnungen, Lagerbeständen, Terminen oder unserer Dokumentation.',
        'tool_failed' => 'Ich kann diese Information gerade nicht abrufen. Ich übergebe das Gespräch an einen Mitarbeiter des Kundendienstes.',
        'cannot_confirm' => 'Diese Zahl kann ich mit den vorhandenen Daten nicht bestätigen. Ein Kollege vom Kundendienst prüft sie für Sie.',
        'orders_none' => 'Ich habe keine Bestellung zu ":reference" auf Ihrem Konto gefunden.',
        'orders' => 'Ich habe :count Bestellung(en) gefunden. Die letzte ist :order, Status :status, Total :total, voraussichtliche Lieferung :eta.',
        'orders_tracking' => 'Bestellung :order ist :status, Total :total. Transporteur :carrier, Tracking-Code :tracking, voraussichtliche Lieferung :eta.',
        'stock_none' => 'Ich habe keinen aktiven Artikel zu ":sku" gefunden.',
        'stock' => ':name (:sku): :available Stück verfügbar, Preis :price.',
        'stock_out' => ':name (:sku) ist derzeit nicht auf Lager. Preis :price.',
        'stock_untracked' => ':name (:sku): Preis :price. Die Verfügbarkeit wird für diesen Artikel nicht geführt.',
        'invoices_none' => 'Ich habe keine Rechnung zu ":reference" auf Ihrem Konto gefunden.',
        'invoices' => 'Ich habe :count Rechnung(en) gefunden; offener Saldo der aufgeführten :balance. Erste: :invoice, fällig :due, Status :status.',
        'ticket_missing' => 'Um eine Anfrage zu eröffnen, brauche ich einen kurzen Betreff und eine Beschreibung des Problems.',
        'ticket_created' => 'Ich habe die Anfrage :ticket (:category) eröffnet. Unser Team meldet sich bei Ihnen.',
        'appointment_unavailable' => 'Für dieses Konto kann ich keine Termine buchen. Bitte wenden Sie sich an den Kundendienst.',
        'appointment_slots' => 'Freie Termine: :slots. Nennen Sie mir Tag und Uhrzeit, zum Beispiel 2026-12-03 10:00.',
        'appointment_taken' => 'Dieser Termin ist nicht mehr frei. Freie Termine: :slots.',
        'appointment_none' => 'Im buchbaren Zeitraum gibt es derzeit keine freien Termine.',
        'appointment_booked' => 'Termin :number für :when gebucht.',
        'docs_none' => 'Dazu habe ich in unserer Dokumentation nichts gefunden. Ich kann Sie an einen Mitarbeiter des Kundendienstes weiterleiten.',
        'docs_found' => 'Aus :source: :excerpt',
    ],

    'handoff' => [
        'queued' => 'Ich habe einen Mitarbeiter des Kundendienstes gebeten, sich zuzuschalten. Er antwortet Ihnen hier so schnell wie möglich; eine Zusammenfassung habe ich weitergegeben, Sie müssen nichts wiederholen.',
        'offline' => 'Der Kundendienst ist im Moment geschlossen. Ich habe Ihre Anfrage mit einer Zusammenfassung eingereiht; ein Mitarbeiter antwortet hier, sobald er wieder erreichbar ist.',
        'operator_joined' => 'Ein Mitarbeiter des Kundendienstes hat sich dem Gespräch angeschlossen.',
        'resolved' => 'Der Mitarbeiter hat dieses Gespräch beendet. Sie können jederzeit ein neues starten.',
        'ticket_title' => 'Chat-Übergabe an den Kundendienst (:reason)',
    ],

    'appointment' => [
        'default_title' => 'Über den Portal-Chat gebuchter Termin',
        'booked_by_bot' => 'Über den Portal-Assistenten gebucht.',
    ],

    'status' => [
        'confirmed' => 'bestätigt',
        'processing' => 'in bearbeitung',
        'shipped' => 'versendet',
        'delivered' => 'geliefert',
        'cancelled' => 'storniert',
        'completed' => 'abgeschlossen',
        'unpaid' => 'unbezahlt',
        'partial' => 'teilweise bezahlt',
        'paid' => 'bezahlt',
        'overdue' => 'überfällig',
    ],

    'lexicon' => [
        'stock_cues' => ['verfügbar', 'auf lager', 'stück', 'stk', 'einheiten'],
        'statuses' => [
            'confirmed' => ['bestätigt'],
            'processing' => ['in bearbeitung'],
            'shipped' => ['versendet', 'verschickt'],
            'delivered' => ['geliefert', 'zugestellt'],
            'cancelled' => ['storniert', 'annulliert'],
            'completed' => ['abgeschlossen'],
            'unpaid' => ['unbezahlt'],
            'partial' => ['teilweise bezahlt'],
            'paid' => ['bezahlt'],
            'overdue' => ['überfällig'],
        ],
    ],
];
