<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste erfolgreich abgerufen.',
        'loaded' => 'Daten erfolgreich abgerufen.',
        'determined' => 'Die steuerliche Behandlung wurde ermittelt.',
        'split_calculated' => 'Die Pro-rata-Aufteilung wurde berechnet.',
        'transaction_recorded' => 'Der grenzüberschreitende Umsatz wurde erfasst.',
        'interval_saved' => 'Das Satzintervall wurde gespeichert.',
        'interval_deleted' => 'Das Satzintervall wurde gelöscht.',
        'settings_saved' => 'Die grenzüberschreitenden Einstellungen wurden gespeichert.',
        'rates_stored' => 'Die Wechselkurse wurden gespeichert.',
        'return_compiled' => 'Die Meldung wurde erstellt.',
        'xml_exported' => 'Die XML-Datei wurde exportiert.',
        'return_submitted' => 'Die Meldung wurde als eingereicht markiert.',
    ],

    'errors' => [
        'invalid_amount' => 'Der Betrag ":value" ist ungültig.',
        'invalid_rate' => 'Der Satz ":value" ist ungültig.',
        'invalid_period' => 'Der Zeitraum vom :from bis :to ist ungültig.',
        'no_rule_matched' => 'Keine Regel der Entscheidungsmatrix passt zu diesem Umsatz (Verkäufer :seller, Bestimmung :ship_to, Käufer :buyer).',
        'no_strategy' => 'Keine Compliance-Strategie unterstützt einen Verkäufer in :seller.',
        'decision_matrix_empty' => 'Die Entscheidungsmatrix hat keine aktive Regel.',
        'vat_code_not_found' => 'Der MwSt-Code :code existiert nicht.',
        'rule_without_vat_code' => 'Die Regel :rule hat einen festen Satz, aber keinen MwSt-Code.',
        'no_vat_code_for_country' => 'Es gibt keinen MwSt-Code der Kategorie :category für :country.',
        'no_rate_for_date' => 'Am :date ist kein Satz gültig: Die Satzhistorie hat eine Lücke.',
        'exchange_rate_missing' => 'Für :currency liegt am :date oder in der Woche davor kein EZB-Kurs vor.',
        'not_cross_border' => 'Verkäufer und Bestimmungsland liegen beide in :country: Die Zeile ist keine grenzüberschreitende Lieferung.',
        'invalid_quarter' => 'Das Quartal ":quarter" ist ungültig (JJJJ-Q1 bis JJJJ-Q4 verwenden).',
        'return_locked' => 'Die Meldung von :quarter wurde bereits eingereicht und kann nicht erneut erstellt werden.',
        'return_not_found' => 'Die Meldung wurde nicht gefunden.',
        'return_not_ready' => 'Die Meldung von :quarter hat keine Zeilen zum Exportieren: Zuerst erstellen.',
        'return_not_exported' => 'Die Meldung von :quarter muss exportiert werden, bevor sie als eingereicht markiert wird.',
        'xml_not_exported' => 'Für die Meldung von :quarter gibt es keine exportierte XML-Datei.',
        'identification_number_missing' => 'Die MwSt-Identifikationsnummer des Unternehmens fehlt: In den grenzüberschreitenden Einstellungen erfassen.',
        'xsd_missing' => 'Die Schemadatei der OSS- / IOSS-Meldung fehlt.',
        'oss_xml_invalid' => 'Das XML entspricht nicht dem Schema (:count Fehler, erster: :first).',
        'interval_not_found' => 'Das Satzintervall wurde nicht gefunden.',
        'interval_overlap' => 'Das Intervall überschneidet sich mit dem bestehenden Intervall vom :from bis :to.',
        'global_reference_read_only' => 'Die globalen Referenzsätze sind schreibgeschützt: Die Kopie des Unternehmens ändern.',
    ],
];
