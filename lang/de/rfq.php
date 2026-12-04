<?php

declare(strict_types=1);

return [
    'mail' => [
        'invitation_subject' => 'Offertanfrage :number — :title',
        'invitation_greeting' => 'Guten Tag :supplier,',
        'invitation_intro' => ':buyer lädt Sie ein, ein Angebot für die Offertanfrage :number (:title) abzugeben.',
        'invitation_deadline' => 'Angebotsfrist: :deadline (UTC).',
        'invitation_cta' => 'Angebotsportal öffnen',
        'invitation_outro' => 'Dieser sichere Link ist persönlich für Ihr Unternehmen bestimmt und läuft mit Ende der Angebotsfrist ab.',

        'deadline_extended_subject' => 'Fristverlängerung: Offertanfrage :number — :title',
        'deadline_extended_body' => 'Die Angebotsfrist für die Offertanfrage :number (:title) von :buyer wurde bis :deadline (UTC) verlängert.',

        'award_subject' => 'Zuschlagsmitteilung: Offertanfrage :number — :title',
        'award_greeting' => 'Herzlichen Glückwunsch :supplier,',
        'award_body_full' => ':buyer hat Ihnen den Gesamtzuschlag für die Offertanfrage :number (:title) erteilt.',
        'award_body_partial' => ':buyer hat Ihnen ausgewählte Positionen der Offertanfrage :number (:title) zugeschlagen.',
        'award_po_numbers' => 'Erstellte Bestellung(en): :orders',

        'regret_subject' => 'Ergebnismitteilung: Offertanfrage :number — :title',
        'regret_greeting' => 'Sehr geehrte Damen und Herren von :supplier,',
        'regret_body' => 'Vielen Dank für Ihr Angebot zur Offertanfrage :number (:title) von :buyer. Nach sorgfältiger Prüfung wurde der Auftrag an einen anderen Anbieter vergeben.',

        'cancelled_subject' => 'Stornierungsmitteilung: Offertanfrage :number — :title',
        'cancelled_body' => 'Bitte beachten Sie, dass die Offertanfrage :number (:title) von :buyer storniert wurde.',
        'cancelled_reason' => 'Grund: :reason',
    ],

    'errors' => [
        'status_not_awardable' => 'Eine Anfrage im Status :status kann nicht vergeben werden.',
        'sealed_until_deadline' => 'Die Angebote bleiben bis zum Ablauf der Einreichungsfrist versiegelt.',
        'bid_not_submitted' => 'Das gewählte Lieferantenangebot gehört nicht zu dieser Anfrage oder wurde nicht eingereicht.',
        'bid_without_quoted_lines' => 'Das Gewinnerangebot enthält keine bepreisten Positionen.',
        'split_requires_allocation' => 'Die geteilte Vergabe erfordert mindestens eine Positionszuteilung.',
        'duplicate_split_line' => 'Doppelte Anfrageposition :line in der geteilten Vergabe.',
        'line_not_in_rfq' => 'Die Anfrageposition :line gehört nicht zu dieser Anfrage.',
        'bid_line_not_submitted' => 'Die Angebotsposition :line gehört nicht zu einem eingereichten Angebot dieser Anfrage.',
        'bid_line_mismatch' => 'Die Angebotsposition entspricht nicht der angegebenen Anfrageposition.',
        'no_bid_line_award' => 'Eine als "Kein Angebot" markierte Position kann nicht vergeben werden.',
        'bid_expired' => 'Das gewählte Lieferantenangebot ist abgelaufen und kann nicht vergeben werden.',
        'status_not_cancellable' => 'Eine Anfrage im Status :status kann nicht storniert werden.',
        'no_open_requisition_lines' => 'Die gewählten Bedarfsanforderungen haben keine offenen, noch nicht angefragten Positionen mehr.',
        'lines_required' => 'Eine Preisanfrage benötigt mindestens eine Position.',
        'decline_rfq_closed' => 'Diese Anfrage kann nicht mehr abgelehnt werden.',
        'decline_invitation_closed' => 'Diese Einladung kann nicht mehr abgelehnt werden.',
        'status_cannot_extend' => 'Bei einer Anfrage im Status :status kann die Frist nicht verlängert werden.',
        'new_deadline_not_future' => 'Die neue Einreichungsfrist muss in der Zukunft liegen.',
        'new_deadline_not_later' => 'Die neue Einreichungsfrist muss nach der aktuellen Frist liegen.',
        'status_not_publishable' => 'Eine Anfrage im Status :status kann nicht veröffentlicht werden.',
        'publish_lines_required' => 'Vor der Veröffentlichung einer Anfrage ist mindestens eine Position erforderlich.',
        'publish_suppliers_required' => 'Vor der Veröffentlichung einer Anfrage muss mindestens ein qualifizierter Lieferant eingeladen werden.',
        'publish_deadline_future' => 'Die Einreichungsfrist muss in der Zukunft liegen.',
        'invited_supplier_missing' => 'Der Datensatz des eingeladenen Lieferanten fehlt.',
        'rfq_not_found' => 'Für die Einladung wurde keine Anfrage gefunden.',
        'not_open_for_bidding' => 'Diese Anfrage ist nicht mehr für Angebote geöffnet.',
        'submission_deadline_passed' => 'Die Einreichungsfrist für diese Anfrage ist abgelaufen.',
        'invitation_not_eligible' => 'Mit dieser Lieferanteneinladung können keine Angebote mehr eingereicht werden.',
        'bid_revert_forbidden' => 'Ein eingereichtes Angebot kann nicht auf Entwurf zurückgesetzt werden; reichen Sie stattdessen eine Überarbeitung ein.',
        'bid_line_foreign' => 'Die Angebotsposition :index verweist auf eine Position, die nicht zu dieser Anfrage gehört.',
        'bid_line_duplicate' => 'Doppelte Anfrageposition :line im Angebot.',
        'unit_price_required' => 'Für bepreiste Positionen ist ein gültiger, nicht negativer Einzelpreis erforderlich.',
        'bid_requires_quoted_line' => 'Zur Angebotsabgabe muss mindestens eine Position bepreist werden. Können Sie nicht anbieten, lehnen Sie die Anfrage ab.',
        'bidding_window_closed' => 'Das Angebotsfenster dieser Anfrage ist geschlossen.',
        'status_not_updatable' => 'Eine Anfrage im Status :status kann nicht geändert werden.',
        'suppliers_required' => 'Es muss mindestens ein qualifizierter Lieferant ausgewählt werden.',
        'requisition_not_found' => 'Die Bedarfsanforderung :id wurde in diesem Mandanten nicht gefunden.',
        'requisition_not_approved' => 'Die Bedarfsanforderung :number muss genehmigt sein, bevor eine Anfrage erstellt werden kann.',
        'requisition_line_exhausted' => 'Die Bedarfsposition :line hat keine noch nicht angefragte Restmenge.',
        'requisition_line_foreign' => 'Die Bedarfsposition :id gehört nicht zu den gewählten genehmigten Bedarfsanforderungen.',
        'source_line_not_found' => 'Die Quell-Bedarfsposition :id wurde nicht gefunden.',
        'quantity_exceeds_remaining' => 'Die angefragte Menge überschreitet die noch nicht angefragte Restmenge der Bedarfsposition \':line\'.',
    ],

    'evaluation_weights' => [
        'range' => 'Jede Bewertungsgewichtung muss zwischen 0 und 100 liegen.',
        'sum' => 'Die Bewertungsgewichtungen (Preis, Lieferzeit, Lieferantenbewertung, Zahlungsbedingungen) müssen zusammen 100 ergeben.',
    ],

    'notifications' => [
        'invitation_title' => 'Neue Preisanfrage :number',
        'invitation_body' => ':buyer hat Sie eingeladen, ein Angebot für :number (:title) abzugeben. Einreichungsfrist: :deadline (UTC).',
    ],
];
