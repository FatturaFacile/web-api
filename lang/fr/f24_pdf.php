<?php

declare(strict_types=1);

return [
    'title' => 'Récapitulatif de paiement F24',
    'notice' => 'Document de travail, non valable pour le paiement : payez avec le fichier télématique ou le formulaire officiel de l’Agenzia delle Entrate.',
    'taxpayer' => 'Contribuable',
    'fiscal_code' => 'Code fiscal',
    'name' => 'Nom',
    'payment_date' => 'Date de paiement',
    'status' => 'Statut',
    'tax_code' => 'Code tribut',
    'institution' => 'Organisme',
    'reference' => 'Référence',
    'period' => 'Période',
    'debit' => 'Débit',
    'credit' => 'Crédit',
    'section_total' => 'Total de la section',
    'total_debit' => 'Total débit',
    'total_credit' => 'Total crédit',
    'total_payable' => 'Total à verser',
    'statuses' => [
        'draft' => 'Brouillon',
        'validated' => 'Validé',
        'generated' => 'Fichier généré',
        'paid' => 'Payé',
    ],
    'sections' => [
        'erario' => 'Trésor',
        'inps' => 'INPS',
        'regioni' => 'Régions et collectivités locales',
        'imu' => 'IMU et impôts locaux',
        'inail' => 'INAIL',
    ],
];
