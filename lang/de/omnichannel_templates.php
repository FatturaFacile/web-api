<?php

declare(strict_types=1);

/**
 * Default message templates of a new messaging account: body texts, placeholder labels and button labels (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'invoice_qr_bill_dispatch' => [
        'body' => 'Guten Tag {{1}}, im Anhang finden Sie Ihre Rechnung {{2}} über {{3}}, fällig am {{4}}. Vielen Dank, {{5}}.',
    ],
    'appointment_reminder' => [
        'body' => 'Guten Tag {{1}}, Erinnerung: {{2}} am {{3}} um {{4}}. Bitte bestätigen Sie oder bitten Sie um einen neuen Termin.',
    ],
    'order_ready_pickup' => [
        'body' => 'Guten Tag {{1}}, Ihre Bestellung {{2}} ist abholbereit. {{3}}',
    ],
    'otp_verification' => [
        'body' => '{{1}} ist Ihr Bestätigungscode für {{2}}. Geben Sie diesen Code an niemanden weiter.',
    ],
    'placeholders' => [
        'customer' => 'Kunde',
        'number' => 'Dokumentnummer',
        'amount' => 'Betrag',
        'due_date' => 'Fälligkeit',
        'company' => 'Unternehmen',
        'title' => 'Termin',
        'date' => 'Datum',
        'time' => 'Uhrzeit',
        'code' => 'Bestätigungscode',
    ],
    'buttons' => [
        'pay_now' => 'Jetzt zahlen',
        'confirm' => 'Bestätigen',
        'reschedule' => 'Verschieben',
    ],
];
