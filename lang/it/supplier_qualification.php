<?php

declare(strict_types=1);

return [
    'errors' => [
        'purchase_order_blocked' => "L'ordine di acquisto non può essere approvato o emesso: il fornitore ha documenti di conformità bloccanti non validi: :documents. Rinnova i documenti o richiedi uno sblocco d'emergenza.",
        'payment_blocked' => 'Il pagamento non può essere autorizzato o esportato: il fornitore ha documenti di conformità bloccanti non validi: :documents. Rinnova i documenti o richiedi uno sblocco d\'emergenza.',
        'payment_blocked_certificates' => "Il pagamento non può essere autorizzato o esportato: l'archivio certificati del fornitore non soddisfa i requisiti di pagamento: :documents. Rinnovi i certificati o richieda uno sblocco tracciato.",
        'override_reason_required' => "Per concedere uno sblocco d'emergenza serve un motivo.",
        'override_expiry_in_past' => 'La scadenza dello sblocco deve essere nel futuro.',
        'override_expiry_too_far' => 'Uno sblocco non può durare più di :days giorni.',
        'override_already_revoked' => 'Questo sblocco è già stato revocato.',
        'invalid_code' => 'Il codice o il link non è valido o è scaduto. Richiedi un nuovo codice.',
        'invalid_second_factor' => 'Il codice del secondo fattore non è valido o è scaduto.',
        'account_suspended' => 'Questo account è sospeso. Contatta il tuo cliente.',
        'portal_credentials_required' => 'Serve un token fornitore o un token di sessione bearer.',
        'portal_token_invalid' => 'Il token del fornitore non è valido o è scaduto.',
        'portal_session_invalid' => "La sessione non è valida, è scaduta oppure l'account è sospeso.",
        'portal_user_required' => 'Questa azione richiede un accesso personale al portale fornitori.',
        'portal_user_admin_required' => "Solo i proprietari e gli amministratori dell'organizzazione possono gestirne gli utenti.",
        'only_owner_manages_owners' => 'Solo un proprietario può invitare, modificare o sospendere un proprietario.',
        'portal_user_exists' => 'Esiste già un utente con questa email per questo fornitore.',
        'portal_user_not_invited' => "Questo utente ha già effettuato l'accesso: nessun invito in sospeso.",
        'portal_user_already_suspended' => 'Questo utente è già sospeso.',
        'portal_user_not_suspended' => 'Questo utente non è sospeso.',
        'cannot_suspend_yourself' => 'Non puoi sospendere te stesso.',
        'last_owner' => "L'organizzazione deve mantenere almeno un proprietario attivo.",
        'two_factor_already_enabled' => 'Il secondo fattore è già attivo.',
        'two_factor_not_enabled' => 'Il secondo fattore non è attivo.',
        'two_factor_code_not_by_email' => "Il secondo fattore di questo utente è un'app di autenticazione: usa il suo codice.",
    ],
    'payment_reasons' => [
        'certification_missing' => 'certificato mancante',
        'certification_expired' => 'certificato scaduto',
        'certification_rejected' => 'certificato rifiutato',
        'supplier_blacklisted' => 'fornitore in blacklist',
        'supplier_suspended' => 'fornitore sospeso',
    ],
    'reasons' => [
        'missing' => 'mancante',
        'rejected' => 'rifiutato',
        'expired' => 'scaduto',
    ],
    'documents' => [
        'DURC' => 'DURC (documento unico di regolarità contributiva)',
        'VISURA_CAMERALE' => 'Visura camerale (CCIAA)',
        'ANTIMAFIA' => 'Certificazione antimafia',
        'DVR_POS' => 'DVR e POS (valutazione dei rischi e piano operativo di sicurezza)',
        'SOA' => 'Attestazione di qualificazione SOA',
        'F24_RITENUTE_APPALTI' => 'F24 versamento ritenute fiscali negli appalti',
        'POLIZZA_RCT_RCO' => 'Polizza RCT/RCO',
        'UID_EXTRACT' => 'Estratto del registro UID',
        'HANDELSREGISTER_EXTRACT' => 'Estratto del registro di commercio',
        'SOCIAL_INSURANCE_CH' => 'Conformità assicurazioni sociali (AVS/SUVA)',
        'BETREIBUNGSAUSZUG' => "Estratto dell'Ufficio esecuzioni e fallimenti (Betreibungsauszug)",
        'AVS_AI_IPG' => 'Attestato AVS/AI/IPG',
        'SUVA_LAINF' => 'Attestato SUVA/LAINF (assicurazione infortuni)',
        'LPP_PENSION' => 'Attestato LPP (previdenza professionale)',
        'POSTING_DECLARATION' => 'Dichiarazione di distacco dei lavoratori (LDist/EntsG)',
        'PROFESSIONAL_LIABILITY_CH' => 'Polizza RC professionale',
        'INSURANCE_RC' => 'Certificato assicurativo di responsabilità civile',
        'ISO_9001' => 'Certificato ISO 9001 (gestione della qualità)',
        'ISO_14001' => 'Certificato ISO 14001 (gestione ambientale)',
        'ISO_45001' => 'Certificato ISO 45001 (salute e sicurezza sul lavoro)',
    ],
    'mail' => [
        'login' => [
            'subject' => 'Il tuo codice di accesso al portale fornitori',
            'body' => 'Ciao :name, usa questo codice per accedere al portale fornitori. È valido :minutes minuti e funziona una sola volta.',
        ],
        'invitation' => [
            'subject' => 'Sei stato invitato al portale fornitori di :supplier',
            'body' => 'Ciao :name, sei stato invitato al portale fornitori. Usa questo codice per il primo accesso. È valido :minutes minuti e funziona una sola volta.',
        ],
        'second_factor' => [
            'subject' => 'Il tuo codice del secondo fattore per il portale fornitori',
            'body' => "Ciao :name, usa questo codice per completare l'accesso. È valido :minutes minuti e funziona una sola volta.",
        ],
        'enable_two_factor' => [
            'subject' => 'Conferma il secondo fattore del portale fornitori',
            'body' => 'Ciao :name, usa questo codice per confermare la modifica del tuo secondo fattore. È valido :minutes minuti e funziona una sola volta.',
        ],
        'link_line' => 'Oppure apri questo link per accedere subito:',
        'ignore_line' => 'Se non hai richiesto questa email, puoi ignorarla.',
    ],
    'notification' => [
        'expiring' => [
            'subject' => 'Documento in scadenza: :supplier',
            'body' => 'Il documento ":document" del fornitore :supplier scade il :date (tra :days giorni).',
        ],
        'expiry_day' => [
            'subject' => 'Documento in scadenza oggi: :supplier',
            'body' => 'Il documento ":document" del fornitore :supplier scade oggi (:date).',
        ],
        'expired' => [
            'subject' => 'Documento scaduto: :supplier',
            'body' => 'Il documento ":document" del fornitore :supplier è scaduto il :date.',
        ],
        'blocking_line' => 'Questo documento è bloccante: ordini di acquisto e pagamenti al fornitore restano fermi finché non è valido.',
    ],
    'portal_notification' => [
        'expiring' => [
            'subject' => 'Il tuo documento ":document" sta per scadere',
            'body' => 'Il documento ":document" di :company scade il :date (tra :days giorni).',
        ],
        'expiry_day' => [
            'subject' => 'Il tuo documento ":document" scade oggi',
            'body' => 'Il documento ":document" di :company scade oggi (:date).',
        ],
        'expired' => [
            'subject' => 'Il tuo documento ":document" è scaduto',
            'body' => 'Il documento ":document" di :company è scaduto il :date.',
        ],
        'blocking_line' => 'Finché questo documento non è valido, il tuo cliente non può inviarti ordini di acquisto né pagare le tue fatture.',
        'action_line' => 'Carica il documento rinnovato nel portale fornitori, sezione Dossier di conformità.',
    ],
];
