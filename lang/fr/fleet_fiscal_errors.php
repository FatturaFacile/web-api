<?php

declare(strict_types=1);

return [
    'fiscal' => [
        'aci_tariff_missing' => 'Le tarif ACI au km du véhicule manque : saisissez-le sur le véhicule ou dans la table des tarifs ACI.',
        'co2_missing' => 'Les émissions de CO2 du véhicule manquent : elles sont nécessaires pour les attributions antérieures à 2025.',
        'purchase_price_missing' => 'Le prix d\'achat du véhicule hors TVA manque.',
    ],
    'expense' => [
        'duplicate_reference' => 'La référence :reference est déjà enregistrée.',
        'amount_required' => 'Saisissez le montant brut ou le montant net.',
        'amounts_mismatch' => 'Net plus TVA doit être égal au montant brut.',
        'amounts_negative' => 'Le net et la TVA ne peuvent pas être négatifs.',
        'invoice_missing' => 'La facture fournisseur n\'existe pas dans cette société.',
    ],
    'csv' => [
        'empty' => 'Le fichier est vide.',
        'no_rows' => 'Le fichier ne contient aucune ligne de données.',
        'missing_column' => 'La colonne « :column » est introuvable : associez-la à une colonne du fichier.',
        'unknown_column' => 'La colonne associée « :column » n\'existe pas dans le fichier.',
        'unknown_provider' => 'Fournisseur « :provider » inconnu.',
        'unreadable' => 'Le fichier ne peut pas être lu.',
        'row_date' => 'Date invalide « :value ».',
        'row_plate' => 'Aucun véhicule avec la plaque « :plate ».',
        'row_product' => 'Le produit « :product » n\'est ni un carburant ni une recharge.',
        'row_amount' => 'Le montant manque ou n\'est pas un nombre.',
    ],
    'fringe' => [
        'period_format' => 'La période doit être au format AAAA-MM.',
    ],
    'payroll' => [
        'no_benefit' => 'Aucun avantage imposable après la contribution du salarié.',
        'no_employee' => 'L\'attribution n\'a pas de salarié : l\'avantage ne peut pas aller en paie.',
    ],
    'assign' => [
        'employee_required' => 'Un véhicule à usage mixte doit être attribué à un salarié.',
        'withholding_negative' => 'La contribution du salarié ne peut pas être négative.',
        'effective_before_start' => 'La date d\'effet doit être postérieure au début de l\'attribution en cours (:date).',
    ],
    'pool' => [
        'not_pool' => 'Seul un véhicule du pool peut être réservé.',
        'end_before_start' => 'La fin doit être postérieure au début.',
        'overlap' => 'Le véhicule est déjà réservé de :from à :to.',
        'cannot_start' => 'Une réservation au statut :status ne peut pas être démarrée.',
        'cannot_complete' => 'Une réservation au statut :status ne peut pas être clôturée.',
        'cannot_cancel' => 'Une réservation au statut :status ne peut pas être annulée.',
        'start_odometer_required' => 'Saisissez le compteur au départ : la réservation n\'a jamais été démarrée.',
        'end_odometer_low' => 'Le compteur au retour ne peut pas être inférieur à celui du départ (:start km).',
    ],
];
