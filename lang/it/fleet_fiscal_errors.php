<?php

declare(strict_types=1);

return [
    'fiscal' => [
        'aci_tariff_missing' => 'Manca la tariffa ACI al km del veicolo: inseriscila sul veicolo o nella tabella delle tariffe ACI.',
        'co2_missing' => 'Mancano le emissioni di CO2 del veicolo: servono per le assegnazioni precedenti al 2025.',
        'purchase_price_missing' => 'Manca il prezzo di acquisto al netto dell\'IVA del veicolo.',
    ],
    'expense' => [
        'duplicate_reference' => 'Il riferimento :reference è già registrato.',
        'amount_required' => 'Inserisci l\'importo lordo o l\'importo netto.',
        'amounts_mismatch' => 'Netto più IVA deve essere uguale al lordo.',
        'amounts_negative' => 'Netto e IVA non possono essere negativi.',
        'invoice_missing' => 'La fattura passiva non esiste in questa azienda.',
    ],
    'csv' => [
        'empty' => 'Il file è vuoto.',
        'no_rows' => 'Il file non contiene righe di dati.',
        'missing_column' => 'La colonna ":column" non è stata trovata: associala a una colonna del file.',
        'unknown_column' => 'La colonna associata ":column" non esiste nel file.',
        'unknown_provider' => 'Fornitore ":provider" sconosciuto.',
        'unreadable' => 'Il file non può essere letto.',
        'row_date' => 'Data non valida ":value".',
        'row_plate' => 'Nessun veicolo con targa ":plate".',
        'row_product' => 'Il prodotto ":product" non è un carburante né una ricarica.',
        'row_amount' => 'L\'importo manca o non è un numero.',
    ],
    'fringe' => [
        'period_format' => 'Il periodo deve essere nel formato AAAA-MM.',
    ],
    'payroll' => [
        'no_benefit' => 'Nessun benefit imponibile dopo il contributo del dipendente.',
        'no_employee' => 'L\'assegnazione non ha un dipendente: il benefit non può andare in paga.',
    ],
    'assign' => [
        'employee_required' => 'Un veicolo ad uso promiscuo va assegnato a un dipendente.',
        'withholding_negative' => 'La trattenuta del dipendente non può essere negativa.',
        'effective_before_start' => 'La data di decorrenza deve essere successiva all\'inizio dell\'assegnazione in corso (:date).',
    ],
    'pool' => [
        'not_pool' => 'Si può prenotare solo un veicolo del pool.',
        'end_before_start' => 'La fine deve essere successiva all\'inizio.',
        'overlap' => 'Il veicolo è già prenotato da :from a :to.',
        'cannot_start' => 'Una prenotazione in stato :status non può essere avviata.',
        'cannot_complete' => 'Una prenotazione in stato :status non può essere chiusa.',
        'cannot_cancel' => 'Una prenotazione in stato :status non può essere annullata.',
        'start_odometer_required' => 'Inserisci il contachilometri alla partenza: la prenotazione non è mai stata avviata.',
        'end_odometer_low' => 'Il contachilometri al rientro non può essere inferiore a quello alla partenza (:start km).',
    ],
];
