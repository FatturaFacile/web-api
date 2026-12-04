<?php

declare(strict_types=1);

return [
    'errors' => [
        'purchase_order_blocked' => "La commande ne peut pas être approuvée ou émise : le fournisseur a des documents de conformité bloquants non valides : :documents. Renouvelez les documents ou demandez une dérogation d'urgence.",
        'payment_blocked' => "Le paiement ne peut pas être autorisé ou exporté : le fournisseur a des documents de conformité bloquants non valides : :documents. Renouvelez les documents ou demandez une dérogation d'urgence.",
        'payment_blocked_certificates' => 'Le paiement ne peut pas être autorisé ou exporté : le coffre de certificats du fournisseur ne satisfait pas aux exigences de paiement : :documents. Renouvelez les certificats ou demandez une dérogation tracée.',
        'override_reason_required' => "Un motif est requis pour accorder une dérogation d'urgence.",
        'override_expiry_in_past' => "L'échéance de la dérogation doit être dans le futur.",
        'override_expiry_too_far' => 'Une dérogation ne peut pas durer plus de :days jours.',
        'override_already_revoked' => 'Cette dérogation a déjà été révoquée.',
        'invalid_code' => "Le code ou le lien n'est pas valide ou a expiré. Demandez un nouveau code.",
        'invalid_second_factor' => "Le code du second facteur n'est pas valide ou a expiré.",
        'account_suspended' => 'Ce compte est suspendu. Contactez votre client.',
        'portal_credentials_required' => 'Un jeton fournisseur ou un jeton de session bearer est requis.',
        'portal_token_invalid' => "Le jeton du fournisseur n'est pas valide ou a expiré.",
        'portal_session_invalid' => "La session n'est pas valide, a expiré ou le compte est suspendu.",
        'portal_user_required' => 'Cette action nécessite une connexion personnelle au portail fournisseurs.',
        'portal_user_admin_required' => "Seuls les propriétaires et les administrateurs de l'organisation peuvent gérer ses utilisateurs.",
        'only_owner_manages_owners' => 'Seul un propriétaire peut inviter, modifier ou suspendre un propriétaire.',
        'portal_user_exists' => 'Un utilisateur avec cet e-mail existe déjà pour ce fournisseur.',
        'portal_user_not_invited' => "Cet utilisateur s'est déjà connecté : aucune invitation en attente.",
        'portal_user_already_suspended' => 'Cet utilisateur est déjà suspendu.',
        'portal_user_not_suspended' => "Cet utilisateur n'est pas suspendu.",
        'cannot_suspend_yourself' => 'Vous ne pouvez pas vous suspendre vous-même.',
        'last_owner' => "L'organisation doit conserver au moins un propriétaire actif.",
        'two_factor_already_enabled' => 'Le second facteur est déjà activé.',
        'two_factor_not_enabled' => "Le second facteur n'est pas activé.",
        'two_factor_code_not_by_email' => "Le second facteur de cet utilisateur est une application d'authentification : utilisez son code.",
    ],
    'payment_reasons' => [
        'certification_missing' => 'certificat manquant',
        'certification_expired' => 'certificat expiré',
        'certification_rejected' => 'certificat refusé',
        'supplier_blacklisted' => 'fournisseur sur liste noire',
        'supplier_suspended' => 'fournisseur suspendu',
    ],
    'reasons' => [
        'missing' => 'manquant',
        'rejected' => 'refusé',
        'expired' => 'expiré',
    ],
    'documents' => [
        'DURC' => 'DURC (certificat de régularité des cotisations sociales)',
        'VISURA_CAMERALE' => 'Extrait de la chambre de commerce (visura camerale)',
        'ANTIMAFIA' => 'Certificat antimafia',
        'DVR_POS' => 'Évaluation des risques (DVR) et plan de sécurité (POS)',
        'SOA' => 'Attestation de qualification SOA',
        'F24_RITENUTE_APPALTI' => 'F24 versement des retenues fiscales sur marchés de travaux',
        'POLIZZA_RCT_RCO' => 'Police responsabilité civile tiers et employeurs (RCT/RCO)',
        'UID_EXTRACT' => 'Extrait du registre IDE (UID)',
        'HANDELSREGISTER_EXTRACT' => 'Extrait du registre du commerce',
        'SOCIAL_INSURANCE_CH' => 'Conformité aux assurances sociales (AVS/SUVA)',
        'BETREIBUNGSAUSZUG' => 'Extrait du registre des poursuites (Betreibungsauszug)',
        'AVS_AI_IPG' => 'Attestation AVS/AI/APG (AVS/AI/IPG)',
        'SUVA_LAINF' => 'Attestation SUVA/LAA (assurance accidents, LAINF)',
        'LPP_PENSION' => 'Attestation LPP (prévoyance professionnelle)',
        'POSTING_DECLARATION' => 'Déclaration de détachement de travailleurs (LDist/EntsG)',
        'PROFESSIONAL_LIABILITY_CH' => 'Assurance responsabilité civile professionnelle',
        'INSURANCE_RC' => "Attestation d'assurance responsabilité civile",
        'ISO_9001' => 'Certificat ISO 9001 (management de la qualité)',
        'ISO_14001' => 'Certificat ISO 14001 (management environnemental)',
        'ISO_45001' => 'Certificat ISO 45001 (santé et sécurité au travail)',
    ],
    'mail' => [
        'login' => [
            'subject' => 'Votre code de connexion au portail fournisseurs',
            'body' => 'Bonjour :name, utilisez ce code pour vous connecter au portail fournisseurs. Il est valable :minutes minutes et ne fonctionne qu\'une fois.',
        ],
        'invitation' => [
            'subject' => 'Vous êtes invité au portail fournisseurs de :supplier',
            'body' => 'Bonjour :name, vous avez été invité au portail fournisseurs. Utilisez ce code pour votre première connexion. Il est valable :minutes minutes et ne fonctionne qu\'une fois.',
        ],
        'second_factor' => [
            'subject' => 'Votre code du second facteur pour le portail fournisseurs',
            'body' => 'Bonjour :name, utilisez ce code pour terminer votre connexion. Il est valable :minutes minutes et ne fonctionne qu\'une fois.',
        ],
        'enable_two_factor' => [
            'subject' => 'Confirmez le second facteur du portail fournisseurs',
            'body' => 'Bonjour :name, utilisez ce code pour confirmer la modification de votre second facteur. Il est valable :minutes minutes et ne fonctionne qu\'une fois.',
        ],
        'link_line' => 'Ou ouvrez ce lien pour vous connecter immédiatement :',
        'ignore_line' => "Si vous n'avez pas demandé cet e-mail, vous pouvez l'ignorer.",
    ],
    'notification' => [
        'expiring' => [
            'subject' => 'Document bientôt expiré : :supplier',
            'body' => 'Le document ":document" du fournisseur :supplier expire le :date (dans :days jours).',
        ],
        'expiry_day' => [
            'subject' => "Document expirant aujourd'hui : :supplier",
            'body' => "Le document \":document\" du fournisseur :supplier expire aujourd'hui (:date).",
        ],
        'expired' => [
            'subject' => 'Document expiré : :supplier',
            'body' => 'Le document ":document" du fournisseur :supplier a expiré le :date.',
        ],
        'blocking_line' => "Ce document est bloquant : les commandes et les paiements au fournisseur sont arrêtés tant qu'il n'est pas valide.",
    ],
    'portal_notification' => [
        'expiring' => [
            'subject' => 'Votre document ":document" va bientôt expirer',
            'body' => 'Le document ":document" de :company expire le :date (dans :days jours).',
        ],
        'expiry_day' => [
            'subject' => "Votre document \":document\" expire aujourd'hui",
            'body' => "Le document \":document\" de :company expire aujourd'hui (:date).",
        ],
        'expired' => [
            'subject' => 'Votre document ":document" a expiré',
            'body' => 'Le document ":document" de :company a expiré le :date.',
        ],
        'blocking_line' => "Tant que ce document n'est pas valide, votre client ne peut pas vous envoyer de commandes ni payer vos factures.",
        'action_line' => 'Téléchargez le document renouvelé dans le portail fournisseurs, rubrique Dossier de conformité.',
    ],
];
