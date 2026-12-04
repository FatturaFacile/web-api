<?php

declare(strict_types=1);

use Modules\AiOrchestrator\Domain\Services\AiPrivacyGuardrailMiddleware;
use Modules\AiOrchestrator\Domain\Services\PiiRedactionVault;

/**
 * The PII guardrail (Mod 119): deterministic detection of the Swiss and Italian identifiers, reversible placeholders, exact restoration.
 */
function guardrailRedact(string $text, array $entities = []): array
{
    $vault = new PiiRedactionVault;
    $guardrail = new AiPrivacyGuardrailMiddleware;

    return [$guardrail->redact($text, $vault, $entities), $vault, $guardrail];
}

test('a Swiss AHV number becomes a placeholder and comes back exactly', function (): void {
    [$redacted, $vault, $guardrail] = guardrailRedact('Lavoratore AHV 756.1234.5678.97 assunto.');

    expect($redacted)->toBe('Lavoratore AHV [AHV_01] assunto.')
        ->and($guardrail->rehydrate($redacted, $vault))->toBe('Lavoratore AHV 756.1234.5678.97 assunto.');
});

test('a number that looks like an AHV but fails the check digit is left alone', function (): void {
    [$redacted] = guardrailRedact('Riferimento 756.1234.5678.90 non valido.');

    expect($redacted)->toBe('Riferimento 756.1234.5678.90 non valido.');
});

test('a Swiss UID with its VAT suffix is one placeholder', function (): void {
    [$redacted, $vault, $guardrail] = guardrailRedact('Fornitore CHE-123.456.789 MWST in Ticino.');

    expect($redacted)->toBe('Fornitore [UID_CH_01] in Ticino.')
        ->and($guardrail->rehydrate($redacted, $vault))->toBe('Fornitore CHE-123.456.789 MWST in Ticino.');
});

test('an Italian Codice Fiscale of a person is replaced', function (): void {
    [$redacted, $vault, $guardrail] = guardrailRedact('Codice RSSMRA85T10A562S del dipendente.');

    expect($redacted)->toBe('Codice [CF_01] del dipendente.')
        ->and($guardrail->rehydrate($redacted, $vault))->toBe('Codice RSSMRA85T10A562S del dipendente.');
});

test('an eleven digit Codice Fiscale of an entity is a CF only next to the words that name it', function (): void {
    [$redacted] = guardrailRedact('Codice fiscale 12345678901 della società.');

    expect($redacted)->toBe('Codice fiscale [CF_01] della società.');
});

test('a Partita IVA is replaced with its IT prefix and bare when the check digit holds', function (): void {
    [$prefixed] = guardrailRedact('P.IVA IT01234567897 registrata.');
    [$bare] = guardrailRedact('Partita IVA 01234567897 registrata.');
    [$notVat] = guardrailRedact('Ordine numero 12345678901 evaso.');

    expect($prefixed)->toBe('P.IVA [PIVA_01] registrata.')
        ->and($bare)->toBe('Partita IVA [PIVA_01] registrata.')
        ->and($notVat)->toBe('Ordine numero 12345678901 evaso.');
});

test('Swiss and Italian IBANs are replaced when the check holds', function (): void {
    [$redacted, $vault, $guardrail] = guardrailRedact('Paga su CH93 0076 2011 6238 5295 7 oppure IT60X0542811101000000123456 entro domani.');

    expect($redacted)->toBe('Paga su [IBAN_01] oppure [IBAN_02] entro domani.')
        ->and($guardrail->rehydrate($redacted, $vault))->toBe('Paga su CH93 0076 2011 6238 5295 7 oppure IT60X0542811101000000123456 entro domani.');
});

test('two IBANs in one sentence are both found even when written with spaces', function (): void {
    [$redacted] = guardrailRedact('CH93 0076 2011 6238 5295 7 e IT60 X054 2811 1010 0000 0123 456 sono i conti.');

    expect($redacted)->toBe('[IBAN_01] e [IBAN_02] sono i conti.');
});

test('a string that only looks like an IBAN is left alone', function (): void {
    [$redacted] = guardrailRedact('Codice ZZ99 1234 5678 9012 3456 non è un conto.');

    expect($redacted)->toBe('Codice ZZ99 1234 5678 9012 3456 non è un conto.');
});

test('e-mail addresses are replaced', function (): void {
    [$redacted, $vault, $guardrail] = guardrailRedact('Scrivi a mario.rossi@example.ch o a info@azienda.it.');

    expect($redacted)->toBe('Scrivi a [EMAIL_01] o a [EMAIL_02].')
        ->and($guardrail->rehydrate($redacted, $vault))->toBe('Scrivi a mario.rossi@example.ch o a info@azienda.it.');
});

