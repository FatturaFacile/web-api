<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Elenco recuperato con successo.',
        'loaded' => 'Dati recuperati con successo.',
        'determined' => 'Il trattamento fiscale è stato determinato.',
        'split_calculated' => 'Lo scorporo pro rata è stato calcolato.',
        'transaction_recorded' => 'L\'operazione transfrontaliera è stata registrata.',
        'interval_saved' => 'L\'intervallo di aliquota è stato salvato.',
        'interval_deleted' => 'L\'intervallo di aliquota è stato eliminato.',
        'settings_saved' => 'Le impostazioni transfrontaliere sono state salvate.',
        'rates_stored' => 'I tassi di cambio sono stati salvati.',
        'return_compiled' => 'La dichiarazione è stata compilata.',
        'xml_exported' => 'Il file XML è stato esportato.',
        'return_submitted' => 'La dichiarazione è stata contrassegnata come presentata.',
    ],

    'errors' => [
        'invalid_amount' => 'L\'importo ":value" non è valido.',
        'invalid_rate' => 'L\'aliquota ":value" non è valida.',
        'invalid_period' => 'Il periodo dal :from al :to non è valido.',
        'no_rule_matched' => 'Nessuna regola della matrice decisionale corrisponde a questa operazione (venditore :seller, destinazione :ship_to, acquirente :buyer).',
        'no_strategy' => 'Nessuna strategia di conformità supporta un venditore in :seller.',
        'decision_matrix_empty' => 'La matrice decisionale non ha regole attive.',
        'vat_code_not_found' => 'Il codice IVA :code non esiste.',
        'rule_without_vat_code' => 'La regola :rule ha un\'aliquota fissa ma nessun codice IVA.',
        'no_vat_code_for_country' => 'Non esiste un codice IVA di categoria :category per :country.',
        'no_rate_for_date' => 'Nessuna aliquota è valida il :date: lo storico delle aliquote ha un vuoto.',
        'exchange_rate_missing' => 'Nessun tasso BCE per :currency è disponibile il :date o nella settimana precedente.',
        'not_cross_border' => 'Venditore e destinazione sono entrambi in :country: la riga non è una cessione transfrontaliera.',
        'invalid_quarter' => 'Il trimestre ":quarter" non è valido (usare da AAAA-Q1 ad AAAA-Q4).',
        'return_locked' => 'La dichiarazione di :quarter è già stata presentata e non può essere compilata di nuovo.',
        'return_not_found' => 'La dichiarazione non è stata trovata.',
        'return_not_ready' => 'La dichiarazione di :quarter non ha righe da esportare: compilarla prima.',
        'return_not_exported' => 'La dichiarazione di :quarter deve essere esportata prima di essere contrassegnata come presentata.',
        'xml_not_exported' => 'La dichiarazione di :quarter non ha un file XML esportato.',
        'identification_number_missing' => 'Manca il numero di identificazione IVA dell\'azienda: inserirlo nelle impostazioni transfrontaliere.',
        'xsd_missing' => 'Manca il file dello schema della dichiarazione OSS / IOSS.',
        'oss_xml_invalid' => 'L\'XML non corrisponde allo schema (:count errori, il primo: :first).',
        'interval_not_found' => 'L\'intervallo di aliquota non è stato trovato.',
        'interval_overlap' => 'L\'intervallo si sovrappone all\'intervallo esistente dal :from al :to.',
        'global_reference_read_only' => 'Le aliquote di riferimento globali sono di sola lettura: modificare la copia dell\'azienda.',
    ],
];
