<?php

declare(strict_types=1);

/*
| Textes de l'API pour les listes de prix multidevises dynamiques (Issue #455) : messages de succès, erreurs métier (rendues comme problèmes
| RFC 7807, le code stable est traduit par le client en FXP.ERR.<code>) et la notification de sortie du corridor de change.
*/

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'shown' => 'Enregistrement récupéré avec succès.',
        'profile_saved' => 'Profil d\'arrondi enregistré.',
        'profile_deleted' => 'Profil d\'arrondi supprimé.',
        'rounding_previewed' => 'Arrondi calculé.',
        'price_list_saved' => 'Liste de prix enregistrée.',
        'price_list_deleted' => 'Liste de prix supprimée.',
        'item_saved' => 'Ligne de la liste de prix enregistrée.',
        'items_generated' => 'Lignes de la liste de prix générées.',
        'override_reset' => 'Dérogation manuelle supprimée : la ligne retrouve le prix calculé.',
        'item_deleted' => 'Ligne retirée de la liste de prix.',
        'corridor_saved' => 'Corridor de change enregistré.',
        'no_corridor' => 'La liste de prix n\'a pas de corridor de change.',
        'corridor_evaluated' => 'Corridor de change évalué.',
        'proposal_dismissed' => 'Proposition de retarification écartée.',
        'reprice_previewed' => 'Aperçu de la retarification calculé.',
        'repriced' => 'Liste de prix retarifée sur le nouveau taux de change.',
        'margin_evaluated' => 'Marge évaluée au taux au comptant du jour.',
        'margin_unlocked' => 'Alerte de marge débloquée.',
        'margin_rejected' => 'Alerte de marge refusée.',
    ],

    'errors' => [
        'rounding_tier_invalid' => 'Un palier d\'arrondi utilise une stratégie non valide (:strategy).',
        'rounding_tier_range' => 'Un palier d\'arrondi a une limite haute (:to) qui n\'est pas supérieure à la limite basse (:from).',
        'rounding_tier_overlap' => 'Les paliers d\'arrondi se chevauchent.',
        'rounding_step_required' => 'Le pas d\'arrondi est obligatoire et doit être supérieur à zéro.',
        'rounding_profile_in_use' => 'Le profil est utilisé par au moins une liste de prix et ne peut pas être supprimé.',
        'rounding_profile_read_only' => 'Les profils fournis sont en lecture seule : dupliquez-le pour le modifier.',
        'same_currency' => 'La devise de base et la devise cible doivent être différentes.',
        'fx_rate_invalid' => 'Le taux de change doit être supérieur à zéro.',
        'base_price_list_required' => 'Une liste de prix de base est requise lorsque la liste est adossée à une liste de base.',
        'validity_range_invalid' => 'La date de fin de validité précède la date de début.',
        'code_taken' => 'Une liste de prix avec le code :code existe déjà.',
        'price_invalid' => 'Le prix doit être supérieur à zéro.',
        'item_exists' => 'Le produit figure déjà dans la liste de prix.',
        'no_base_amount' => 'Le produit n\'a pas de base de prix (liste de base, coût ou taux de change récent).',
        'fx_rate_unavailable' => 'Aucun taux de change récent n\'est disponible pour la paire :pair.',
        'currency_unsupported' => 'La devise n\'est pas prise en charge par les listes de prix dynamiques (:from, :to).',
        'price_list_not_found' => 'Liste de prix introuvable.',
        'proposal_not_pending' => 'La proposition a déjà été traitée.',
        'override_reason_required' => 'Le motif du déblocage est obligatoire (au moins :min caractères).',
        'margin_below_minimum' => ':lines ligne(s) sous la marge minimale (la plus basse :margin% contre :minimum% au taux au comptant :rate) : le déblocage d\'un responsable disposant de la permission approve-margin-override est nécessaire.',
    ],

    'notifications' => [
        'breach' => [
            'subject' => 'Corridor de change dépassé : liste de prix :code (:pair)',
            'body' => 'Le taux au comptant :spot de :pair est hors du corridor autour du taux de référence :reference depuis :days jours consécutifs (écart :deviation%). Une proposition de retarification attend votre examen.',
            'action' => 'Ouvrez la liste de prix pour voir l\'aperçu et appliquer la retarification guidée.',
        ],
    ],
];
