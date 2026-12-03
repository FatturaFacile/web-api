<?php

declare(strict_types=1);

/**
 * Default message templates of a new messaging account: body texts, placeholder labels and button labels (Mod 143).
 *
 * @return array<string, mixed>
 */
return [
    'invoice_qr_bill_dispatch' => [
        'body' => 'Bonjour {{1}}, vous trouverez en pièce jointe votre facture {{2}} de {{3}}, échéance le {{4}}. Merci, {{5}}.',
    ],
    'appointment_reminder' => [
        'body' => 'Bonjour {{1}}, rappel : {{2}} le {{3}} à {{4}}. Merci de confirmer ou de demander un autre horaire.',
    ],
    'order_ready_pickup' => [
        'body' => 'Bonjour {{1}}, votre commande {{2}} est prête à être retirée. {{3}}',
    ],
    'otp_verification' => [
        'body' => '{{1}} est votre code de vérification pour {{2}}. Ne le communiquez à personne.',
    ],
    'placeholders' => [
        'customer' => 'Client',
        'number' => 'Numéro du document',
        'amount' => 'Montant',
        'due_date' => 'Échéance',
        'company' => 'Entreprise',
        'title' => 'Rendez-vous',
        'date' => 'Date',
        'time' => 'Heure',
        'code' => 'Code de vérification',
    ],
    'buttons' => [
        'pay_now' => 'Payer',
        'confirm' => 'Confirmer',
        'reschedule' => 'Reporter',
    ],
];
