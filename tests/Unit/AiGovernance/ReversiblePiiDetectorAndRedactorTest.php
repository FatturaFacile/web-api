<?php

declare(strict_types=1);

use Modules\AiGovernance\Domain\Enums\PiiEntityType;
use Modules\AiGovernance\Domain\Enums\RedactionMode;
use Modules\AiGovernance\Domain\Services\PiiChecksums;
use Modules\AiGovernance\Domain\Services\RedactionOptions;
use Modules\AiGovernance\Domain\Services\ReversiblePiiDetectorAndRedactor;

function aigRedactor(): ReversiblePiiDetectorAndRedactor
{
    return new ReversiblePiiDetectorAndRedactor;
}

/**
 * @return list<string>
 */
function aigTypesOf(string $text, ?RedactionOptions $options = null): array
{
    return array_map(static fn ($entity): string => $entity->type->value, aigRedactor()->detect($text, $options ?? new RedactionOptions));
}

test('the IBAN needs its mod 97 check digits and its country length', function (): void {
    expect(PiiChecksums::ibanValid('CH93 0076 2011 6238 5295 7'))->toBeTrue()
        ->and(PiiChecksums::ibanValid('IT60X0542811101000000123456'))->toBeTrue()
        ->and(PiiChecksums::ibanValid('DE89 3704 0044 0532 0130 00'))->toBeTrue()
        ->and(PiiChecksums::ibanValid('CH93 0076 2011 6238 5295 8'))->toBeFalse()
        ->and(PiiChecksums::ibanValid('CH9300762011623852'))->toBeFalse()
        ->and(PiiChecksums::ibanValid('not an iban'))->toBeFalse();

    expect(aigTypesOf('Pay CH93 0076 2011 6238 5295 7 now'))->toBe(['IBAN'])
        ->and(aigTypesOf('Pay CH9300762011623852957.'))->toBe(['IBAN'])
        ->and(aigTypesOf('Order CH93 0076 2011 6238 5295 8 is invalid'))->not->toContain('IBAN');
});

test('an IBAN followed by uppercase words is cut at its country length', function (): void {
    $result = aigRedactor()->redact('IBAN CH93 0076 2011 6238 5295 7 GRAZIE MILLE', new RedactionOptions);

    expect($result->redactedText)->toBe('IBAN [IBAN_1] GRAZIE MILLE');
});

test('the Swiss AVS number needs the 756 prefix and the EAN-13 check digit', function (): void {
    expect(PiiChecksums::avsValid('756.9217.0769.85'))->toBeTrue()
        ->and(PiiChecksums::avsValid('7561234567897'))->toBeTrue()
        ->and(PiiChecksums::avsValid('756.9217.0769.86'))->toBeFalse()
        ->and(PiiChecksums::avsValid('123.9217.0769.85'))->toBeFalse();

    expect(aigTypesOf('AVS 756.9217.0769.85'))->toBe(['AVS'])->and(aigTypesOf('AVS 756.9217.0769.86'))->toBe([]);
});

test('the Swiss UID is found with or without the VAT suffix', function (): void {
    expect(PiiChecksums::uidValid('CHE-116.281.710'))->toBeTrue()->and(PiiChecksums::uidValid('CHE-100.000.006'))->toBeTrue()->and(PiiChecksums::uidValid('CHE-100.000.007'))->toBeFalse();

    $result = aigRedactor()->redact('UID CHE-116.281.710 MWST and CHE-100.000.006', new RedactionOptions);

    expect($result->redactedText)->toBe('UID [UID_1] and [UID_2]');
});

test('the Italian Codice Fiscale and the Partita IVA are validated', function (): void {
    expect(PiiChecksums::codiceFiscaleValid('RSSMRA85T10A562S'))->toBeTrue()->and(PiiChecksums::codiceFiscaleValid('RSSMRA85T10A562X'))->toBeFalse()
        ->and(PiiChecksums::partitaIvaValid('IT01234567897'))->toBeTrue()->and(PiiChecksums::partitaIvaValid('01234567897'))->toBeTrue()->and(PiiChecksums::partitaIvaValid('01234567890'))->toBeFalse();

    expect(aigTypesOf('CF RSSMRA85T10A562S, P.IVA IT01234567897'))->toBe(['CF', 'PIVA'])
        ->and(aigTypesOf('CF RSSMRA85T10A562X'))->toBe([])
        ->and(aigTypesOf('Reference 01234567890'))->toBe([]);
});

test('payment cards pass the Luhn check', function (): void {
    expect(PiiChecksums::luhnValid('4111 1111 1111 1111'))->toBeTrue()->and(PiiChecksums::luhnValid('4111 1111 1111 1112'))->toBeFalse();

    expect(aigTypesOf('Card 4111 1111 1111 1111'))->toBe(['CARD'])->and(aigTypesOf('Card 4111 1111 1111 1112'))->toBe([]);
});

test('emails, phones, dates of birth, IP addresses and street addresses are detected', function (): void {
    $text = 'Write to mario.rossi@example.ch or call +41 79 123 45 67 / 079 123 45 67, born on 15.06.1990, from 192.168.1.10, living at Via Roma 12.';

    expect(aigTypesOf($text))->toBe(['EMAIL', 'PHONE', 'PHONE', 'DOB', 'IP', 'ADDR']);
    expect(aigTypesOf('Invoice of 15.06.1990 total 1.234,50'))->toBe([]);
});

