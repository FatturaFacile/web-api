<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'determined' => 'Le traitement fiscal a été déterminé.',
        'split_calculated' => 'La répartition pro rata a été calculée.',
        'transaction_recorded' => 'L\'opération transfrontalière a été enregistrée.',
        'interval_saved' => 'L\'intervalle de taux a été enregistré.',
        'interval_deleted' => 'L\'intervalle de taux a été supprimé.',
        'settings_saved' => 'Les paramètres transfrontaliers ont été enregistrés.',
        'rates_stored' => 'Les taux de change ont été enregistrés.',
        'return_compiled' => 'La déclaration a été établie.',
        'xml_exported' => 'Le fichier XML a été exporté.',
        'return_submitted' => 'La déclaration a été marquée comme déposée.',
    ],

    'errors' => [
        'invalid_amount' => 'Le montant « :value » n\'est pas valide.',
        'invalid_rate' => 'Le taux « :value » n\'est pas valide.',
        'invalid_period' => 'La période du :from au :to n\'est pas valide.',
        'no_rule_matched' => 'Aucune règle de la matrice de décision ne correspond à cette opération (vendeur :seller, destination :ship_to, acheteur :buyer).',
        'no_strategy' => 'Aucune stratégie de conformité ne prend en charge un vendeur en :seller.',
        'decision_matrix_empty' => 'La matrice de décision n\'a aucune règle active.',
        'vat_code_not_found' => 'Le code TVA :code n\'existe pas.',
        'rule_without_vat_code' => 'La règle :rule a un taux fixe mais aucun code TVA.',
        'no_vat_code_for_country' => 'Il n\'existe pas de code TVA de catégorie :category pour :country.',
        'no_rate_for_date' => 'Aucun taux n\'est valable le :date : l\'historique des taux a une lacune.',
        'exchange_rate_missing' => 'Aucun taux BCE pour :currency n\'est disponible le :date ou la semaine précédente.',
        'not_cross_border' => 'Le vendeur et la destination sont tous deux en :country : la ligne n\'est pas une livraison transfrontalière.',
        'invalid_quarter' => 'Le trimestre « :quarter » n\'est pas valide (utiliser AAAA-Q1 à AAAA-Q4).',
        'return_locked' => 'La déclaration de :quarter a déjà été déposée et ne peut plus être établie.',
        'return_not_found' => 'La déclaration est introuvable.',
        'return_not_ready' => 'La déclaration de :quarter n\'a aucune ligne à exporter : l\'établir d\'abord.',
        'return_not_exported' => 'La déclaration de :quarter doit être exportée avant d\'être marquée comme déposée.',
        'xml_not_exported' => 'La déclaration de :quarter n\'a pas de fichier XML exporté.',
        'identification_number_missing' => 'Le numéro d\'identification TVA de l\'entreprise est manquant : le saisir dans les paramètres transfrontaliers.',
        'xsd_missing' => 'Le fichier de schéma de la déclaration OSS / IOSS est manquant.',
        'oss_xml_invalid' => 'Le XML ne correspond pas au schéma (:count erreurs, première : :first).',
        'interval_not_found' => 'L\'intervalle de taux est introuvable.',
        'interval_overlap' => 'L\'intervalle chevauche l\'intervalle existant du :from au :to.',
        'global_reference_read_only' => 'Les taux de référence globaux sont en lecture seule : modifier la copie de l\'entreprise.',
    ],
];
