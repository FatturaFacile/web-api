<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'installation_saved' => 'L’installation a été enregistrée.',
        'installation_deleted' => 'L’installation a été supprimée.',
        'asset_saved' => 'L’équipement du local technique a été enregistré.',
        'asset_deleted' => 'L’équipement du local technique a été retiré.',
        'contract_saved' => 'Le contrat saisonnier a été enregistré.',
        'rule_saved' => 'La règle de dosage a été enregistrée.',
        'evaluated' => 'L’échantillon d’eau a été évalué.',
        'log_saved' => 'L’échantillon d’eau a été consigné.',
        'payload_ingested' => 'Les données du photomètre ont été importées comme analyse de l’eau.',
        'campaign_previewed' => 'L’aperçu de la campagne a été calculé.',
        'campaign_created' => 'Les interventions de la campagne ont été planifiées.',
        'visit_updated' => 'L’intervention a été mise à jour.',
        'visit_completed' => 'L’intervention est terminée, le stock du véhicule déduit et les lignes à facturer préparées.',
        'entry_saved' => 'La saisie du registre a été enregistrée.',
    ],
    'errors' => [
        'installation_not_found' => 'Installation introuvable.',
        'asset_not_found' => 'Équipement du local technique introuvable.',
        'contract_not_found' => 'Contrat saisonnier introuvable.',
        'rule_not_found' => 'Règle de dosage introuvable.',
        'visit_not_found' => 'Intervention introuvable.',
        'global_rule_read_only' => 'Les règles de dosage globales ne sont pas modifiables : ajouter une règle d’entreprise avec un numéro de priorité inférieur.',
        'installation_has_open_visits' => 'L’installation a des interventions planifiées : les annuler d’abord.',
        'visit_not_open' => 'L’intervention est déjà terminée ou annulée.',
        'van_warehouse_required' => 'Choisir l’entrepôt du véhicule où prélever les produits.',
        'invalid_photo' => 'La photo doit être une image JPEG, PNG ou WebP dans la limite de taille.',
        'volume_required' => 'Le volume du bassin en mètres cubes est obligatoire.',
        'unrecognized_payload' => 'Aucun paramètre connu n’a été trouvé dans les données reçues.',
        'invalid_window' => 'La période de la campagne n’est pas valide : la date de fin ne peut pas précéder la date de début et la période est limitée.',
    ],
];
