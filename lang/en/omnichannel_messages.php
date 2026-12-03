<?php

declare(strict_types=1);

/**
 * Confirmations and system audit lines of the omnichannel messaging API (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'account_created' => 'Messaging account connected.',
    'account_updated' => 'Messaging account updated.',
    'account_deleted' => 'Messaging account removed.',
    'template_created' => 'Message template created.',
    'template_updated' => 'Message template updated.',
    'template_deleted' => 'Message template deleted.',
    'reply_queued' => 'Reply queued for delivery.',
    'thread_assigned' => 'Conversation assigned.',
    'thread_status_changed' => 'Conversation status changed.',
    'message_queued' => 'Message queued for delivery.',
    'consent_recorded' => 'Consent recorded.',
    'consent_opted_out' => 'Opt-out recorded.',
    'payment_link_reply' => 'You can pay invoice :number here: :link',
    'system' => [
        'appointment_confirmed' => 'The customer confirmed the appointment :entity.',
        'appointment_already_cancelled' => 'The customer tried to confirm the appointment :entity, which is already cancelled.',
        'appointment_reschedule_requested' => 'The customer asked to reschedule the appointment :entity.',
        'reschedule_note' => 'Reschedule requested by the customer on :date (messaging).',
        'order_confirmed' => 'The customer confirmed the order :entity.',
        'order_already_processed' => 'The customer confirmed the order :entity, which was already processed.',
        'payment_link_sent' => 'Payment link sent for :entity.',
        'payment_link_unavailable' => 'The customer asked to pay :entity but no payment link is available.',
        'no_linked_entity' => 'The customer pressed :button but the conversation has no matching record.',
        'button_pressed' => 'The customer pressed the button :button.',
        'opted_out' => 'The customer opted out with the keyword :keyword. No further messages will be sent on this channel.',
    ],
];
