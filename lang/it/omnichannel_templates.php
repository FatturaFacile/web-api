<?php

declare(strict_types=1);

/**
 * Default message templates of a new messaging account: body texts, placeholder labels and button labels (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'invoice_qr_bill_dispatch' => [
        'body' => 'Buongiorno {{1}}, in allegato la sua fattura {{2}} di {{3}}, con scadenza {{4}}. Grazie, {{5}}.',
    ],
    'appointment_reminder' => [
        'body' => 'Buongiorno {{1}}, promemoria: {{2}} il {{3}} alle {{4}}. Può confermare o chiedere un nuovo orario.',
    ],
    'order_ready_pickup' => [
        'body' => 'Buongiorno {{1}}, il suo ordine {{2}} è pronto per il ritiro. {{3}}',
    ],
    'otp_verification' => [
        'body' => '{{1}} è il suo codice di verifica per {{2}}. Non lo comunichi a nessuno.',
    ],
    'placeholders' => [
        'customer' => 'Cliente',
        'number' => 'Numero documento',
        'amount' => 'Importo',
        'due_date' => 'Scadenza',
        'company' => 'Azienda',
        'title' => 'Appuntamento',
        'date' => 'Data',
        'time' => 'Ora',
        'code' => 'Codice di verifica',
    ],
    'buttons' => [
        'pay_now' => 'Paga ora',
        'confirm' => 'Conferma',
        'reschedule' => 'Sposta',
    ],
];
