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
];
