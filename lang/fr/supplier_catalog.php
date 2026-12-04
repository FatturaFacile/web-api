<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'import_queued' => 'Le tarif a été téléversé et l’importation s’exécute en arrière-plan.',
        'import_deleted' => 'L’importation et le fichier téléversé ont été supprimés.',
        'rule_saved' => 'La règle de remise a été enregistrée et les articles du fournisseur sont recalculés.',
        'rule_deleted' => 'La règle de remise a été supprimée et les articles du fournisseur sont recalculés.',
        'item_promoted' => 'L’article a été promu en nouveau produit.',
        'item_linked' => 'L’article a été lié à un produit existant.',
        'comparison_ready' => 'La comparaison de prix est prête.',
        'purchase_orders_created' => 'Les brouillons de commandes d’achat ont été créés.',
        'margins_recalculated' => 'Les prix de vente ont été recalculés.',
        'etim_mapping_saved' => 'Le mappage de la classe ETIM a été enregistré.',
        'etim_mapping_deleted' => 'Le mappage de la classe ETIM a été supprimé.',
        'etim_mappings_applied' => 'Les mappages ont été appliqués aux produits promus.',
        'origin_status_saved' => 'Les données d’origine ont été enregistrées.',
        'origin_status_deleted' => 'Les données d’origine ont été supprimées.',
        'origin_document_saved' => 'La preuve d’origine a été enregistrée.',
        'origin_document_deleted' => 'La preuve d’origine a été supprimée.',
        'origin_file_missing' => 'Aucun scan n’est joint à cette preuve d’origine.',
    ],
    'errors' => [
        'file_unreadable' => 'Le tarif téléversé ne peut pas être lu.',
        'supplier_not_found' => 'Le fournisseur n’existe pas dans l’entreprise active.',
        'import_in_progress' => 'L’importation est encore en cours et ne peut pas être supprimée.',
        'format_not_resolved' => 'Le format du tarif n’a pas pu être déterminé.',
        'invalid_xml' => 'Le tarif XML est mal formé : :detail',
        'missing_sku_column' => 'Le tarif n’a pas de colonne pour la référence article du fournisseur.',
        'missing_price_column' => 'Le tarif n’a pas de colonne de prix.',
        'item_not_found' => 'Un article du catalogue n’existe pas dans l’entreprise active.',
        'source_not_found' => 'Le document source des lignes de matériel est introuvable.',
        'no_material_lines' => 'Ajoutez au moins une ligne de matériel ou choisissez un document source.',
        'exchange_rate_missing' => 'Il n’existe aucun taux de change pour la devise :currency.',
    ],
    'origin_document_types' => [
        'eur1' => 'Certificat EUR.1',
        'rex_declaration' => 'Déclaration REX',
        'approved_exporter' => 'Autorisation d’exportateur agréé',
    ],
    'notification' => [
        'origin_expiring' => [
            'subject' => 'Preuve d’origine bientôt expirée',
            'body' => 'Le document :type :number expire le :date (dans :days jours) : ensuite le droit préférentiel ne compte plus dans la comparaison du coût rendu.',
        ],
        'origin_expiry_day' => [
            'subject' => 'Preuve d’origine expirant aujourd’hui',
            'body' => 'Le document :type :number expire aujourd’hui (:date).',
        ],
        'origin_expired' => [
            'subject' => 'Preuve d’origine expirée',
            'body' => 'Le document :type :number a expiré le :date : le droit normal s’applique dans la comparaison du coût rendu jusqu’à l’enregistrement d’une nouvelle preuve.',
        ],
    ],
];
