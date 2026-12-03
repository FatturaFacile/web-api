<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'policy_saved' => 'La politique de gouvernance IA a été enregistrée.',
        'routing_saved' => 'La règle d\'acheminement a été enregistrée.',
        'routing_deleted' => 'La règle d\'acheminement a été supprimée.',
        'routing_tested' => 'Le test de connexion est terminé.',
        'budget_saved' => 'Le budget a été enregistré.',
        'budget_deleted' => 'Le budget a été supprimé.',
        'opt_out_saved' => 'L\'opposition a été enregistrée et prend effet immédiatement.',
        'opt_out_revoked' => 'L\'opposition a été révoquée.',
        'hitl_approved' => 'Le résultat IA a été approuvé.',
        'hitl_rejected' => 'Le résultat IA a été rejeté.',
        'redaction_tested' => 'L\'aperçu de la rédaction a été généré. Aucun modèle n\'a été appelé.',
        'chain_verified' => 'La chaîne de hachage du registre a été vérifiée.',
        'exported' => 'Le registre a été exporté.',
    ],
    'errors' => [
        'no_sovereign_route' => ['title' => 'Aucune route IA conforme', 'detail' => 'Aucune route active ne respecte les règles de souveraineté de la classe de données :class. La requête a été bloquée.'],
        'budget_exceeded' => ['title' => 'Budget IA épuisé', 'detail' => 'Le budget :level à plafond strict de ce mois est épuisé.'],
        'ai_disabled' => ['title' => 'Traitement IA désactivé', 'detail' => 'L\'entreprise a désactivé le traitement IA.'],
        'opted_out' => ['title' => 'Opposition au traitement IA', 'detail' => 'Une personne (:subject) concernée par la requête s\'est opposée au traitement IA.'],
        'provider_unavailable' => ['title' => 'Fournisseur IA indisponible', 'detail' => 'Le fournisseur :provider n\'a pas répondu. Réessayez plus tard.'],
        'audit_immutable' => ['title' => 'Registre en ajout seul', 'detail' => 'Les enregistrements du registre de transparence IA ne peuvent être ni modifiés ni supprimés.'],
        'cloud_provider_not_local' => ['title' => 'Route invalide', 'detail' => 'Un fournisseur cloud ne peut pas être déclaré exécuté sur l\'infrastructure de l\'entreprise.'],
        'unsafe_primary_route' => ['title' => 'Route non autorisée', 'detail' => 'La route principale enverrait des données :class hors d\'un déploiement souverain (sur site, ou CH/UE avec zéro rétention des données).'],
        'unsafe_fallback_route' => ['title' => 'Repli non autorisé', 'detail' => 'La route de repli enverrait des données :class hors d\'un déploiement souverain (sur site, ou CH/UE avec zéro rétention des données).'],
        'subject_not_found' => ['title' => 'Sujet introuvable', 'detail' => 'Le sujet (:subject) n\'existe pas dans cette entreprise.'],
        'hitl_not_pending' => ['title' => 'Revue déjà décidée', 'detail' => 'Ce résultat IA n\'attend pas de décision humaine.'],
        'hitl_notes_required' => ['title' => 'Notes obligatoires', 'detail' => 'Expliquez pourquoi le résultat IA est rejeté.'],
        'hitl_required' => ['title' => 'Approbation humaine requise', 'detail' => 'Le résultat IA doit être approuvé par un réviseur avant de modifier des données.'],
    ],
];