test('Swiss and Italian phone numbers are replaced in international and national forms', function (): void {
    [$redacted, $vault, $guardrail] = guardrailRedact('Chiama +41 79 123 45 67, +39 333 1234567 o 079 123 45 67.');

    expect($redacted)->toBe('Chiama [PHONE_01], [PHONE_02] o [PHONE_03].')
        ->and($guardrail->rehydrate($redacted, $vault))->toBe('Chiama +41 79 123 45 67, +39 333 1234567 o 079 123 45 67.');
});

test('the same value always gets the same placeholder, and different values different ones', function (): void {
    [$redacted] = guardrailRedact('A mario@example.ch, poi ancora mario@example.ch e infine anna@example.ch.');

    expect($redacted)->toBe('A [EMAIL_01], poi ancora [EMAIL_01] e infine [EMAIL_02].');
});

test('names and addresses given by the module are replaced, the longest first and without touching other words', function (): void {
    [$redacted, $vault, $guardrail] = guardrailRedact(
        'Rossi Meccanica SA di Lugano deve a Rossi, via Nassa 5; Rossini no.',
        [
            ['type' => 'PERSON', 'value' => 'Rossi'],
            ['type' => 'COMPANY', 'value' => 'Rossi Meccanica SA'],
            ['type' => 'ADDRESS', 'value' => 'via Nassa 5'],
        ],
    );

    expect($redacted)->toBe('[COMPANY_01] di Lugano deve a [PERSON_01], [ADDRESS_01]; Rossini no.')
        ->and($guardrail->rehydrate($redacted, $vault))->toBe('Rossi Meccanica SA di Lugano deve a Rossi, via Nassa 5; Rossini no.');
});

test('every kind of identifier together is restored byte for byte', function (): void {
    $text = 'Cliente Mario Rossi (CF RSSMRA85T10A562S, mario.rossi@example.ch, tel. +41 79 123 45 67) AHV 756.1234.5678.97; '
        .'azienda UID CHE-123.456.789 MWST, P.IVA IT01234567897; IBAN CH93 0076 2011 6238 5295 7 e IT60 X054 2811 1010 0000 0123 456; '
        .'mobile +39 333 1234567 oppure 079 123 45 67.';

    [$redacted, $vault, $guardrail] = guardrailRedact($text, [['type' => 'PERSON', 'value' => 'Mario Rossi']]);

    foreach (['RSSMRA85T10A562S', 'mario.rossi@example.ch', '+41 79 123 45 67', '756.1234.5678.97', 'CHE-123.456.789', 'IT01234567897', 'CH93', 'IT60', '+39 333', '079 123', 'Mario Rossi'] as $secret) {
        expect($redacted)->not->toContain($secret);
    }

    expect($redacted)->toContain('[PERSON_01]')->and($redacted)->toContain('[AHV_01]')->and($redacted)->toContain('[CF_01]')
        ->and($redacted)->toContain('[PIVA_01]')->and($redacted)->toContain('[UID_CH_01]')->and($redacted)->toContain('[IBAN_02]')
        ->and($redacted)->toContain('[EMAIL_01]')->and($redacted)->toContain('[PHONE_03]')
        ->and($guardrail->rehydrate($redacted, $vault))->toBe($text)
        ->and($vault->redactedCount())->toBeGreaterThanOrEqual(11);
});

test('the model may change the case of a placeholder and the value still comes back', function (): void {
    [, $vault, $guardrail] = guardrailRedact('Contatto mario.rossi@example.ch');

    expect($guardrail->rehydrate('Scrivere a [email_01] subito.', $vault))->toBe('Scrivere a mario.rossi@example.ch subito.');
});

test('a placeholder the vault does not know is left as the model wrote it', function (): void {
    [, $vault, $guardrail] = guardrailRedact('Contatto mario.rossi@example.ch');

    expect($guardrail->rehydrate('Il codice [IBAN_07] non esiste.', $vault))->toBe('Il codice [IBAN_07] non esiste.');
});

test('the vault never serialises and shows counts only in a dump', function (): void {
    [, $vault] = guardrailRedact('Contatto mario.rossi@example.ch');

    expect(fn () => serialize($vault))->toThrow(LogicException::class)
        ->and(print_r($vault, true))->not->toContain('mario.rossi');
});

test('a text without personal data is returned untouched', function (): void {
    [$redacted, $vault] = guardrailRedact('Il fatturato del trimestre è cresciuto del 12 per cento.');

    expect($redacted)->toBe('Il fatturato del trimestre è cresciuto del 12 per cento.')->and($vault->isEmpty())->toBeTrue();
});
