<?php

declare(strict_types=1);

/**
 * Textes de l’API de l’orchestrateur IA (Mod 119 / Issue #365). Les libellés de la console sont dans le magasin de traductions (groupe AI_ORCH).
 *
 * @return array<string, array<string, string>>
 */
return [
    'messages' => [
        'listed' => 'Politiques de routage IA chargées.',
        'policy_saved' => 'Politique de routage IA enregistrée.',
        'connectivity_tested' => 'Test de connexion terminé.',
        'residency_saved' => 'Mode de résidence des données enregistré.',
        'budget_saved' => 'Budget mensuel IA enregistré.',
        'consumption' => 'Consommation et coûts IA chargés.',
        'dispatched' => 'Requête IA terminée.',
        'rag_indexed' => 'Enregistrement indexé pour la recherche de connaissances.',
        'rag_searched' => 'Recherche de connaissances terminée.',
    ],
    'errors' => [
        'tenant_not_found' => 'L’entreprise n’existe pas.',
        'routing_policy_missing' => 'Aucune politique de routage IA active n’est configurée pour :capability.',
        'residency_blocked' => 'Le mode de résidence des données :mode n’autorise pas le fournisseur :provider.',
        'residency_conflicts' => 'Le mode :mode ne peut pas être appliqué : ces fonctions utilisent encore un fournisseur qu’il n’autorise pas : :capabilities.',
        'budget_exceeded' => 'Le budget mensuel IA est épuisé (:spent sur :cap :currency) et aucun modèle local ne peut prendre le relais.',
        'budget_cap_invalid' => 'Le budget mensuel doit être un montant positif avec au plus deux décimales.',
        'provider_unavailable' => 'Le fournisseur IA :provider est temporairement indisponible.',
        'provider_auth_failed' => 'Le fournisseur IA :provider a refusé les identifiants.',
        'model_not_found' => 'Le fournisseur IA :provider ne connaît pas le modèle configuré.',
        'provider_error' => 'Le fournisseur IA :provider a renvoyé une erreur.',
        'provider_bad_response' => 'Le fournisseur IA :provider a renvoyé une réponse inattendue.',
        'provider_not_supported' => 'Le fournisseur IA :provider n’est pas pris en charge.',
        'capability_not_supported' => 'Le fournisseur :provider ne peut pas assurer la fonction :capability.',
        'api_key_required' => 'Le fournisseur :provider nécessite une clé API.',
        'endpoint_invalid' => 'L’URL du point de terminaison n’est pas valide : utiliser http(s), aucun identifiant dans l’URL et https pour un fournisseur cloud.',
        'fallback_same_as_primary' => 'Le secours doit différer du fournisseur, du modèle ou du point de terminaison principal.',
        'prompt_required' => 'Un prompt est obligatoire.',
        'vision_input_required' => 'Au moins une image est requise pour la lecture de documents.',
        'embedding_input_required' => 'Au moins un texte est requis pour les embeddings.',
        'embedding_empty' => 'Le fournisseur a renvoyé un embedding vide.',
        'embedding_dimension_exceeded' => 'L’embedding a :dimension dimensions, plus que les :maximum de l’index.',
        'rag_entity_invalid' => 'Le type ou l’identifiant de l’enregistrement n’est pas valide.',
        'rag_permission_invalid' => 'La permission requise n’est pas un nom de permission valide.',
        'rag_too_many_chunks' => 'Le texte est trop long : il nécessiterait plus de :maximum fragments.',
    ],
];
