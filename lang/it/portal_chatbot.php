<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Record recuperati con successo.',
        'loaded' => 'Caricato con successo.',
        'session_started' => 'Sessione di chat avviata.',
        'message_sent' => 'Messaggio elaborato.',
        'handoff_requested' => 'È stato richiesto un operatore del servizio clienti.',
        'rated' => 'Grazie per il tuo feedback.',
        'payment_started' => 'Pagina di pagamento aperta.',
        'handoff_claimed' => 'Passaggio preso in carico.',
        'reply_sent' => 'Risposta inviata al cliente.',
        'handoff_resolved' => 'Passaggio risolto.',
        'channel_saved' => 'Canale di chat salvato.',
        'channel_deleted' => 'Canale di chat rimosso.',
        'document_saved' => 'Documento di conoscenza indicizzato.',
        'document_deleted' => 'Documento di conoscenza rimosso.',
        'reindexed' => 'Base di conoscenza reindicizzata.',
    ],

    'errors' => [
        'unauthenticated' => 'Accedi al portale per usare l’assistente.',
        'channel_unavailable' => 'L’assistente non è disponibile su questo canale.',
        'session_closed' => 'Questa conversazione è chiusa. Avviane una nuova.',
        'handoff_resolved' => 'Questo passaggio è già risolto.',
        'handoff_claimed' => 'Un altro operatore ha già preso in carico questo passaggio.',
        'nothing_to_pay' => 'Non resta nulla da pagare su questa fattura.',
        'customer_only' => 'Questa azione è riservata ai clienti autenticati.',
        'rate_limited' => 'Stai inviando messaggi troppo velocemente. Attendi un momento.',
        'unknown_role' => 'La matrice degli strumenti può nominare solo i ruoli customer, supplier e guest.',
        'default_locale_disabled' => 'La lingua predefinita deve essere tra le lingue abilitate.',
    ],

    'persona' => ['default_name' => 'Fatti'],

    'greeting' => [
        'customer' => 'Buongiorno, sono :name, il tuo assistente. Posso controllare ordini e spedizioni, fatture e pagamenti, giacenze e prezzi, aprire una richiesta di assistenza o di reso, fissare un appuntamento o rispondere con i nostri manuali e le FAQ. Come posso aiutarti?',
        'supplier' => 'Buongiorno, sono :name, il tuo assistente. Posso controllare i tuoi ordini d’acquisto e le consegne, le fatture e lo stato dei pagamenti, aprire una richiesta, fissare un appuntamento o rispondere dalla nostra documentazione. Come posso aiutarti?',
        'guest' => 'Buongiorno, sono :name, l’assistente virtuale. Posso rispondere a domande su prodotti, garanzia e servizi e verificare giacenze e prezzi di listino. Per vedere ordini o fatture accedi al portale.',
    ],

    'system_prompt' => 'Sei :name, l’assistente clienti dell’azienda. Tono: :tone. L’utente è un :role. Rispondi solo con i risultati degli strumenti; non inventare mai importi, sconti, quantità a magazzino, date o stati. Non chiedere identificativi all’utente e non passare mai a uno strumento identificativi di cliente, fornitore o azienda: il sistema sa chi è autenticato. Se non puoi aiutare, proponi il passaggio a un operatore umano.',

    'reply' => [
        'login_required' => 'Per vedere queste informazioni accedi al portale. Come visitatore posso rispondere su prodotti e garanzia e verificare giacenze e prezzi di listino.',
        'not_understood' => 'Non ho capito bene. Puoi chiedermi di ordini e spedizioni, fatture, giacenze e prezzi, richieste di assistenza, appuntamenti o documentazione dei prodotti, oppure chiedere un operatore umano.',
        'blocked' => 'Non posso aiutarti con questa richiesta. Puoi chiedermi dei tuoi ordini, fatture, giacenze, appuntamenti o della nostra documentazione.',
        'tool_failed' => 'Al momento non riesco a recuperare questa informazione. Passo la conversazione a un operatore del servizio clienti.',
        'cannot_confirm' => 'Non posso confermare questa cifra con i dati che ho. Un collega del servizio clienti la verificherà per te.',
        'orders_none' => 'Non ho trovato ordini corrispondenti a ":reference" sul tuo conto.',
        'orders' => 'Ho trovato :count ordine/i. L’ultimo è :order, stato :status, totale :total, consegna prevista :eta.',
        'orders_tracking' => 'L’ordine :order è :status, totale :total. Corriere :carrier, codice di tracking :tracking, consegna prevista :eta.',
        'stock_none' => 'Non ho trovato articoli attivi corrispondenti a ":sku".',
        'stock' => ':name (:sku): :available pezzi disponibili, prezzo :price.',
        'stock_out' => ':name (:sku) è attualmente esaurito. Prezzo :price.',
        'stock_untracked' => ':name (:sku): prezzo :price. La disponibilità non è gestita per questo articolo.',
        'invoices_none' => 'Non ho trovato fatture corrispondenti a ":reference" sul tuo conto.',
        'invoices' => 'Ho trovato :count fattura/e; saldo aperto di quelle elencate :balance. La prima: :invoice, scadenza :due, stato :status.',
        'ticket_missing' => 'Per aprire una richiesta mi servono un oggetto breve e la descrizione del problema.',
        'ticket_created' => 'Ho aperto la richiesta :ticket (:category). Il nostro team ti ricontatterà.',
        'appointment_unavailable' => 'Non posso fissare appuntamenti per questo conto. Contatta il servizio clienti.',
        'appointment_slots' => 'Slot liberi: :slots. Dimmi giorno e ora che preferisci, ad esempio 2026-12-03 10:00.',
        'appointment_taken' => 'Quello slot non è più libero. Slot liberi: :slots.',
        'appointment_none' => 'Al momento non ci sono slot liberi nel periodo prenotabile.',
        'appointment_booked' => 'Appuntamento :number fissato per :when.',
        'docs_none' => 'Non ho trovato nulla in merito nella nostra documentazione. Posso passarti a un operatore del servizio clienti.',
        'docs_found' => 'Da :source: :excerpt',
    ],

    'handoff' => [
        'queued' => 'Ho chiesto a un operatore del servizio clienti di unirsi. Ti risponderà qui il prima possibile; gli ho passato un riepilogo così non devi ripetere tutto.',
        'offline' => 'Il servizio clienti è al momento chiuso. Ho messo in coda la tua richiesta con un riepilogo; un operatore ti risponderà qui all’apertura.',
        'operator_joined' => 'Un operatore del servizio clienti si è unito alla conversazione.',
        'resolved' => 'L’operatore ha chiuso questa conversazione. Puoi avviarne una nuova in qualsiasi momento.',
        'ticket_title' => 'Passaggio dalla chat al servizio clienti (:reason)',
    ],

    'appointment' => [
        'default_title' => 'Appuntamento fissato dalla chat del portale',
        'booked_by_bot' => 'Fissato tramite l’assistente del portale.',
    ],

    'status' => [
        'confirmed' => 'confermato',
        'processing' => 'in lavorazione',
        'shipped' => 'spedito',
        'delivered' => 'consegnato',
        'cancelled' => 'annullato',
        'completed' => 'completato',
        'unpaid' => 'da pagare',
        'partial' => 'parzialmente pagata',
        'paid' => 'pagata',
        'overdue' => 'scaduta',
    ],

    'lexicon' => [
        'stock_cues' => ['disponibili', 'disponibile', 'in magazzino', 'pezzi', 'pz', 'unità'],
        'statuses' => [
            'confirmed' => ['confermato', 'confermata'],
            'processing' => ['in lavorazione', 'in elaborazione'],
            'shipped' => ['spedito', 'spedita'],
            'delivered' => ['consegnato', 'consegnata'],
            'cancelled' => ['annullato', 'annullata'],
            'completed' => ['completato', 'completata'],
            'unpaid' => ['da pagare', 'non pagata', 'non pagato'],
            'partial' => ['parzialmente pagata', 'parzialmente pagato'],
            'paid' => ['pagata', 'pagato'],
            'overdue' => ['scaduta', 'scaduto'],
        ],
    ],
];
