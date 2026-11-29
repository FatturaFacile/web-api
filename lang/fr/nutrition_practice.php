<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'record_saved' => 'Le dossier du patient a été enregistré.',
        'record_archived' => 'Le dossier du patient a été archivé.',
        'package_saved' => 'Le forfait de soins a été enregistré.',
        'package_cancelled' => 'Le forfait de soins a été annulé.',
        'package_scheduled' => 'La prochaine consultation a été planifiée.',
        'reminder_sent' => 'Le rappel de suivi a été envoyé.',
        'measurement_previewed' => 'Les valeurs ont été calculées.',
        'measurement_saved' => 'La consultation a été enregistrée.',
        'measurement_deleted' => 'La consultation a été supprimée.',
        'plan_saved' => 'Le plan alimentaire a été enregistré.',
        'plan_published' => 'Le plan alimentaire a été publié dans l’application du patient.',
        'plan_archived' => 'Le plan alimentaire a été archivé.',
        'shopping_list_loaded' => 'La liste de courses a été récupérée.',
        'shopping_item_checked' => 'La liste de courses a été mise à jour.',
        'substitution_calculated' => 'La quantité équivalente a été calculée.',
        'diary_logged' => 'Le repas a été enregistré.',
        'diary_reviewed' => 'L’entrée du journal a été revue.',
        'profile_saved' => 'Le profil de facturation a été enregistré.',
        'billing_previewed' => 'L’aperçu de la facture a été calculé.',
        'invoice_created' => 'La facture de santé a été créée.',
        'transmission_recorded' => 'Le résultat de la transmission au Sistema TS a été enregistré.',
    ],

    'errors' => [
        'record_not_found' => 'Le dossier du patient n’existe pas.',
        'record_archived' => 'Un dossier archivé ne peut pas être modifié.',
        'package_not_found' => 'Le forfait de soins n’existe pas.',
        'package_closed' => 'Le forfait de soins n’est plus actif.',
        'package_expired' => 'Le forfait de soins a expiré.',
        'package_exhausted' => 'Le forfait de soins n’a plus de consultations disponibles.',
        'package_other_patient' => 'Le forfait de soins appartient à un autre patient.',
        'package_already_invoiced' => 'Le forfait de soins a déjà été facturé.',
        'measurement_not_found' => 'La consultation n’existe pas.',
        'plan_not_found' => 'Le plan alimentaire n’existe pas.',
        'plan_archived' => 'Un plan alimentaire archivé ne peut être ni modifié ni publié.',
        'plan_empty' => 'Le plan alimentaire n’a aucun aliment à publier.',
        'food_not_found' => 'L’aliment n’existe pas.',
        'substitution_impossible' => 'L’aliment :food ne peut pas remplacer celui prévu sur cette base.',
        'shopping_item_not_found' => 'La liste de courses ne contient pas cet article.',
        'entry_not_found' => 'L’entrée du journal n’existe pas.',
        'photo_not_found' => 'La photo n’existe pas.',
        'customer_required' => 'Liez un client au dossier du patient avant de facturer.',
        'no_billable_lines' => 'Il n’y a rien à facturer.',
        'tariff_code_unknown' => 'Le code :code du tarif 590 est inconnu.',
        'swiss_profile_incomplete' => 'Les numéros ZSR et GLN sont nécessaires pour facturer selon le tarif 590.',
        'document_not_found' => 'Le document de facturation n’existe pas.',
        'document_has_no_xml' => 'Le document de facturation n’a pas de charge utile XML.',
        'transmission_not_applicable' => 'La transmission au Sistema TS ne peut pas être enregistrée pour ce document.',
        'no_reminder_recipient' => 'Le patient n’a pas d’adresse e-mail ni de téléphone pour le canal de rappel, ou le canal est désactivé.',
        'macro_split_not_100' => 'La répartition des macronutriments doit totaliser 100 pour cent.',
    ],

    'reminder' => [
        'subject' => 'Rappel : votre prochaine consultation de nutrition',
        'body' => 'Bonjour :name, nous vous rappelons votre prochaine consultation du :date. Répondez à ce message si vous devez déplacer le rendez-vous.',
    ],

    'tariff' => [
        'initial_consultation' => 'Première consultation nutritionnelle',
        'follow_up_consultation' => 'Consultation nutritionnelle de suivi',
        'bia_measurement' => 'Mesure par impédancemétrie bioélectrique',
        'diet_plan' => 'Élaboration du plan alimentaire',
    ],

    'billing' => [
        'social_security_contribution' => 'Contribution de prévoyance complémentaire',
    ],
];
