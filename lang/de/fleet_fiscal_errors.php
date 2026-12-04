<?php

declare(strict_types=1);

return [
    'fiscal' => [
        'aci_tariff_missing' => 'Der ACI-Tarif pro km des Fahrzeugs fehlt: auf dem Fahrzeug oder in der ACI-Tariftabelle erfassen.',
        'co2_missing' => 'Die CO2-Emissionen des Fahrzeugs fehlen: sie werden für Zuteilungen vor 2025 benötigt.',
        'purchase_price_missing' => 'Der Kaufpreis des Fahrzeugs ohne MWST fehlt.',
    ],
    'expense' => [
        'duplicate_reference' => 'Die Referenz :reference ist bereits erfasst.',
        'amount_required' => 'Bruttobetrag oder Nettobetrag erfassen.',
        'amounts_mismatch' => 'Netto plus MWST muss dem Bruttobetrag entsprechen.',
        'amounts_negative' => 'Netto und MWST dürfen nicht negativ sein.',
        'invoice_missing' => 'Die Lieferantenrechnung existiert in diesem Unternehmen nicht.',
    ],
    'csv' => [
        'empty' => 'Die Datei ist leer.',
        'no_rows' => 'Die Datei enthält keine Datenzeilen.',
        'missing_column' => 'Die Spalte ":column" wurde nicht gefunden: einer Spalte der Datei zuordnen.',
        'unknown_column' => 'Die zugeordnete Spalte ":column" existiert in der Datei nicht.',
        'unknown_provider' => 'Unbekannter Anbieter ":provider".',
        'unreadable' => 'Die Datei kann nicht gelesen werden.',
        'row_date' => 'Ungültiges Datum ":value".',
        'row_plate' => 'Kein Fahrzeug mit dem Kennzeichen ":plate".',
        'row_product' => 'Das Produkt ":product" ist weder Kraftstoff noch Ladung.',
        'row_amount' => 'Der Betrag fehlt oder ist keine Zahl.',
    ],
    'fringe' => [
        'period_format' => 'Die Periode muss im Format JJJJ-MM angegeben werden.',
    ],
    'payroll' => [
        'no_benefit' => 'Kein steuerbarer Vorteil nach dem Mitarbeiterbeitrag.',
        'no_employee' => 'Die Zuteilung hat keinen Mitarbeiter: der Vorteil kann nicht in die Lohnabrechnung.',
    ],
    'assign' => [
        'employee_required' => 'Ein Fahrzeug zur gemischten Nutzung muss einem Mitarbeiter zugeteilt werden.',
        'withholding_negative' => 'Der Mitarbeiterbeitrag darf nicht negativ sein.',
        'effective_before_start' => 'Das Wirksamkeitsdatum muss nach dem Beginn der laufenden Zuteilung (:date) liegen.',
    ],
    'pool' => [
        'not_pool' => 'Nur ein Poolfahrzeug kann gebucht werden.',
        'end_before_start' => 'Das Ende muss nach dem Beginn liegen.',
        'overlap' => 'Das Fahrzeug ist bereits von :from bis :to gebucht.',
        'cannot_start' => 'Eine Buchung im Status :status kann nicht gestartet werden.',
        'cannot_complete' => 'Eine Buchung im Status :status kann nicht abgeschlossen werden.',
        'cannot_cancel' => 'Eine Buchung im Status :status kann nicht storniert werden.',
        'start_odometer_required' => 'Kilometerstand beim Start erfassen: die Buchung wurde nie gestartet.',
        'end_odometer_low' => 'Der Kilometerstand bei der Rückgabe darf nicht unter dem beim Start (:start km) liegen.',
    ],
];
