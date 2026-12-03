<?php

declare(strict_types=1);

$connection = [
    'connection_ok' => 'La connexion fonctionne.',
    'connection_unreachable' => 'Le serveur de messagerie est injoignable.',
    'connection_refused' => 'Le serveur de messagerie a refusé la connexion ou la commande.',
    'connection_tls_failed' => 'La connexion sécurisée (TLS) n’a pas pu être établie.',
    'connection_closed' => 'Le serveur de messagerie a fermé la connexion.',
    'connection_not_configured' => 'La boîte n’est pas entièrement configurée.',
    'connection_host_not_public' => 'Le serveur doit être un nom d’hôte public.',
    'connection_smtp_failed' => 'Le serveur de courrier sortant (SMTP) est injoignable ou a refusé la connexion.',
];

return [
    'messages' => [
        'listed' => 'Liste récupérée avec succès.',
        'loaded' => 'Données récupérées avec succès.',
        'account_saved' => 'La boîte a été enregistrée.',
        'account_deleted' => 'La boîte a été supprimée.',
        'connection_tested' => 'Le test de connexion est terminé.',
        'synced' => 'La boîte a été lue.',
        'assigned' => 'Le message a été attribué.',
        'acknowledged' => 'Vous avez pris en charge le message.',
        'linked' => 'Le lien a été enregistré.',
        'triaged' => 'Le statut du message a été modifié.',
        'reply_sent' => 'La réponse certifiée a été envoyée.',
        'preserved' => 'L’enveloppe a été transmise à la conservation numérique.',
        'deadline_resolved' => 'Le délai a été marqué comme réglé.',
        'template_saved' => 'Le modèle de réponse a été enregistré.',
        'template_deleted' => 'Le modèle de réponse a été supprimé.',
    ],
    'connection' => $connection,
    'errors' => $connection + [
        'account_not_found' => 'La boîte n’existe pas.',
        'message_not_found' => 'Le message certifié n’existe pas.',
        'deadline_not_found' => 'Le délai n’existe pas.',
        'template_not_found' => 'Le modèle de réponse n’existe pas.',
        'entity_not_found' => 'L’enregistrement à lier n’existe pas.',
        'entity_type_invalid' => 'Le type d’enregistrement n’est pas valide.',
        'assignee_not_member' => 'La personne ne fait pas partie de l’entreprise.',
        'triage_invalid' => 'Le statut ne peut pas être défini sur un message attribué.',
        'already_preserved' => 'L’enveloppe est déjà dans la conservation numérique.',
        'preservation_failed' => 'L’enveloppe n’a pas pu être transmise à la conservation numérique.',
        'account_inactive' => 'La boîte n’est pas active.',
        'reply_no_recipient' => 'La réponse n’a pas de destinataire.',
        'send_failed' => 'Le message certifié n’a pas pu être envoyé.',
        'file_not_found' => 'Le fichier n’existe pas.',
        'template_system_readonly' => 'Les modèles système ne peuvent pas être modifiés.',
        'provider_unknown' => 'Le type de canal certifié n’est pas valide.',
        'certificate_invalid' => 'Le certificat de l’organisation n’est pas un certificat PEM valide.',
        'ingest_failed' => 'Un message n’a pas pu être traité : il sera réessayé à la prochaine lecture.',
    ],
    'task' => [
        'subject' => 'Délai péremptoire : :subject',
    ],
    'escalation' => [
        'subject' => 'Acte certifié non pris en charge : :subject',
        'body' => 'L’acte certifié « :subject » n’a pas été pris en charge (:hours heures). Prochain délai : :due. Ouvrez-le dans la boîte de courrier certifié et prenez-le en charge.',
    ],
];
