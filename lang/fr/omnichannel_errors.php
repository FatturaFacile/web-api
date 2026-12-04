<?php

declare(strict_types=1);

/**
 * Error messages of the omnichannel messaging API (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'compliance' => [
        'opted_out' => 'Ce numéro s\'est désinscrit de ces messages (ARRET). Rien ne peut être envoyé tant qu\'un nouveau consentement n\'est pas enregistré.',
        'ch_not_mobile' => 'Seuls les numéros mobiles suisses (+41 75 à 79) peuvent recevoir des SMS et des messages WhatsApp.',
        'ch_marketing_opt_in_required' => 'En Suisse, les messages marketing exigent le consentement explicite et préalable du destinataire (LCD art. 3 al. 1 let. o, nLPD).',
        'ch_no_relationship' => 'Aucune relation client ni consentement transactionnel n\'est enregistré pour ce numéro.',
        'it_not_mobile' => 'Seuls les numéros mobiles italiens (+39 3xx) peuvent recevoir des SMS et des messages WhatsApp.',
        'it_marketing_opt_in_required' => 'En Italie, les messages marketing exigent un consentement spécifique (RGPD, Codice Privacy art. 130), distinct de celui des messages transactionnels.',
        'it_no_relationship' => 'Aucune relation client ni consentement transactionnel n\'est enregistré pour ce numéro.',
        'it_alias_spoofing_blocked' => 'L\'expéditeur alphanumérique n\'est pas enregistré auprès de l\'AGCOM (délibération 42/13/CIR) et aucun expéditeur numérique certifié n\'est configuré : le SMS a été bloqué.',
        'intl_marketing_opt_in_required' => 'Les messages marketing exigent le consentement explicite du destinataire.',
        'intl_no_relationship' => 'Aucune relation client ni consentement transactionnel n\'est enregistré pour ce numéro.',
    ],
    'no_document_for_entity' => 'Cet enregistrement n\'a pas de PDF à joindre.',
    'template_not_found' => 'Le modèle de message n\'existe pas.',
    'template_not_approved' => 'Le modèle de message n\'est pas approuvé ou n\'est pas actif.',
    'account_inactive' => 'Le compte de messagerie est absent ou inactif.',
    'account_channel_mismatch' => 'Le compte n\'utilise pas le canal du modèle.',
    'telegram_chat_unknown' => 'Ce client n\'a pas encore démarré de conversation avec le bot Telegram.',
    'recipient_phone_invalid' => 'Le numéro de téléphone est manquant ou invalide.',
    'payment_link_unavailable' => 'Aucun lien de paiement ne peut être créé pour cet enregistrement.',
    'variables_missing' => 'Certains champs variables du modèle n\'ont pas de valeur.',
    'whatsapp_window_closed' => 'La fenêtre WhatsApp de 24 heures est fermée : seul un modèle approuvé peut être envoyé (fenêtre de :hours heures).',
    'placeholders_not_sequential' => 'Les champs variables doivent se suivre {{1}}, {{2}}, {{3}} sans interruption.',
    'connection_ok' => 'Connexion réussie.',
    'connection_failed' => 'Échec de la connexion : :reason',
    'webhook' => [
        'unknown_account' => 'Compte de messagerie inconnu.',
        'invalid_signature' => 'Signature du webhook invalide.',
        'invalid_verify_token' => 'Jeton de vérification invalide.',
    ],
];
