<?php

declare(strict_types=1);

/**
 * Default message templates of a new messaging account: body texts, placeholder labels and button labels (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'invoice_qr_bill_dispatch' => [
        'body' => 'Hello {{1}}, your invoice {{2}} for {{3}}, due on {{4}}, is attached. Thank you, {{5}}.',
    ],
    'appointment_reminder' => [
        'body' => 'Hello {{1}}, reminder: {{2}} on {{3}} at {{4}}. Please confirm or ask for a new time.',
    ],
    'order_ready_pickup' => [
        'body' => 'Hello {{1}}, your order {{2}} is ready for pickup. {{3}}',
    ],
    'otp_verification' => [
        'body' => '{{1}} is your verification code for {{2}}. Do not share this code with anyone.',
    ],
    'placeholders' => [
        'customer' => 'Customer',
        'number' => 'Document number',
        'amount' => 'Amount',
        'due_date' => 'Due date',
        'company' => 'Company',
        'title' => 'Appointment',
        'date' => 'Date',
        'time' => 'Time',
        'code' => 'Verification code',
    ],
    'buttons' => [
        'pay_now' => 'Pay now',
        'confirm' => 'Confirm',
        'reschedule' => 'Reschedule',
    ],
];
