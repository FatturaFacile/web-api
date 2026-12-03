<?php

declare(strict_types=1);

/**
 * Confirmations and system audit lines of the omnichannel messaging API (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'account_created' => 'Account di messaggistica collegato.',
    'account_updated' => 'Account di messaggistica aggiornato.',
    'account_deleted' => 'Account di messaggistica rimosso.',
    'template_created' => 'Modello di messaggio creato.',
    'template_updated' => 'Modello di messaggio aggiornato.',
    'template_deleted' => 'Modello di messaggio eliminato.',
    'reply_queued' => 'Risposta in coda di invio.',
    'thread_assigned' => 'Conversazione assegnata.',
    'thread_status_changed' => 'Stato della conversazione modificato.',
    'message_queued' => 'Messaggio in coda di invio.',
    'consent_recorded' => 'Consenso registrato.',
    'consent_opted_out' => 'Revoca del consenso registrata.',
    'payment_link_reply' => 'Può pagare la fattura :number qui: :link',
    'system' => [
        'appointment_confirmed' => 'Il cliente ha confermato l\'appuntamento :entity.',
        'appointment_already_cancelled' => 'Il cliente ha provato a confermare l\'appuntamento :entity, già annullato.',
        'appointment_reschedule_requested' => 'Il cliente ha chiesto di spostare l\'appuntamento :entity.',
        'reschedule_note' => 'Spostamento richiesto dal cliente il :date (messaggistica).',
        'order_confirmed' => 'Il cliente ha confermato l\'ordine :entity.',
        'order_already_processed' => 'Il cliente ha confermato l\'ordine :entity, già elaborato.',
        'payment_link_sent' => 'Link di pagamento inviato per :entity.',
        'payment_link_unavailable' => 'Il cliente ha chiesto di pagare :entity ma non è disponibile un link di pagamento.',
        'no_linked_entity' => 'Il cliente ha premuto :button ma la conversazione non ha un documento collegato corrispondente.',
        'button_pressed' => 'Il cliente ha premuto il pulsante :button.',
        'opted_out' => 'Il cliente ha revocato il consenso con la parola :keyword. Non verranno inviati altri messaggi su questo canale.',
    ],
];
