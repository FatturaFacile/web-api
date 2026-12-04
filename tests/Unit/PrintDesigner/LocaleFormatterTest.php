<?php

declare(strict_types=1);

use Modules\PrintDesigner\Domain\Services\Render\LocaleFormatter;

test('Swiss formats use the apostrophe thousands separator', function (string $language): void {
    $formatter = new LocaleFormatter($language, 'CH');

    expect($formatter->currency(1250.5, 'CHF'))->toBe("CHF 1'250.50")
        ->and($formatter->number(1234.5))->toBe("1'234.50")
        ->and($formatter->date('2026-12-31'))->toBe('31.12.2026')
        ->and($formatter->date('2026-12-31 14:05:00', true))->toBe('31.12.2026 14:05');
})->with(['de', 'fr']);

test('Italian formats use the dot thousands separator and the decimal comma', function (): void {
    $formatter = new LocaleFormatter('it', 'IT');

    expect($formatter->currency(1250.5, 'EUR'))->toBe('€ 1.250,50')
        ->and($formatter->number(1234.5))->toBe('1.234,50')
        ->and($formatter->date('2026-12-31'))->toBe('31/12/2026');
});

test('English formats use the comma thousands separator and the decimal point', function (): void {
    $formatter = new LocaleFormatter('en', 'GB');

    expect($formatter->currency(1250.5, 'EUR'))->toBe('€1,250.50')
        ->and($formatter->number(1234.5))->toBe('1,234.50');
});

test('the language alone never decides the number profile of another country', function (): void {
    expect((new LocaleFormatter('de', 'DE'))->currency(1250.5, 'EUR'))->toBe('1.250,50 €');
});

test('empty values render as an empty string', function (): void {
    $formatter = new LocaleFormatter('it', 'IT');

    expect($formatter->date(null))->toBe('')->and($formatter->number(null))->toBe('');
});
