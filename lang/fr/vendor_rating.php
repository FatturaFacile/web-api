<?php

declare(strict_types=1);

return [
    'errors' => [
        'weights_must_sum_to_100' => 'Les poids des quatre KPI doivent totaliser exactement 100.',
        'weight_out_of_range' => 'Chaque poids doit être compris entre 0 et 100.',
        'thresholds_must_descend' => 'Les seuils doivent être décroissants : classe A au-dessus de B au-dessus de C, tous au-dessus de 0 et la classe A au plus 100.',
        'window_out_of_range' => 'La fenêtre glissante doit être comprise entre 1 et 60 mois.',
    ],
    'validation' => [
        'weights_required' => 'Les poids des KPI sont obligatoires.',
        'weight_required' => 'Chaque KPI nécessite un poids.',
        'weight_numeric' => 'Un poids doit être un nombre.',
        'weight_between' => 'Un poids doit être compris entre 0 et 100.',
        'thresholds_required' => 'Les seuils des classes sont obligatoires.',
        'threshold_required' => 'Chaque classe nécessite un seuil.',
        'threshold_numeric' => 'Un seuil doit être un nombre.',
        'threshold_between' => 'Un seuil doit être compris entre 0 et 100.',
        'window_integer' => 'La fenêtre glissante doit être un nombre entier de mois.',
        'window_between' => 'La fenêtre glissante doit être comprise entre 1 et 60 mois.',
    ],
    'tiers' => [
        'A' => ['name' => 'Classe A', 'meaning' => 'Fournisseur préféré / stratégique'],
        'B' => ['name' => 'Classe B', 'meaning' => 'Fournisseur qualifié / standard'],
        'C' => ['name' => 'Classe C', 'meaning' => 'Conditionnel / sous observation'],
        'BLOCKED' => ['name' => 'Bloqué', 'meaning' => 'Score sous le minimum ou blocage critique de conformité'],
    ],
    'kpis' => [
        'delivery' => ['name' => 'Ponctualité de livraison (OTIF)', 'description' => 'Part des lignes de commande livrées à temps et en totalité par rapport à la date et à la quantité promises.'],
        'quality' => ['name' => 'Qualité des marchandises reçues', 'description' => 'Part de marchandises acceptées après contrôle, réduite par les rapports de non-conformité (NCR).'],
        'price' => ['name' => 'Compétitivité des prix', 'description' => 'Prix commandés et facturés par rapport au tarif et à la commande d\'achat.'],
        'compliance' => ['name' => 'Documents et conformité', 'description' => 'Part des documents requis qui sont approuvés et non expirés.'],
    ],
    'hints' => [
        'WEAKEST_KPI' => 'Le KPI qui vous coûte le plus de points est « :kpi » (:value sur 100, :points_lost points perdus).',
        'TIP_DELIVERY' => 'Livrez la quantité promise à la date promise et confirmez les dates et quantités sur la commande.',
        'TIP_QUALITY' => 'Réduisez les marchandises refusées et les rapports de non-conformité : contrôlez la marchandise avant l\'expédition.',
        'TIP_PRICE' => 'Facturez au prix unitaire commandé et tenez votre tarif à jour.',
        'TIP_COMPLIANCE' => 'Téléversez les documents manquants ou expirés et gardez-les valides.',
        'COMPLIANCE_BLOCKED' => 'Votre dossier est bloqué : le document obligatoire « :document » est :reason.',
        'DOCUMENT_EXPIRING' => 'Le document « :document » expire le :date (dans :days jours) : téléversez le renouvellement.',
        'KEEP_UP' => 'Aucune action nécessaire : continuez ainsi.',
    ],
    'reasons' => ['missing' => 'manquant', 'rejected' => 'refusé', 'expired' => 'expiré'],
    'notification' => [
        'downgraded' => [
            'subject' => 'Évaluation fournisseur en baisse : :supplier',
            'body' => 'L\'évaluation du fournisseur :supplier est passée de :previous à :tier (score :score).',
        ],
    ],
];
