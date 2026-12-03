<?php

declare(strict_types=1);

return [
    'errors' => [
        'order_status_not_allowed' => 'Für eine Bestellung im Status :status können keine Änderungen vorgeschlagen werden.',
        'order_not_receivable' => 'Für eine Bestellung im Status :status kann keine Lieferavis erstellt werden.',
        'order_already_confirmed' => 'Diese Bestellung ist bereits bestätigt.',
        'order_not_confirmable' => 'Eine Bestellung im Status :status kann nicht bestätigt werden.',
        'confirm_blocked_by_proposal' => 'Die Bestellung kann nicht unverändert bestätigt werden, solange ein Änderungsvorschlag auf eine Entscheidung wartet.',
        'proposal_already_open' => 'Ein Änderungsvorschlag zu dieser Bestellung wartet bereits auf eine Entscheidung.',
        'proposal_no_changes' => 'Der Vorschlag ändert weder Menge noch Preis noch Datum.',
        'proposal_line_not_in_order' => 'Position :line gehört nicht zu dieser Bestellung.',
        'proposal_line_duplicate' => 'Position :line kommt im Vorschlag mehrfach vor.',
        'proposal_invalid_quantity' => 'Position :line: Die vorgeschlagene Menge muss grösser als null sein.',
        'proposal_quantity_below_received' => 'Position :line: Die Menge darf nicht kleiner sein als die bereits erhaltene (:received).',
        'proposal_date_in_past' => 'Position :line: Das vorgeschlagene Lieferdatum liegt in der Vergangenheit.',
        'proposal_not_pending' => 'Der Vorschlag wartet nicht mehr auf eine Entscheidung (Status :status).',
        'proposal_stale' => 'Die Bestellpositionen haben sich nach dem Versand des Vorschlags geändert: Lehnen Sie ihn ab und bitten Sie den Lieferanten um einen neuen.',
        'contract_exceeded' => 'Die Änderung überschreitet den verbleibenden Betrag der Rahmenvereinbarung.',
        'asn_not_editable' => 'Nur ein Lieferavis im Entwurf kann bearbeitet werden (Status :status).',
        'asn_not_cancellable' => 'Ein Lieferavis im Status :status kann nicht mehr storniert werden.',
        'asn_not_submittable' => 'Nur ein Lieferavis im Entwurf kann gesendet werden (Status :status).',
        'asn_no_lines' => 'Das Lieferavis hat keine Positionen.',
        'asn_line_not_in_order' => 'Position :line gehört nicht zur Bestellung des Lieferavis.',
        'asn_invalid_quantity' => 'Position :line: Die Menge muss grösser als null sein.',
        'asn_quantity_exceeds_open' => 'Bestellposition :line: Die versendete Menge :quantity übersteigt die noch offene Menge (:allowed).',
        'asn_lot_required' => 'Position :line: Der Artikel wird chargenweise geführt, die Chargennummer des Lieferanten ist erforderlich.',
        'asn_expiry_required' => 'Position :line: Der Artikel hat ein Verfallsdatum, das Ablaufdatum der Charge ist erforderlich.',
        'asn_expiry_before_production' => 'Position :line: Das Ablaufdatum liegt vor dem Produktionsdatum.',
        'asn_expiry_in_past' => 'Position :line: Das Ablaufdatum der Charge liegt in der Vergangenheit.',
        'asn_ddt_duplicate' => 'Der Lieferschein :ddt wurde bereits für ein anderes Lieferavis dieses Lieferanten verwendet.',
        'asn_sscc_invalid' => 'Der SSCC :sscc ist ungültig: Er muss aus 18 Ziffern mit korrekter GS1-Prüfziffer bestehen.',
        'asn_sscc_duplicate' => 'Der SSCC :sscc wird bereits verwendet.',
        'asn_unit_line_unknown' => 'Die Logistikeinheit :sscc verweist auf Position :line, die nicht existiert.',
        'asn_unit_quantity_exceeds_line' => 'Position :line: Die in Logistikeinheiten verpackte Menge übersteigt die versendete Menge.',
        'asn_not_receivable' => 'Ein Lieferavis im Status :status kann nicht empfangen werden.',
        'asn_receipt_not_matching' => 'Der Wareneingang passt nicht zu diesem Lieferavis.',
        'asn_not_found' => 'Kein Lieferavis passt zu diesem Code.',
        'asn_sscc_not_on_notice' => 'Der SSCC :sscc gehört nicht zu diesem Lieferavis.',
        'attachment_not_on_order' => 'Die Datei ist dieser Bestellung nicht angehängt.',
        'attachment_line_not_in_order' => 'Die Bestellposition gehört nicht zu dieser Bestellung.',
        'attachment_file_missing' => 'Die Datei ist nicht mehr verfügbar.',
    ],

    'validation' => [
        'quantity_positive' => 'Die Menge muss grösser als null sein.',
        'quantity_decimals' => 'Die Menge darf höchstens 4 Dezimalstellen haben.',
        'price_not_negative' => 'Der Preis darf nicht negativ sein.',
        'price_decimals' => 'Der Preis darf höchstens 4 Dezimalstellen haben.',
        'date_not_past' => 'Das Datum darf nicht in der Vergangenheit liegen.',
        'date_format' => 'Verwenden Sie das Format JJJJ-MM-TT.',
        'lines_required' => 'Fügen Sie mindestens eine Position hinzu.',
        'reason_required' => 'Geben Sie einen Grund für die Ablehnung an.',
        'arrival_after_ship' => 'Die voraussichtliche Ankunft darf nicht vor dem Versanddatum liegen.',
        'file_not_allowed' => 'Der Dateityp ist nicht erlaubt oder die Datei ist grösser als 20 MB.',
    ],

    'notification' => [
        'proposal_submitted' => [
            'subject' => 'Änderungsvorschlag zur Bestellung :order',
            'body' => ':supplier schlägt Änderungen an :lines Position(en) der Bestellung :order vor. Prüfen und entscheiden Sie im Lieferantenportal.',
        ],
        'proposal_decided' => [
            'approved' => [
                'subject' => 'Änderung zur Bestellung :order genehmigt',
                'body' => 'Ihr Änderungsvorschlag zur Bestellung :order wurde genehmigt und die Bestellung wurde angepasst.',
            ],
            'rejected' => [
                'subject' => 'Änderung zur Bestellung :order abgelehnt',
                'body' => 'Ihr Änderungsvorschlag zur Bestellung :order wurde abgelehnt. Die Bestellung bleibt unverändert.',
            ],
            'reason' => 'Grund: :reason',
        ],
        'asn_submitted' => [
            'subject' => 'Lieferavis :asn zur Bestellung :order',
            'body' => ':supplier hat eine Lieferung zur Bestellung :order angekündigt (Lieferavis :asn, Lieferschein :ddt, voraussichtliche Ankunft :date).',
        ],
    ],
];
