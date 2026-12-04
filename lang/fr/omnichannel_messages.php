<?php

declare(strict_types=1);

/**
 * Confirmations and system audit lines of the omnichannel messaging API (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'account_created' => 'Compte de messagerie connecté.',
    'account_updated' => 'Compte de messagerie mis à jour.',
    'account_deleted' => 'Compte de messagerie supprimé.',
    'template_created' => 'Modèle de message créé.',
    'template_updated' => 'Modèle de message mis à jour.',
    'template_deleted' => 'Modèle de message supprimé.',
    'reply_queued' => 'Réponse mise en file d\'envoi.',
    'thread_assigned' => 'Conversation attribuée.',
    'thread_status_changed' => 'Statut de la conversation modifié.',
    'message_queued' => 'Message mis en file d\'envoi.',
    'consent_recorded' => 'Consentement enregistré.',
    'consent_opted_out' => 'Désinscription enregistrée.',
    'payment_link_reply' => 'Vous pouvez payer la facture :number ici : :link',
    'system' => [
        'appointment_confirmed' => 'Le client a confirmé le rendez-vous :entity.',
        'appointment_already_cancelled' => 'Le client a tenté de confirmer le rendez-vous :entity, déjà annulé.',
        'appointment_reschedule_requested' => 'Le client demande de reporter le rendez-vous :entity.',
        'reschedule_note' => 'Report demandé par le client le :date (messagerie).',
        'order_confirmed' => 'Le client a confirmé la commande :entity.',
        'order_already_processed' => 'Le client a confirmé la commande :entity, déjà traitée.',
        'payment_link_sent' => 'Lien de paiement envoyé pour :entity.',
        'payment_link_unavailable' => 'Le client souhaite payer :entity mais aucun lien de paiement n\'est disponible.',
        'no_linked_entity' => 'Le client a appuyé sur :button mais la conversation n\'a pas d\'enregistrement correspondant.',
        'button_pressed' => 'Le client a appuyé sur le bouton :button.',
        'opted_out' => 'Le client s\'est désinscrit avec le mot :keyword. Plus aucun message ne sera envoyé sur ce canal.',
    ],
];
