<?php

declare(strict_types=1);

return [
    'time_bank' => [
        'opening_exists' => 'Le solde initial de cet employé a déjà été enregistré.',
        'zero_minutes' => 'Le montant ne peut pas être nul.',
        'insufficient_balance' => 'Le solde de la banque d\'heures ne couvre pas le congé demandé.',
    ],
    'payroll' => [
        'qr_iban_invalid' => 'L\'IBAN QR n\'est pas valide : il exige une somme de contrôle correcte et un IID de 30000 à 31999.',
    ],
    'employee_status' => [
        'invalid_transition' => 'L\'employé ne peut pas passer de « :from » à « :to ».',
        'end_before_start' => 'La fin de la période ne peut pas précéder son début.',
    ],
    'permit' => [
        'not_for_eu_citizen' => 'Aucun permis de séjour n\'est enregistré pour un citoyen UE/EEE/suisse.',
    ],
    'document' => [
        'history_immutable' => 'L\'historique des versions d\'un contrat, d\'un avenant ou d\'une fiche de paie ne peut pas être supprimé.',
        'not_versioned_type' => 'Seuls les contrats, avenants et fiches de paie ont des versions.',
        'not_latest_version' => 'Seule la dernière version d\'un document peut être remplacée.',
    ],
];
