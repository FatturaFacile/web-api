<?php

declare(strict_types=1);

use Modules\PublicAdministration\Domain\Services\PaCodeValidator;

it('normalises a code to upper case without any whitespace', function (): void {
    expect(PaCodeValidator::normalize(' z1a 2b3c4d5 '))->toBe('Z1A2B3C4D5')
        ->and(PaCodeValidator::normalize("uf\tab\ncd"))->toBe('UFABCD')
        ->and(PaCodeValidator::normalize(null))->toBe('')
        ->and(PaCodeValidator::normalize(''))->toBe('');
});

it('recognises a blank code', function (?string $code, bool $blank): void {
    expect(PaCodeValidator::isBlank($code))->toBe($blank);
})->with([
    'null' => [null, true],
    'empty' => ['', true],
    'spaces' => ['   ', true],
    'code' => ['Z1A2B3C4D5', false],
]);

it('accepts only a six character alphanumeric IPA office code', function (?string $code, bool $valid): void {
    expect(PaCodeValidator::isValidIpaCode($code))->toBe($valid);
})->with([
    'upper case' => ['UFABCD', true],
    'lower case is normalised' => ['ufabcd', true],
    'spaces are normalised' => [' UF AB CD ', true],
    'digits' => ['123456', true],
    'seven characters (private recipient)' => ['ABC1234', false],
    'five characters' => ['UFABC', false],
    'hyphen' => ['UF-BCD', false],
    'empty' => ['', false],
    'null' => [null, false],
]);

it('accepts only a ten character alphanumeric CIG', function (?string $code, bool $valid): void {
    expect(PaCodeValidator::isValidCig($code))->toBe($valid);
})->with([
    'smart CIG' => ['Z1A2B3C4D5', true],
    'ten digits' => ['8123456789', true],
    'lower case is normalised' => ['z1a2b3c4d5', true],
    'nine characters' => ['812345678', false],
    'eleven characters' => ['81234567890', false],
    'hyphen' => ['ABC-123456', false],
    'null' => [null, false],
]);

it('recognises a SmartCIG as the Z prefix with nine hexadecimal characters', function (?string $code, bool $smart): void {
    expect(PaCodeValidator::isSmartCig($code))->toBe($smart);
})->with([
    'smart' => ['Z1A2B3C4D5', true],
    'lower case smart' => ['z1a2b3c4d5', true],
    'not hexadecimal' => ['Z1A2B3C4G5', false],
    'ordinary CIG' => ['8123456789', false],
    'too short' => ['Z1A2B3C4D', false],
    'null' => [null, false],
]);

it('accepts only a fifteen character CUP that starts with a letter', function (?string $code, bool $valid): void {
    expect(PaCodeValidator::isValidCup($code))->toBe($valid);
})->with([
    'valid' => ['J12F20000230001', true],
    'lower case is normalised' => ['j12f20000230001', true],
    'starts with a digit' => ['112F20000230001', false],
    'fourteen characters' => ['J12F2000023000', false],
    'sixteen characters' => ['J12F200002300010', false],
    'null' => [null, false],
]);

it('accepts an NSO endpoint as the PEPPOL scheme and the identifier', function (?string $endpoint, bool $valid): void {
    expect(PaCodeValidator::isValidNsoEndpoint($endpoint))->toBe($valid);
})->with([
    'IPA scheme' => ['0201:ABC123', true],
    'VAT scheme' => ['9906:01234567890', true],
    'surrounding spaces are trimmed' => ['  0201:ABC123 ', true],
    'no separator' => ['0201ABC123', false],
    'short scheme' => ['201:ABC123', false],
    'no identifier' => ['0201:', false],
    'space inside the identifier' => ['0201:AB C', false],
    'null' => [null, false],
]);
