<?php

declare(strict_types=1);

return [
    'messages' => [
        'bundle' => 'Bundle delle traduzioni caricato.',
        'entries' => 'Voci del dizionario caricate.',
        'saved' => 'Traduzioni salvate.',
        'reset' => 'Traduzioni ripristinate al valore di sistema.',
        'import_preview' => 'Anteprima dell’importazione: nulla è stato salvato.',
        'import_committed' => 'Traduzioni importate.',
        'presets' => 'Preset terminologici caricati.',
        'preset_preview' => 'Anteprima del preset caricata.',
        'preset_applied' => 'Preset terminologico applicato.',
        'preset_rolled_back' => 'Preset terminologico annullato.',
    ],
    'validation' => [
        'reset_scope' => 'Scegli le chiavi, un ambito di modulo o tutte le personalizzazioni da ripristinare.',
    ],
    'errors' => [
        'unknown_locale_title' => 'Lingua sconosciuta',
        'unknown_locale' => 'La lingua :locale non è supportata. Usa it-CH, it-IT, de-CH, fr-CH o en-US.',
        'metadata_forbidden_title' => 'Metadati non disponibili',
        'metadata_forbidden' => 'Solo gli amministratori dell’azienda possono leggere i metadati delle traduzioni.',
        'invalid_override_title' => 'Traduzione non valida',
        'unsupported_locale' => 'La lingua :locale non può essere personalizzata.',
        'import_invalid_title' => 'File di importazione non valido',
        'import_unreadable' => 'Impossibile leggere il file caricato.',
        'import_invalid' => 'Il file non può essere importato (:reason).',
        'fiscal_protected_title' => 'Testo di legge',
        'fiscal_protected' => 'Un testo di legge dei documenti ufficiali non può essere personalizzato.',
        'fiscal_acknowledgement_required' => 'Il testo :key è un’etichetta fiscale: conferma l’avviso fiscale per personalizzarlo.',
        'rejected_title' => 'Traduzioni rifiutate',
        'rejected' => ':count traduzioni sono state rifiutate e nulla è stato salvato.',
        'preset_not_found_title' => 'Preset non trovato',
    ],
];
