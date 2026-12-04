<?php

declare(strict_types=1);

return [
    'errors' => [
        'purchase_order_blocked' => 'Die Bestellung kann nicht freigegeben oder versendet werden: Der Lieferant hat blockierende Compliance-Dokumente, die nicht gültig sind: :documents. Erneuern Sie die Dokumente oder beantragen Sie eine Notfallfreigabe.',
        'payment_blocked' => 'Die Zahlung kann nicht autorisiert oder exportiert werden: Der Lieferant hat blockierende Compliance-Dokumente, die nicht gültig sind: :documents. Erneuern Sie die Dokumente oder beantragen Sie eine Notfallfreigabe.',
        'payment_blocked_certificates' => 'Die Zahlung kann nicht autorisiert oder exportiert werden: Das Zertifikatsarchiv des Lieferanten erfüllt die Zahlungsanforderungen nicht: :documents. Erneuern Sie die Zertifikate oder beantragen Sie eine protokollierte Freigabe.',
        'override_reason_required' => 'Für eine Notfallfreigabe ist eine Begründung erforderlich.',
        'override_expiry_in_past' => 'Das Ablaufdatum der Freigabe muss in der Zukunft liegen.',
        'override_expiry_too_far' => 'Eine Freigabe darf höchstens :days Tage dauern.',
        'override_already_revoked' => 'Diese Freigabe wurde bereits widerrufen.',
        'invalid_code' => 'Der Code oder Link ist ungültig oder abgelaufen. Fordern Sie einen neuen Code an.',
        'invalid_second_factor' => 'Der Code des zweiten Faktors ist ungültig oder abgelaufen.',
        'account_suspended' => 'Dieses Konto ist gesperrt. Wenden Sie sich an Ihren Kunden.',
        'portal_credentials_required' => 'Ein Lieferanten-Token oder ein Bearer-Sitzungstoken ist erforderlich.',
        'portal_token_invalid' => 'Das Lieferanten-Token ist ungültig oder abgelaufen.',
        'portal_session_invalid' => 'Die Sitzung ist ungültig oder abgelaufen, oder das Konto ist gesperrt.',
        'portal_user_required' => 'Diese Aktion erfordert eine persönliche Anmeldung im Lieferantenportal.',
        'portal_user_admin_required' => 'Nur Eigentümer und Administratoren der Organisation können deren Benutzer verwalten.',
        'only_owner_manages_owners' => 'Nur ein Eigentümer kann einen Eigentümer einladen, ändern oder sperren.',
        'portal_user_exists' => 'Für diesen Lieferanten existiert bereits ein Benutzer mit dieser E-Mail-Adresse.',
        'portal_user_not_invited' => 'Dieser Benutzer hat sich bereits angemeldet: Es steht keine Einladung aus.',
        'portal_user_already_suspended' => 'Dieser Benutzer ist bereits gesperrt.',
        'portal_user_not_suspended' => 'Dieser Benutzer ist nicht gesperrt.',
        'cannot_suspend_yourself' => 'Sie können sich nicht selbst sperren.',
        'last_owner' => 'Die Organisation muss mindestens einen aktiven Eigentümer behalten.',
        'two_factor_already_enabled' => 'Der zweite Faktor ist bereits aktiviert.',
        'two_factor_not_enabled' => 'Der zweite Faktor ist nicht aktiviert.',
        'two_factor_code_not_by_email' => 'Der zweite Faktor dieses Benutzers ist eine Authenticator-App: Verwenden Sie deren Code.',
    ],
    'payment_reasons' => [
        'certification_missing' => 'Zertifikat fehlt',
        'certification_expired' => 'Zertifikat abgelaufen',
        'certification_rejected' => 'Zertifikat abgelehnt',
        'supplier_blacklisted' => 'Lieferant auf der Sperrliste',
        'supplier_suspended' => 'Lieferant gesperrt',
    ],
    'reasons' => [
        'missing' => 'fehlt',
        'rejected' => 'abgelehnt',
        'expired' => 'abgelaufen',
    ],
    'documents' => [
        'DURC' => 'DURC (Bescheinigung über die ordnungsgemässe Entrichtung der Sozialbeiträge)',
        'VISURA_CAMERALE' => 'Handelskammerauszug (Visura camerale)',
        'ANTIMAFIA' => 'Antimafia-Bescheinigung',
        'DVR_POS' => 'Gefährdungsbeurteilung (DVR) und Sicherheitsplan (POS)',
        'SOA' => 'SOA-Qualifikationsbescheinigung',
        'F24_RITENUTE_APPALTI' => 'F24-Zahlung der Quellensteuern bei Werkverträgen',
        'POLIZZA_RCT_RCO' => 'Haftpflichtpolice Dritte und Arbeitgeber (RCT/RCO)',
        'UID_EXTRACT' => 'UID-Registerauszug',
        'HANDELSREGISTER_EXTRACT' => 'Handelsregisterauszug',
        'SOCIAL_INSURANCE_CH' => 'Nachweis Sozialversicherungen (AHV/SUVA)',
        'BETREIBUNGSAUSZUG' => 'Betreibungsregisterauszug',
        'AVS_AI_IPG' => 'AHV/IV/EO-Bescheinigung (AVS/AI/IPG)',
        'SUVA_LAINF' => 'SUVA/UVG-Bescheinigung (Unfallversicherung, LAINF)',
        'LPP_PENSION' => 'BVG-Bescheinigung (berufliche Vorsorge, LPP)',
        'POSTING_DECLARATION' => 'Meldung entsandter Arbeitnehmer (EntsG/LDist)',
        'PROFESSIONAL_LIABILITY_CH' => 'Berufshaftpflichtversicherung',
        'INSURANCE_RC' => 'Haftpflichtversicherungsbestätigung',
        'ISO_9001' => 'ISO-9001-Zertifikat (Qualitätsmanagement)',
        'ISO_14001' => 'ISO-14001-Zertifikat (Umweltmanagement)',
        'ISO_45001' => 'ISO-45001-Zertifikat (Arbeits- und Gesundheitsschutz)',
    ],
    'mail' => [
        'login' => [
            'subject' => 'Ihr Anmeldecode für das Lieferantenportal',
            'body' => 'Guten Tag :name, verwenden Sie diesen Code, um sich im Lieferantenportal anzumelden. Er ist :minutes Minuten gültig und funktioniert nur einmal.',
        ],
        'invitation' => [
            'subject' => 'Sie wurden zum Lieferantenportal von :supplier eingeladen',
            'body' => 'Guten Tag :name, Sie wurden zum Lieferantenportal eingeladen. Verwenden Sie diesen Code für die erste Anmeldung. Er ist :minutes Minuten gültig und funktioniert nur einmal.',
        ],
        'second_factor' => [
            'subject' => 'Ihr Code für den zweiten Faktor im Lieferantenportal',
            'body' => 'Guten Tag :name, verwenden Sie diesen Code, um die Anmeldung abzuschliessen. Er ist :minutes Minuten gültig und funktioniert nur einmal.',
        ],
        'enable_two_factor' => [
            'subject' => 'Zweiten Faktor des Lieferantenportals bestätigen',
            'body' => 'Guten Tag :name, verwenden Sie diesen Code, um die Änderung Ihres zweiten Faktors zu bestätigen. Er ist :minutes Minuten gültig und funktioniert nur einmal.',
        ],
        'link_line' => 'Oder öffnen Sie diesen Link, um sich sofort anzumelden:',
        'ignore_line' => 'Wenn Sie diese E-Mail nicht angefordert haben, können Sie sie ignorieren.',
    ],
    'notification' => [
        'expiring' => [
            'subject' => 'Dokument läuft ab: :supplier',
            'body' => 'Das Dokument ":document" des Lieferanten :supplier läuft am :date ab (in :days Tagen).',
        ],
        'expiry_day' => [
            'subject' => 'Dokument läuft heute ab: :supplier',
            'body' => 'Das Dokument ":document" des Lieferanten :supplier läuft heute ab (:date).',
        ],
        'expired' => [
            'subject' => 'Dokument abgelaufen: :supplier',
            'body' => 'Das Dokument ":document" des Lieferanten :supplier ist am :date abgelaufen.',
        ],
        'blocking_line' => 'Dieses Dokument ist blockierend: Bestellungen und Zahlungen an den Lieferanten sind gestoppt, solange es nicht gültig ist.',
    ],
    'portal_notification' => [
        'expiring' => [
            'subject' => 'Ihr Dokument ":document" läuft bald ab',
            'body' => 'Das Dokument ":document" von :company läuft am :date ab (in :days Tagen).',
        ],
        'expiry_day' => [
            'subject' => 'Ihr Dokument ":document" läuft heute ab',
            'body' => 'Das Dokument ":document" von :company läuft heute ab (:date).',
        ],
        'expired' => [
            'subject' => 'Ihr Dokument ":document" ist abgelaufen',
            'body' => 'Das Dokument ":document" von :company ist am :date abgelaufen.',
        ],
        'blocking_line' => 'Solange dieses Dokument nicht gültig ist, kann Ihr Kunde Ihnen keine Bestellungen senden und Ihre Rechnungen nicht bezahlen.',
        'action_line' => 'Laden Sie das erneuerte Dokument im Lieferantenportal im Bereich Compliance-Dossier hoch.',
    ],
];
