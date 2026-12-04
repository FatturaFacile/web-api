<?php

declare(strict_types=1);

return [
    'errors' => [
        'purchase_order_blocked' => 'The purchase order cannot be approved or issued: the supplier has blocking compliance documents that are not valid: :documents. Renew the documents or request an emergency override.',
        'payment_blocked' => 'The payment cannot be authorized or exported: the supplier has blocking compliance documents that are not valid: :documents. Renew the documents or request an emergency override.',
        'payment_blocked_certificates' => 'The payment cannot be authorized or exported: the certificate vault of the supplier does not meet the payment requirements: :documents. Renew the certificates or request an audited override.',
        'override_reason_required' => 'A reason is required to grant an emergency override.',
        'override_expiry_in_past' => 'The expiry of the override must be in the future.',
        'override_expiry_too_far' => 'An override cannot last more than :days days.',
        'override_already_revoked' => 'This override has already been revoked.',
        'invalid_code' => 'The code or link is not valid or has expired. Request a new code.',
        'invalid_second_factor' => 'The second factor code is not valid or has expired.',
        'account_suspended' => 'This account is suspended. Contact your customer.',
        'portal_credentials_required' => 'A supplier token or a bearer session token is required.',
        'portal_token_invalid' => 'The supplier token is not valid or has expired.',
        'portal_session_invalid' => 'The session is not valid, has expired or the account is suspended.',
        'portal_user_required' => 'This action needs a personal login of the supplier portal.',
        'portal_user_admin_required' => 'Only owners and administrators of the organisation can manage its users.',
        'only_owner_manages_owners' => 'Only an owner can invite, change or suspend an owner.',
        'portal_user_exists' => 'A user with this email already exists for this supplier.',
        'portal_user_not_invited' => 'This user has already logged in: no invitation is pending.',
        'portal_user_already_suspended' => 'This user is already suspended.',
        'portal_user_not_suspended' => 'This user is not suspended.',
        'cannot_suspend_yourself' => 'You cannot suspend yourself.',
        'last_owner' => 'The organisation must keep at least one active owner.',
        'two_factor_already_enabled' => 'The second factor is already enabled.',
        'two_factor_not_enabled' => 'The second factor is not enabled.',
        'two_factor_code_not_by_email' => 'The second factor of this user is an authenticator app: use its code.',
    ],
    'payment_reasons' => [
        'certification_missing' => 'certificate missing',
        'certification_expired' => 'certificate expired',
        'certification_rejected' => 'certificate rejected',
        'supplier_blacklisted' => 'supplier blacklisted',
        'supplier_suspended' => 'supplier suspended',
    ],
    'reasons' => [
        'missing' => 'missing',
        'rejected' => 'rejected',
        'expired' => 'expired',
    ],
    'documents' => [
        'DURC' => 'DURC (certificate of regular social security contributions)',
        'VISURA_CAMERALE' => 'Chamber of commerce extract (visura camerale)',
        'ANTIMAFIA' => 'Anti-mafia certificate',
        'DVR_POS' => 'Risk assessment (DVR) and operational safety plan (POS)',
        'SOA' => 'SOA qualification attestation',
        'F24_RITENUTE_APPALTI' => 'F24 payment of withholding taxes on contract work',
        'POLIZZA_RCT_RCO' => 'Third party and employer liability policy (RCT/RCO)',
        'UID_EXTRACT' => 'UID register extract',
        'HANDELSREGISTER_EXTRACT' => 'Commercial register extract',
        'SOCIAL_INSURANCE_CH' => 'Social insurance compliance (AVS/SUVA)',
        'BETREIBUNGSAUSZUG' => 'Debt enforcement register extract (Betreibungsauszug)',
        'AVS_AI_IPG' => 'AVS/AI/IPG contribution certificate',
        'SUVA_LAINF' => 'SUVA / LAINF accident insurance certificate',
        'LPP_PENSION' => 'LPP occupational pension certificate',
        'POSTING_DECLARATION' => 'Posted workers declaration (LDist/EntsG)',
        'PROFESSIONAL_LIABILITY_CH' => 'Professional liability insurance',
        'INSURANCE_RC' => 'Liability insurance certificate',
        'ISO_9001' => 'ISO 9001 quality management certificate',
        'ISO_14001' => 'ISO 14001 environmental management certificate',
        'ISO_45001' => 'ISO 45001 occupational health and safety certificate',
    ],
    'mail' => [
        'login' => [
            'subject' => 'Your login code for the supplier portal',
            'body' => 'Hello :name, use this code to log in to the supplier portal. It is valid for :minutes minutes and works once.',
        ],
        'invitation' => [
            'subject' => 'You are invited to the supplier portal of :supplier',
            'body' => 'Hello :name, you have been invited to the supplier portal. Use this code to log in for the first time. It is valid for :minutes minutes and works once.',
        ],
        'second_factor' => [
            'subject' => 'Your second factor code for the supplier portal',
            'body' => 'Hello :name, use this code to complete your login. It is valid for :minutes minutes and works once.',
        ],
        'enable_two_factor' => [
            'subject' => 'Confirm the second factor of the supplier portal',
            'body' => 'Hello :name, use this code to confirm a change of your second factor. It is valid for :minutes minutes and works once.',
        ],
        'link_line' => 'Or open this link to log in at once:',
        'ignore_line' => 'If you did not ask for this email, you can ignore it.',
    ],
    'notification' => [
        'expiring' => [
            'subject' => 'Document expiring: :supplier',
            'body' => 'The document ":document" of supplier :supplier expires on :date (in :days days).',
        ],
        'expiry_day' => [
            'subject' => 'Document expires today: :supplier',
            'body' => 'The document ":document" of supplier :supplier expires today (:date).',
        ],
        'expired' => [
            'subject' => 'Document expired: :supplier',
            'body' => 'The document ":document" of supplier :supplier expired on :date.',
        ],
        'blocking_line' => 'This document is blocking: purchase orders and payments to the supplier are stopped while it is not valid.',
    ],
    'portal_notification' => [
        'expiring' => [
            'subject' => 'Your document ":document" is about to expire',
            'body' => 'The document ":document" of :company expires on :date (in :days days).',
        ],
        'expiry_day' => [
            'subject' => 'Your document ":document" expires today',
            'body' => 'The document ":document" of :company expires today (:date).',
        ],
        'expired' => [
            'subject' => 'Your document ":document" has expired',
            'body' => 'The document ":document" of :company expired on :date.',
        ],
        'blocking_line' => 'While this document is not valid, your customer cannot send you purchase orders or pay your invoices.',
        'action_line' => 'Upload the renewed document in the supplier portal, section Compliance dossier.',
    ],
];
