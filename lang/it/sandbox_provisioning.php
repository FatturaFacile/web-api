<?php

declare(strict_types=1);

/**
 * Messaggi dell'API di provisioning di sandbox e demo del tenant (Mod 105). I testi delle schermate demo sono righe di demo_ui_contents, non di questo file.
 *
 * @return array<string, mixed>
 */
return [
    'errors' => [
        'title' => 'Richiesta sandbox rifiutata',
        'production_tenant' => 'Questa azione non è consentita su un tenant di produzione.',
        'not_a_sandbox' => 'Il tenant attivo non è un ambiente sandbox o demo.',
        'unknown_blueprint' => 'Il profilo demo ":code" non esiste.',
        'cannot_reset' => 'La sandbox non può essere reimpostata ora: è ancora in preparazione, è scaduta o è stata eliminata.',
        'not_ready' => 'L\'ambiente non è ancora pronto.',
        'invalid_access_token' => 'Il token di accesso di questo ambiente demo manca o non è corretto.',
        'unknown_persona' => 'Il ruolo ":persona" non è disponibile in questo ambiente.',
        'not_a_member' => 'Non sei membro di questa sandbox.',
        'source_not_cloneable' => 'Questo tenant non può essere clonato: non esiste oppure è a sua volta una sandbox.',
        'snapshot_missing' => 'Lo snapshot demo ":code" non è disponibile.',
    ],
    'messages' => [
        'launched' => 'L\'ambiente demo è in preparazione.',
        'clone_opened' => 'La sandbox di collaudo è in preparazione.',
        'reset' => 'La sandbox è stata riportata allo stato iniziale.',
        'purged' => 'La sandbox è stata eliminata.',
    ],
];
