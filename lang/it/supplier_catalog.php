<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Elenco recuperato con successo.',
        'loaded' => 'Dati recuperati con successo.',
        'import_queued' => 'Il listino è stato caricato e l’importazione è in corso in background.',
        'import_deleted' => 'L’importazione e il file caricato sono stati eliminati.',
        'rule_saved' => 'La regola di sconto è stata salvata e gli articoli del fornitore vengono ricalcolati.',
        'rule_deleted' => 'La regola di sconto è stata eliminata e gli articoli del fornitore vengono ricalcolati.',
        'item_promoted' => 'L’articolo è stato promosso a nuovo prodotto.',
        'item_linked' => 'L’articolo è stato collegato a un prodotto esistente.',
        'comparison_ready' => 'Il confronto prezzi è pronto.',
        'purchase_orders_created' => 'Le bozze degli ordini d’acquisto sono state create.',
        'margins_recalculated' => 'I prezzi di vendita sono stati ricalcolati.',
        'etim_mapping_saved' => 'La mappatura della classe ETIM è stata salvata.',
        'etim_mapping_deleted' => 'La mappatura della classe ETIM è stata eliminata.',
        'etim_mappings_applied' => 'Le mappature sono state applicate ai prodotti promossi.',
        'origin_status_saved' => 'I dati di origine sono stati salvati.',
        'origin_status_deleted' => 'I dati di origine sono stati eliminati.',
        'origin_document_saved' => 'La prova di origine è stata salvata.',
        'origin_document_deleted' => 'La prova di origine è stata eliminata.',
        'origin_file_missing' => 'Nessuna scansione è allegata a questa prova di origine.',
    ],
    'errors' => [
        'file_unreadable' => 'Il listino caricato non può essere letto.',
        'supplier_not_found' => 'Il fornitore non esiste nell’azienda attiva.',
        'import_in_progress' => 'L’importazione è ancora in corso e non può essere eliminata.',
        'format_not_resolved' => 'Non è stato possibile determinare il formato del listino.',
        'invalid_xml' => 'Il listino XML non è valido: :detail',
        'missing_sku_column' => 'Il listino non ha una colonna per il codice articolo del fornitore.',
        'missing_price_column' => 'Il listino non ha una colonna prezzo.',
        'item_not_found' => 'Un articolo del catalogo non esiste nell’azienda attiva.',
        'source_not_found' => 'Il documento di origine delle righe materiale non è stato trovato.',
        'no_material_lines' => 'Aggiungi almeno una riga materiale o scegli un documento di origine.',
        'exchange_rate_missing' => 'Non esiste un tasso di cambio per la valuta :currency.',
    ],
    'origin_document_types' => [
        'eur1' => 'Certificato EUR.1',
        'rex_declaration' => 'Dichiarazione REX',
        'approved_exporter' => 'Autorizzazione di esportatore autorizzato',
    ],
    'notification' => [
        'origin_expiring' => [
            'subject' => 'Prova di origine in scadenza',
            'body' => 'Il documento :type :number scade il :date (tra :days giorni): dopo tale data il dazio preferenziale non vale più nel confronto del costo reso.',
        ],
        'origin_expiry_day' => [
            'subject' => 'Prova di origine in scadenza oggi',
            'body' => 'Il documento :type :number scade oggi (:date).',
        ],
        'origin_expired' => [
            'subject' => 'Prova di origine scaduta',
            'body' => 'Il documento :type :number è scaduto il :date: nel confronto del costo reso vale il dazio ordinario finché non viene registrata una nuova prova.',
        ],
    ],
];
