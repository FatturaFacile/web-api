<?php

declare(strict_types=1);

return [
    'messages' => [
        'linking_created' => 'L\'assistente vocale è stato collegato.',
        'linking_updated' => 'Le impostazioni dell\'assistente vocale sono state salvate.',
        'linking_revoked' => 'L\'assistente vocale è stato scollegato.',
        'pin_saved' => 'Il PIN vocale è stato salvato.',
        'pin_reset' => 'Il PIN vocale è stato rimosso. Imposta un nuovo PIN per usare i comandi protetti.',
        'pairing_created' => 'Codice di abbinamento creato. È valido per dieci minuti.',
        'pairing_redeemed' => 'Il dispositivo è stato abbinato.',
        'oauth_authorized' => 'Il collegamento dell\'account è stato approvato.',
    ],
    'errors' => [
        'pin_format' => 'Il PIN vocale deve essere composto da :min a :max cifre.',
        'pin_mismatch' => 'I due PIN non coincidono.',
        'pin_owner_only' => 'Solo il titolare del collegamento può impostare il PIN vocale.',
        'unknown_intent' => 'L\'intento vocale ":intent" non esiste.',
        'not_your_linking' => 'Questo assistente vocale appartiene a un altro utente.',
        'not_your_log' => 'Questo comando vocale appartiene a un altro utente.',
        'oauth_client_title' => 'Collegamento account rifiutato',
        'oauth_client' => 'Il client o l\'URI di reindirizzamento non sono registrati, oppure il client richiede PKCE.',
        'oauth_invalid_grant' => 'Il codice di autorizzazione o il refresh token non è valido o è scaduto.',
        'pairing_title' => 'Abbinamento rifiutato',
        'pairing_invalid' => 'Il codice di abbinamento non è valido o è scaduto.',
        'token_title' => 'Token vocale rifiutato',
        'token_invalid' => 'Il token di accesso vocale non è valido, è scaduto o è stato revocato.',
        'stt_title' => 'Riconoscimento vocale non riuscito',
        'stt_empty' => 'Nessun parlato riconosciuto nell\'audio.',
        'stt_not_configured' => 'Nessun provider di trascrizione vocale è configurato.',
        'stt_rejected' => 'Il provider di trascrizione ha rifiutato l\'audio.',
        'stt_unreachable' => 'Il provider di trascrizione non è raggiungibile.',
    ],
];