test('names of the tenant dictionary and names after a salutation become person and organisation placeholders', function (): void {
    $options = new RedactionOptions(persons: ['Giulia Bianchi', 'Bianchi Giulia'], organizations: ['Rossi Costruzioni Srl']);
    $result = aigRedactor()->redact('Cliente giulia bianchi di Rossi Costruzioni Srl. Gentile Sig. Mario Verdi e Herr Müller, GmbH Alpha AG.', $options);

    expect($result->redactedText)->toContain('Cliente [PER_1] di [ORG_1].')->toContain('Sig. [PER_2]')->toContain('Herr [PER_3]')->not->toContain('Verdi')->not->toContain('Müller')
        ->and($result->mapping['[PER_1]'])->toBe('giulia bianchi');
});

test('a dictionary name does not match inside a longer word', function (): void {
    expect(aigRedactor()->redact('Marioni and Rossini', new RedactionOptions(persons: ['Mario', 'Rossi']))->redactedText)->toBe('Marioni and Rossini');
});

test('the same value gets the same placeholder inside a text', function (): void {
    $result = aigRedactor()->redact('From CH93 0076 2011 6238 5295 7 to IT60X0542811101000000123456, back to CH9300762011623852957, mail A@x.ch and a@X.ch', new RedactionOptions);

    expect($result->redactedText)->toBe('From [IBAN_1] to [IBAN_2], back to [IBAN_1], mail [EMAIL_1] and [EMAIL_1]')
        ->and($result->counts)->toBe(['IBAN' => 3, 'EMAIL' => 2])->and($result->entityCount())->toBe(5)
        ->and(array_keys($result->mapping))->toBe(['[IBAN_1]', '[IBAN_2]', '[EMAIL_1]']);
});

test('the more specific identifier wins when detections overlap', function (): void {
    $result = aigRedactor()->redact('IBAN CH9300762011623852957', new RedactionOptions);

    expect($result->counts)->toBe(['IBAN' => 1]);
});

test('the re-hydration restores every placeholder form and leaves the unknown ones', function (): void {
    $redactor = aigRedactor();
    $result = $redactor->redact('Pay CH93 0076 2011 6238 5295 7 to mario@example.ch', new RedactionOptions);
    $answer = 'Done: **[IBAN_1]**, \[iban_1\], [ IBAN_1 ], IBAN_1, (EMAIL_1) and [PER_9].';

    expect($redactor->rehydrate($answer, $result->mapping))->toBe('Done: **CH93 0076 2011 6238 5295 7**, CH93 0076 2011 6238 5295 7, CH93 0076 2011 6238 5295 7, CH93 0076 2011 6238 5295 7, (mario@example.ch) and [PER_9].')
        ->and($redactor->rehydrate('Nothing to restore', $result->mapping))->toBe('Nothing to restore')
        ->and($redactor->rehydrate('[IBAN_1]', []))->toBe('[IBAN_1]')
        ->and($redactor->placeholdersIn('[IBAN_1] and [PER_2] and [NOPE_3]'))->toBe(['[IBAN_1]', '[PER_2]']);
});

test('redacting then re-hydrating returns the original text', function (): void {
    $redactor = aigRedactor();
    $options = new RedactionOptions(persons: ['Giulia Bianchi'], organizations: ['Rossi Costruzioni Srl']);
    $text = 'Rossi Costruzioni Srl (IT01234567897) owes Giulia Bianchi: IBAN CH93 0076 2011 6238 5295 7, AVS 756.9217.0769.85, tel +41 79 123 45 67.';
    $result = $redactor->redact($text, $options);

    expect($result->redactedText)->not->toContain('Rossi')->not->toContain('CH93')->and($redactor->rehydrate($result->redactedText, $result->mapping))->toBe($text);
});

test('the balanced mode keeps organisations, addresses, dates of birth and IP addresses readable', function (): void {
    $text = 'Rossi Costruzioni Srl, Via Roma 12, born on 15.06.1990, IP 192.168.1.10, mail a@b.ch';

    expect(aigTypesOf($text, new RedactionOptions(RedactionMode::BALANCED)))->toBe(['EMAIL'])
        ->and(aigTypesOf($text, new RedactionOptions(RedactionMode::STRICT)))->toContain('ORG', 'ADDR', 'DOB', 'IP', 'EMAIL');
});

test('a detector switched off by the tenant is skipped and a custom pattern is applied', function (): void {
    $options = new RedactionOptions(disabledTypes: ['EMAIL'], customPatterns: ['PER' => ['/\bFF-\d{4}\b/']]);
    $result = aigRedactor()->redact('Ticket FF-1234 from a@b.ch', $options);

    expect($result->redactedText)->toBe('Ticket [PER_1] from a@b.ch');
});

test('an invalid custom pattern is ignored instead of breaking the redaction', function (): void {
    $result = aigRedactor()->redact('plain a@b.ch', new RedactionOptions(customPatterns: ['PER' => ['/(unclosed']]));

    expect($result->redactedText)->toBe('plain [EMAIL_1]');
});

test('an empty text and a text without personal data are returned unchanged', function (): void {
    expect(aigRedactor()->redact('', new RedactionOptions)->redactedText)->toBe('')->and(aigRedactor()->redact('Nothing personal here.', new RedactionOptions)->hasEntities())->toBeFalse();
});

test('every entity type has a placeholder prefix and a priority', function (): void {
    foreach (PiiEntityType::cases() as $type) {
        expect($type->priority())->toBeGreaterThan(0)->and($type->value)->toMatch('/^[A-Z]+$/');
    }
});
