<?php

declare(strict_types=1);

use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;
use Modules\ConversationalPortalAiBot\Domain\Enums\GuardrailStatus;
use Modules\ConversationalPortalAiBot\Domain\Services\DeterministicFactGuardrail;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;

function guardLexicon(): array
{
    return [
        'stock_cues' => ['available', 'in stock', 'pcs'],
        'statuses' => ['shipped' => ['shipped'], 'delivered' => ['delivered'], 'paid' => ['paid'], 'unpaid' => ['unpaid'], 'partial' => ['partially paid']],
    ];
}

function guardFact(FactKind $kind, float|string $value): VerifiedFact
{
    return new VerifiedFact($kind, $value);
}

test('an answer whose figures are all verified passes untouched', function (): void {
    $facts = [guardFact(FactKind::Money, 1234.5), guardFact(FactKind::Quantity, 12.0), guardFact(FactKind::Percent, 10.0), guardFact(FactKind::Status, 'shipped')];

    $result = (new DeterministicFactGuardrail)->verify('Total CHF 1234.50, 12 pcs available, 10% discount, shipped.', $facts, guardLexicon());

    expect($result->status)->toBe(GuardrailStatus::Verified)->and($result->text)->toBe('Total CHF 1234.50, 12 pcs available, 10% discount, shipped.')->and($result->notes)->toBe([]);
});

test('the same figure is accepted in the Swiss, Italian and English number formats', function (string $text): void {
    $result = (new DeterministicFactGuardrail)->verify($text, [guardFact(FactKind::Money, 1234.5)], guardLexicon());

    expect($result->status)->toBe(GuardrailStatus::Verified);
})->with(["Total CHF 1'234.50", 'Totale 1.234,50 EUR', 'Total EUR 1,234.50', 'Total € 1234.5', 'Total 1234.50 CHF']);

test('a single wrong amount is rewritten with the verified one and keeps the format of the answer', function (string $text, string $expected): void {
    $result = (new DeterministicFactGuardrail)->verify($text, [guardFact(FactKind::Money, 1234.5)], guardLexicon());

    expect($result->status)->toBe(GuardrailStatus::Corrected)->and($result->text)->toBe($expected)->and($result->notes)->toHaveCount(1)->and($result->notes[0]['expected'])->not->toBeNull();
})->with([
    ['Total CHF 999.00', 'Total CHF 1234.50'],
    ["The price is CHF 1'999.00", "The price is CHF 1'234.50"],
    ['Totale 2.000,00 EUR', 'Totale 1.234,50 EUR'],
    ['Total EUR 99.90 incl. VAT', 'Total EUR 1234.50 incl. VAT'],
]);

test('an invented stock quantity and an invented discount are corrected from the facts', function (): void {
    $facts = [guardFact(FactKind::Quantity, 12.0), guardFact(FactKind::Percent, 10.0)];

    $result = (new DeterministicFactGuardrail)->verify('We have 50 pcs available and you get 25% off.', $facts, guardLexicon());

    expect($result->status)->toBe(GuardrailStatus::Corrected)->and($result->text)->toBe('We have 12 pcs available and you get 10.00% off.');
});

test('a figure with several possible truths is blocked rather than guessed', function (): void {
    $facts = [guardFact(FactKind::Money, 864.8), guardFact(FactKind::Money, 764.8)];

    $result = (new DeterministicFactGuardrail)->verify('You owe CHF 99.00', $facts, guardLexicon());

    expect($result->status)->toBe(GuardrailStatus::Blocked)->and($result->notes[0]['found'])->toBe('99.00')->and($result->notes[0]['expected'])->toBeNull();
});

test('a figure with no fact behind it at all is blocked', function (): void {
    $result = (new DeterministicFactGuardrail)->verify('The item costs CHF 49.90 and 10 pcs are available', [], guardLexicon());

    expect($result->status)->toBe(GuardrailStatus::Blocked)->and($result->notes)->toHaveCount(2);
});

test('a status that contradicts the verified one is replaced, or blocked when several are verified', function (): void {
    $lexicon = guardLexicon();

    $replaced = (new DeterministicFactGuardrail)->verify('Your order has been delivered.', [guardFact(FactKind::Status, 'shipped')], $lexicon);
    $ambiguous = (new DeterministicFactGuardrail)->verify('Your order has been delivered.', [guardFact(FactKind::Status, 'shipped'), guardFact(FactKind::Status, 'paid')], $lexicon);

    expect($replaced->status)->toBe(GuardrailStatus::Corrected)->and($replaced->text)->toBe('Your order has been shipped.')
        ->and($ambiguous->status)->toBe(GuardrailStatus::Blocked);
});

test('the words of a verified status are not mistaken for another status', function (): void {
    $partial = (new DeterministicFactGuardrail)->verify('The invoice is partially paid.', [guardFact(FactKind::Status, 'partial')], guardLexicon());
    $unpaid = (new DeterministicFactGuardrail)->verify('The invoice is unpaid.', [guardFact(FactKind::Status, 'unpaid')], guardLexicon());

    expect($partial->status)->toBe(GuardrailStatus::Verified)->and($unpaid->status)->toBe(GuardrailStatus::Verified);
});

test('references, dates, times and units are not figures', function (): void {
    $text = 'Order SO-2027-0001 of 2027-01-12, tracking TRK123456, slot 2027-01-19 10:00, inverter 5kW, page 31, chapter 5.1';

    $result = (new DeterministicFactGuardrail)->verify($text, [], guardLexicon());

    expect($result->status)->toBe(GuardrailStatus::Verified)->and((new DeterministicFactGuardrail)->extractFigures($text, ['available', 'pcs']))->toBe([]);
});

test('figures are listed with their kind, value and position', function (): void {
    $figures = (new DeterministicFactGuardrail)->extractFigures('Price CHF 12.50, 3 pcs available, 8% off', ['available', 'pcs']);

    expect(array_map(fn (array $figure): array => [$figure['kind'], $figure['value'], $figure['raw']], $figures))->toBe([
        [FactKind::Money, 12.5, '12.50'],
        [FactKind::Quantity, 3.0, '3'],
        [FactKind::Percent, 8.0, '8'],
    ]);
});

test('numbers are parsed the same way whatever the separators', function (string $raw, float $expected): void {
    expect((new DeterministicFactGuardrail)->parseNumber($raw))->toBe($expected);
})->with([['1234', 1234.0], ['12.5', 12.5], ['12,5', 12.5], ['1.234', 1234.0], ['1,234', 1234.0], ["1'234.50", 1234.5], ['1.234,50', 1234.5], ['1,234.50', 1234.5], ['1.234.567', 1234567.0]]);

test('the verified facts survive a round trip through the message column', function (): void {
    $fact = new VerifiedFact(FactKind::Money, 12.5, 'order_total', 'order');

    expect(VerifiedFact::fromArray($fact->toArray()))->toEqual($fact)->and(VerifiedFact::fromArray((new VerifiedFact(FactKind::Reference, 'SO-1'))->toArray())->value)->toBe('SO-1');
});
