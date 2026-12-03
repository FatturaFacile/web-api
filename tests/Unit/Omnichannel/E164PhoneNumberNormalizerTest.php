<?php

declare(strict_types=1);

use Modules\OmnichannelMessaging\Domain\Telecom\E164PhoneNumberNormalizer;

beforeEach(function (): void {
    $this->normalizer = new E164PhoneNumberNormalizer;
});

test('Swiss numbers are normalised from every common way of writing them', function (string $raw, ?string $expected): void {
    expect($this->normalizer->normalize($raw, 'CH'))->toBe($expected);
})->with([
    'international with spaces' => ['+41 79 123 45 67', '+41791234567'],
    'double zero prefix' => ['0041 79 123 45 67', '+41791234567'],
    'national with trunk zero' => ['079 123 45 67', '+41791234567'],
    'trunk zero in brackets' => ['+41 (0) 79 123 45 67', '+41791234567'],
    'dots and dashes' => ['079.123-45.67', '+41791234567'],
    'too short' => ['079 123', null],
    'too long' => ['+41 79 123 45 678', null],
    'letters only' => ['abc', null],
]);

test('Italian numbers keep their shape and gain +39 when written nationally', function (): void {
    expect($this->normalizer->normalize('333 1234567', 'IT'))->toBe('+393331234567')
        ->and($this->normalizer->normalize('+39 333 123 4567', 'CH'))->toBe('+393331234567')
        ->and($this->normalizer->normalize('(+39) 06 1234 5678', 'IT'))->toBe('+390612345678')
        ->and($this->normalizer->normalize('0039 333 1234567', 'CH'))->toBe('+393331234567');
});

test('German, French and Austrian numbers lose the trunk zero', function (): void {
    expect($this->normalizer->normalize('0171 1234567', 'DE'))->toBe('+491711234567')
        ->and($this->normalizer->normalize('06 12 34 56 78', 'FR'))->toBe('+33612345678')
        ->and($this->normalizer->normalize('+43 (0) 664 1234567', 'CH'))->toBe('+436641234567');
});

test('any other well formed international number is kept', function (): void {
    expect($this->normalizer->normalize('+44 20 7946 0958', 'CH'))->toBe('+442079460958')
        ->and($this->normalizer->countryOf('+442079460958'))->toBe('INTL');
});

test('a national number without a known default country is refused', function (): void {
    expect($this->normalizer->normalize('0791234567', 'US'))->toBeNull()
        ->and($this->normalizer->normalize(null))->toBeNull()
        ->and($this->normalizer->normalize('   '))->toBeNull();
});

test('the country of a number is recognised from its prefix', function (): void {
    expect($this->normalizer->countryOf('+41791234567'))->toBe('CH')
        ->and($this->normalizer->countryOf('+393331234567'))->toBe('IT')
        ->and($this->normalizer->countryOf('+491711234567'))->toBe('DE')
        ->and($this->normalizer->countryOf('+33612345678'))->toBe('FR')
        ->and($this->normalizer->countryOf('+436641234567'))->toBe('AT')
        ->and($this->normalizer->countryOf(null))->toBe('INTL');
});

test('Swiss mobile numbers are the ranges 75 to 79', function (): void {
    foreach (['+41751234567', '+41761234567', '+41771234567', '+41781234567', '+41791234567'] as $mobile) {
        expect($this->normalizer->isSwissMobile($mobile))->toBeTrue($mobile);
    }

    foreach (['+41441234567', '+41581234567', '+41741234567', '+393331234567', null] as $other) {
        expect($this->normalizer->isSwissMobile($other))->toBeFalse((string) $other);
    }
});

test('Italian mobile numbers start with 3', function (): void {
    expect($this->normalizer->isItalianMobile('+393331234567'))->toBeTrue()
        ->and($this->normalizer->isItalianMobile('+390612345678'))->toBeFalse()
        ->and($this->normalizer->isItalianMobile('+41791234567'))->toBeFalse();
});

test('the digits and the match key serve the providers and the contact lookup', function (): void {
    expect($this->normalizer->toDigits('+41791234567'))->toBe('41791234567')
        ->and($this->normalizer->matchKey('+41791234567'))->toBe('791234567');
});
