<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'record_saved' => 'Die Patientenakte wurde gespeichert.',
        'record_archived' => 'Die Patientenakte wurde archiviert.',
        'package_saved' => 'Das Behandlungspaket wurde gespeichert.',
        'package_cancelled' => 'Das Behandlungspaket wurde storniert.',
        'package_scheduled' => 'Der nächste Termin wurde geplant.',
        'reminder_sent' => 'Die Kontrolltermin-Erinnerung wurde gesendet.',
        'measurement_previewed' => 'Die Werte wurden berechnet.',
        'measurement_saved' => 'Der Besuch wurde erfasst.',
        'measurement_deleted' => 'Der Besuch wurde gelöscht.',
        'plan_saved' => 'Der Ernährungsplan wurde gespeichert.',
        'plan_published' => 'Der Ernährungsplan wurde in der Patienten-App veröffentlicht.',
        'plan_archived' => 'Der Ernährungsplan wurde archiviert.',
        'shopping_list_loaded' => 'Die Einkaufsliste wurde abgerufen.',
        'shopping_item_checked' => 'Die Einkaufsliste wurde aktualisiert.',
        'substitution_calculated' => 'Die äquivalente Menge wurde berechnet.',
        'diary_logged' => 'Die Mahlzeit wurde erfasst.',
        'diary_reviewed' => 'Der Tagebucheintrag wurde geprüft.',
        'profile_saved' => 'Das Abrechnungsprofil wurde gespeichert.',
        'billing_previewed' => 'Die Rechnungsvorschau wurde berechnet.',
        'invoice_created' => 'Die Gesundheitsrechnung wurde erstellt.',
        'transmission_recorded' => 'Das Ergebnis der Übermittlung an das Sistema TS wurde erfasst.',
    ],

    'errors' => [
        'record_not_found' => 'Die Patientenakte existiert nicht.',
        'record_archived' => 'Eine archivierte Patientenakte kann nicht geändert werden.',
        'package_not_found' => 'Das Behandlungspaket existiert nicht.',
        'package_closed' => 'Das Behandlungspaket ist nicht mehr aktiv.',
        'package_expired' => 'Das Behandlungspaket ist abgelaufen.',
        'package_exhausted' => 'Das Behandlungspaket hat keine Besuche mehr.',
        'package_other_patient' => 'Das Behandlungspaket gehört zu einem anderen Patienten.',
        'package_already_invoiced' => 'Das Behandlungspaket wurde bereits in Rechnung gestellt.',
        'measurement_not_found' => 'Der Besuch existiert nicht.',
        'plan_not_found' => 'Der Ernährungsplan existiert nicht.',
        'plan_archived' => 'Ein archivierter Ernährungsplan kann weder geändert noch veröffentlicht werden.',
        'plan_empty' => 'Der Ernährungsplan hat keine Lebensmittel zum Veröffentlichen.',
        'food_not_found' => 'Das Lebensmittel existiert nicht.',
        'substitution_impossible' => 'Das Lebensmittel :food kann das geplante auf dieser Grundlage nicht ersetzen.',
        'shopping_item_not_found' => 'Die Einkaufsliste enthält diesen Eintrag nicht.',
        'entry_not_found' => 'Der Tagebucheintrag existiert nicht.',
        'photo_not_found' => 'Das Foto existiert nicht.',
        'customer_required' => 'Verknüpfen Sie vor der Rechnungsstellung einen Kunden mit der Patientenakte.',
        'no_billable_lines' => 'Es gibt nichts zu verrechnen.',
        'tariff_code_unknown' => 'Der Code :code des Tarifs 590 ist unbekannt.',
        'swiss_profile_incomplete' => 'Für die Abrechnung nach Tarif 590 sind die ZSR- und GLN-Nummer erforderlich.',
        'document_not_found' => 'Das Abrechnungsdokument existiert nicht.',
        'document_has_no_xml' => 'Das Abrechnungsdokument hat keine XML-Nutzlast.',
        'transmission_not_applicable' => 'Für dieses Dokument kann keine Übermittlung an das Sistema TS erfasst werden.',
        'no_reminder_recipient' => 'Der Patient hat keine E-Mail-Adresse oder Telefonnummer für den Erinnerungskanal, oder der Kanal ist ausgeschaltet.',
        'macro_split_not_100' => 'Die Aufteilung der Makronährstoffe muss 100 Prozent ergeben.',
    ],

    'reminder' => [
        'subject' => 'Erinnerung: Ihr nächster Ernährungstermin',
        'body' => 'Guten Tag :name, wir erinnern Sie an Ihren nächsten Termin am :date. Antworten Sie auf diese Nachricht, wenn Sie den Termin verschieben müssen.',
    ],

    'tariff' => [
        'initial_consultation' => 'Erste Ernährungsberatung',
        'follow_up_consultation' => 'Ernährungsberatung zur Kontrolle',
        'bia_measurement' => 'Messung mittels bioelektrischer Impedanzanalyse',
        'diet_plan' => 'Erstellung des Ernährungsplans',
    ],

    'billing' => [
        'social_security_contribution' => 'Ergänzender Vorsorgebeitrag',
    ],
];
