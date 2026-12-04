<?php

declare(strict_types=1);

return [
    'messages' => [
        'linking_created' => 'L\'assistant vocal a été associé.',
        'linking_updated' => 'Les paramètres de l\'assistant vocal ont été enregistrés.',
        'linking_revoked' => 'L\'assistant vocal a été dissocié.',
        'pin_saved' => 'Le code PIN vocal a été enregistré.',
        'pin_reset' => 'Le code PIN vocal a été supprimé. Définissez-en un nouveau pour utiliser les commandes protégées.',
        'pairing_created' => 'Code d\'appairage créé. Il est valable dix minutes.',
        'pairing_redeemed' => 'L\'appareil a été appairé.',
        'oauth_authorized' => 'L\'association du compte a été approuvée.',
    ],
    'errors' => [
        'pin_format' => 'Le code PIN vocal doit comporter de :min à :max chiffres.',
        'pin_mismatch' => 'Les deux codes PIN ne correspondent pas.',
        'pin_owner_only' => 'Seul le titulaire de l\'association peut définir le code PIN vocal.',
        'unknown_intent' => 'La commande vocale « :intent » n\'existe pas.',
        'not_your_linking' => 'Cet assistant vocal appartient à un autre utilisateur.',
        'not_your_log' => 'Cette commande vocale appartient à un autre utilisateur.',
        'oauth_client_title' => 'Association du compte refusée',
        'oauth_client' => 'Le client ou l\'URI de redirection n\'est pas enregistré, ou le client exige PKCE.',
        'oauth_invalid_grant' => 'Le code d\'autorisation ou le jeton de rafraîchissement est invalide ou expiré.',
        'pairing_title' => 'Appairage refusé',
        'pairing_invalid' => 'Le code d\'appairage est invalide ou expiré.',
        'token_title' => 'Jeton vocal refusé',
        'token_invalid' => 'Le jeton d\'accès vocal est invalide, expiré ou révoqué.',
        'stt_title' => 'Échec de la reconnaissance vocale',
        'stt_empty' => 'Aucune parole n\'a été reconnue dans l\'audio.',
        'stt_not_configured' => 'Aucun fournisseur de reconnaissance vocale n\'est configuré.',
        'stt_rejected' => 'Le fournisseur de reconnaissance vocale a refusé l\'audio.',
        'stt_unreachable' => 'Le fournisseur de reconnaissance vocale est injoignable.',
    ],
];
