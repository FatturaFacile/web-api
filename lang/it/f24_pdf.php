<?php

declare(strict_types=1);

return [
    'title' => 'Prospetto di pagamento F24',
    'notice' => 'Prospetto di lavoro, non valido per il pagamento: paga con il file telematico o con il modello ufficiale dell’Agenzia delle Entrate.',
    'taxpayer' => 'Contribuente',
    'fiscal_code' => 'Codice fiscale',
    'name' => 'Nome',
    'payment_date' => 'Data di pagamento',
    'status' => 'Stato',
    'tax_code' => 'Codice tributo',
    'institution' => 'Ente',
    'reference' => 'Riferimento',
    'period' => 'Periodo',
    'debit' => 'Debito',
    'credit' => 'Credito',
    'section_total' => 'Totale sezione',
    'total_debit' => 'Totale debito',
    'total_credit' => 'Totale credito',
    'total_payable' => 'Totale da versare',
    'statuses' => [
        'draft' => 'Bozza',
        'validated' => 'Validato',
        'generated' => 'File generato',
        'paid' => 'Pagato',
    ],
    'sections' => [
        'erario' => 'Erario',
        'inps' => 'INPS',
        'regioni' => 'Regioni ed enti locali',
        'imu' => 'IMU e altri tributi locali',
        'inail' => 'INAIL',
    ],
];
