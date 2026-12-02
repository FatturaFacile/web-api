<?php

declare(strict_types=1);

return [
    'follow_up_title' => 'Suivi : :title',
    'errors' => [
        'transition_not_allowed' => 'Il n\'est pas possible de passer de :from à :to.',
        'containment_missing' => 'Indiquez le type ou l\'action de confinement avant de le terminer.',
        'actions_not_implemented' => 'Les actions doivent être terminées avant la vérification : :numbers.',
        'verification_date_required' => 'Indiquez la date ou le délai de la vérification d\'efficacité.',
        'analysis_other_nonconformity' => 'L\'analyse n\'appartient pas à cette non-conformité.',
        'root_cause_required' => 'Indiquez la cause racine pour conclure l\'analyse.',
        'analysis_in_use' => 'L\'analyse est référencée par une action CAPA et ne peut pas être supprimée.',
        'upload_failed' => 'Le fichier n\'a pas pu être enregistré.',
        'ishikawa_category' => 'Catégories admises : man, machine, method, material, measurement, environment.',
    ],
    'report' => [
        'number' => 'Numéro', 'source' => 'Origine', 'severity' => 'Gravité', 'priority' => 'Priorité', 'status' => 'Statut',
        'detected_at' => 'Date de détection', 'due_date' => 'Échéance', 'department' => 'Service', 'lot_number' => 'Lot',
        'affected_quantity' => 'Quantité concernée', 'non_quality_cost' => 'Coût de non-qualité',
        'containment' => 'Confinement', 'containment_type' => 'Type de confinement', 'blocked_quantity' => 'Quantité bloquée',
        'containment_action' => 'Action immédiate', 'containment_completed_at' => 'Confinement terminé', 'root_cause' => 'Cause racine',
        'analyses' => 'Analyses des causes', 'none' => 'Aucun', 'actions' => 'Actions correctives et préventives', 'type' => 'Type',
        'title' => 'Titre', 'due' => 'Échéance', 'check_due' => 'Vérification avant', 'result' => 'Résultat', 'evidence' => 'Preuves', 'timeline' => 'Historique',
    ],
    'enums' => [
        'source' => ['supplier' => 'Fournisseur', 'customer_complaint' => 'Réclamation client', 'internal' => 'Interne', 'audit' => 'Audit', 'manufacturing' => 'Production'],
        'severity' => ['minor' => 'Mineure', 'major' => 'Majeure', 'critical' => 'Critique'],
        'priority' => ['low' => 'Basse', 'medium' => 'Moyenne', 'high' => 'Haute', 'urgent' => 'Urgente'],
        'status' => ['open' => 'Ouverte', 'investigating' => 'En analyse', 'containment' => 'Confinement', 'rca_in_progress' => 'Analyse des causes', 'capa_in_progress' => 'CAPA en cours', 'verification' => 'Vérification', 'closed' => 'Clôturée', 'cancelled' => 'Annulée'],
        'containment' => ['quarantine' => 'Quarantaine', 'rework' => 'Retouche', 'scrap' => 'Rebut', 'sort' => 'Tri', 'return_to_vendor' => 'Retour au fournisseur', 'use_as_is' => 'Utilisation en dérogation'],
        'method' => ['five_whys' => '5 Pourquoi', 'ishikawa' => 'Ishikawa', 'eight_d' => '8D'],
        'category' => ['man' => 'Main-d\'œuvre', 'machine' => 'Machine', 'method' => 'Méthode', 'material' => 'Matière', 'measurement' => 'Mesure', 'environment' => 'Milieu'],
        'capa_type' => ['corrective' => 'Corrective', 'preventive' => 'Préventive'],
        'capa_status' => ['open' => 'Planifiée', 'in_progress' => 'En cours', 'completed' => 'Mise en œuvre', 'verified' => 'Vérifiée efficace', 'ineffective' => 'Inefficace', 'cancelled' => 'Annulée'],
        'event' => ['raised' => 'Ouverte', 'updated' => 'Modifiée', 'status_changed' => 'Changement de statut', 'closed' => 'Clôturée', 'containment_completed' => 'Confinement terminé', 'evidence_added' => 'Preuve ajoutée', 'evidence_removed' => 'Preuve retirée', 'rca_opened' => 'Analyse ouverte', 'rca_updated' => 'Analyse modifiée', 'rca_concluded' => 'Analyse conclue', 'rca_deleted' => 'Analyse supprimée', 'capa_raised' => 'CAPA émise', 'verification_scheduled' => 'Vérification planifiée'],
    ],
];
