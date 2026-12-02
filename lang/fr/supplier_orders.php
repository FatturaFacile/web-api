<?php

declare(strict_types=1);

return [
    'errors' => [
        'order_status_not_allowed' => 'Aucune modification ne peut être proposée pour une commande au statut :status.',
        'order_not_receivable' => 'Un avis d’expédition ne peut pas être créé pour une commande au statut :status.',
        'order_already_confirmed' => 'Cette commande est déjà confirmée.',
        'order_not_confirmable' => 'Une commande au statut :status ne peut pas être confirmée.',
        'confirm_blocked_by_proposal' => 'La commande ne peut pas être confirmée telle quelle tant qu’une proposition de modification attend une décision.',
        'proposal_already_open' => 'Une proposition de modification pour cette commande attend déjà une décision.',
        'proposal_no_changes' => 'La proposition ne modifie aucune quantité, aucun prix ni aucune date.',
        'proposal_line_not_in_order' => 'La ligne :line n’appartient pas à cette commande.',
        'proposal_line_duplicate' => 'La ligne :line figure plusieurs fois dans la proposition.',
        'proposal_invalid_quantity' => 'Ligne :line : la quantité proposée doit être supérieure à zéro.',
        'proposal_quantity_below_received' => 'Ligne :line : la quantité ne peut pas être inférieure à celle déjà reçue (:received).',
        'proposal_date_in_past' => 'Ligne :line : la date de livraison proposée est dans le passé.',
        'proposal_not_pending' => 'La proposition n’attend plus de décision (statut :status).',
        'proposal_stale' => 'Les lignes de la commande ont changé après l’envoi de la proposition : rejetez-la et demandez une nouvelle proposition au fournisseur.',
        'contract_exceeded' => 'La modification dépasse le montant restant de l’accord-cadre.',
        'asn_not_editable' => 'Seul un avis d’expédition en brouillon peut être modifié (statut :status).',
        'asn_not_cancellable' => 'Un avis d’expédition au statut :status ne peut plus être annulé.',
        'asn_not_submittable' => 'Seul un avis d’expédition en brouillon peut être envoyé (statut :status).',
        'asn_no_lines' => 'L’avis d’expédition n’a aucune ligne.',
        'asn_line_not_in_order' => 'La ligne :line n’appartient pas à la commande de l’avis d’expédition.',
        'asn_invalid_quantity' => 'Ligne :line : la quantité doit être supérieure à zéro.',
        'asn_quantity_exceeds_open' => 'Ligne de commande :line : la quantité expédiée :quantity dépasse la quantité encore ouverte (:allowed).',
        'asn_lot_required' => 'Ligne :line : l’article est géré par lots, le numéro de lot du fournisseur est obligatoire.',
        'asn_expiry_required' => 'Ligne :line : l’article a une durée de vie, la date d’expiration du lot est obligatoire.',
        'asn_expiry_before_production' => 'Ligne :line : la date d’expiration précède la date de production.',
        'asn_expiry_in_past' => 'Ligne :line : la date d’expiration du lot est dans le passé.',
        'asn_ddt_duplicate' => 'Le bon de livraison :ddt a déjà été utilisé sur un autre avis d’expédition de ce fournisseur.',
        'asn_sscc_invalid' => 'Le SSCC :sscc n’est pas valide : il doit comporter 18 chiffres avec un chiffre de contrôle GS1 correct.',
        'asn_sscc_duplicate' => 'Le SSCC :sscc est déjà utilisé.',
        'asn_unit_line_unknown' => 'L’unité logistique :sscc renvoie à la ligne :line, qui n’existe pas.',
        'asn_unit_quantity_exceeds_line' => 'Ligne :line : la quantité emballée dans les unités logistiques dépasse la quantité expédiée.',
        'asn_not_receivable' => 'Un avis d’expédition au statut :status ne peut pas être réceptionné.',
        'asn_receipt_not_matching' => 'La réception de marchandises ne correspond pas à cet avis d’expédition.',
        'asn_not_found' => 'Aucun avis d’expédition ne correspond à ce code.',
        'asn_sscc_not_on_notice' => 'Le SSCC :sscc ne fait pas partie de cet avis d’expédition.',
        'attachment_not_on_order' => 'Le fichier n’est pas joint à cette commande.',
        'attachment_line_not_in_order' => 'La ligne de commande n’appartient pas à cette commande.',
        'attachment_file_missing' => 'Le fichier n’est plus disponible.',
    ],

    'validation' => [
        'quantity_positive' => 'La quantité doit être supérieure à zéro.',
        'quantity_decimals' => 'La quantité peut avoir au maximum 4 décimales.',
        'price_not_negative' => 'Le prix ne peut pas être négatif.',
        'price_decimals' => 'Le prix peut avoir au maximum 4 décimales.',
        'date_not_past' => 'La date ne peut pas être dans le passé.',
        'date_format' => 'Utilisez le format AAAA-MM-JJ.',
        'lines_required' => 'Ajoutez au moins une ligne.',
        'reason_required' => 'Indiquez le motif du rejet.',
        'arrival_after_ship' => 'L’arrivée prévue ne peut pas précéder la date d’expédition.',
        'file_not_allowed' => 'Le type de fichier n’est pas autorisé ou le fichier dépasse 20 Mo.',
    ],

    'notification' => [
        'proposal_submitted' => [
            'subject' => 'Proposition de modification sur la commande :order',
            'body' => ':supplier propose des modifications sur :lines ligne(s) de la commande :order. Examinez et décidez dans le portail fournisseurs.',
        ],
        'proposal_decided' => [
            'approved' => [
                'subject' => 'Modification approuvée sur la commande :order',
                'body' => 'Votre proposition de modification sur la commande :order a été approuvée et la commande a été mise à jour.',
            ],
            'rejected' => [
                'subject' => 'Modification rejetée sur la commande :order',
                'body' => 'Votre proposition de modification sur la commande :order a été rejetée. La commande reste inchangée.',
            ],
            'reason' => 'Motif : :reason',
        ],
        'asn_submitted' => [
            'subject' => 'Avis d’expédition :asn pour la commande :order',
            'body' => ':supplier a annoncé une expédition pour la commande :order (avis :asn, bon de livraison :ddt, arrivée prévue :date).',
        ],
    ],
];
