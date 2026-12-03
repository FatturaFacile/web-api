<?php

declare(strict_types=1);

use Modules\TaxPaymentCompliance\Domain\Enums\F24ModelType;
use Modules\TaxPaymentCompliance\Domain\Enums\TransmissionChannel;
use Modules\TaxPaymentCompliance\Domain\Services\F24DelegationRules;

/**
 * @return array<string, array<string, mixed>>
 */
function tpCatalog(): array
{
    $entry = static fn (string $section, array $flags): array => $flags + ['section' => $section, 'requires_rateazione' => false, 'requires_mese' => false, 'requires_anno' => true, 'requires_codice_ente' => false, 'requires_matricola' => false, 'allowed_debit' => true, 'allowed_credit' => false];

    return [
        '6001' => $entry('erario', ['requires_mese' => true]),
        '6099' => $entry('erario', ['allowed_credit' => true]),
        '6036' => $entry('erario', ['allowed_debit' => false, 'allowed_credit' => true]),
        'DM10' => $entry('inps', ['requires_mese' => true, 'requires_codice_ente' => true, 'requires_matricola' => true]),
    ];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function tpLine(array $overrides = []): array
{
    return $overrides + ['section' => 'erario', 'tax_code' => '6001', 'installment' => '03', 'year' => '2025', 'debit' => '1000.00', 'credit' => '0.00'];
}

/**
 * @param  list<array{path: string, code: string, params: array<string, string|int>}>  $issues
 * @return list<string>
 */
function tpCodes(array $issues): array
{
    return array_values(array_unique(array_column($issues, 'code')));
}

test('the totals, the section subtotals and the net balance are summed in cents', function (): void {
    $rules = new F24DelegationRules;
    $lines = [tpLine(), tpLine(['tax_code' => '6099', 'installment' => null, 'debit' => '0.00', 'credit' => '400.10']), tpLine(['section' => 'inps', 'tax_code' => 'DM10', 'debit' => '250.05'])];

    expect($rules->totals($lines))->toBe(['debit' => 125_005, 'credit' => 40_010, 'net' => 84_995])
        ->and($rules->subtotals($lines)['erario'])->toBe(['debit' => 100_000, 'credit' => 40_010])
        ->and($rules->subtotals($lines)['inps'])->toBe(['debit' => 25_005, 'credit' => 0]);
});

test('a compensated credit forces the Entratel channel', function (): void {
    $rules = new F24DelegationRules;
    $offset = [tpLine(), tpLine(['tax_code' => '6099', 'debit' => '0', 'credit' => '100'])];

    expect($rules->mustUseEntratel([tpLine()]))->toBeFalse()
        ->and($rules->resolveChannel([tpLine()], null))->toBe(TransmissionChannel::CbiHomeBanking)
        ->and($rules->mustUseEntratel($offset))->toBeTrue()
        ->and($rules->resolveChannel($offset, TransmissionChannel::CbiHomeBanking))->toBe(TransmissionChannel::AdeF24Entratel);
});

test('a clean delegation has no issue', function (): void {
    $issues = (new F24DelegationRules)->validate(F24ModelType::Ordinario, [tpLine()], tpCatalog(), TransmissionChannel::CbiHomeBanking);

    expect($issues)->toBe([]);
});

test('the fields a code needs are enforced', function (): void {
    $issues = (new F24DelegationRules)->validate(F24ModelType::Ordinario, [tpLine(['installment' => null]), tpLine(['section' => 'inps', 'tax_code' => 'DM10'])], tpCatalog(), TransmissionChannel::CbiHomeBanking);

    $required = array_filter($issues, static fn (array $issue): bool => $issue['code'] === 'F24_FIELD_REQUIRED');
    $fields = array_map(static fn (array $issue): string => (string) $issue['params']['field'], $required);

    expect($fields)->toContain('installment', 'entity_code', 'reference_number');
});

test('unknown codes, wrong sections, empty rows and mixed rows are refused', function (): void {
    $rules = new F24DelegationRules;

    expect(tpCodes($rules->validate(F24ModelType::Ordinario, [tpLine(['tax_code' => '9999'])], tpCatalog(), TransmissionChannel::CbiHomeBanking)))->toBe(['F24_UNKNOWN_TAX_CODE'])
        ->and(tpCodes($rules->validate(F24ModelType::Ordinario, [tpLine(['section' => 'inps'])], tpCatalog(), TransmissionChannel::CbiHomeBanking)))->toContain('F24_CODE_WRONG_SECTION')
        ->and(tpCodes($rules->validate(F24ModelType::Ordinario, [tpLine(['debit' => '0'])], tpCatalog(), TransmissionChannel::CbiHomeBanking)))->toContain('F24_LINE_EMPTY')
        ->and(tpCodes($rules->validate(F24ModelType::Ordinario, [tpLine(['credit' => '5'])], tpCatalog(), TransmissionChannel::CbiHomeBanking)))->toContain('F24_LINE_DEBIT_AND_CREDIT', 'F24_CREDIT_NOT_ALLOWED')
        ->and(tpCodes($rules->validate(F24ModelType::Ordinario, [], tpCatalog(), TransmissionChannel::CbiHomeBanking)))->toBe(['F24_NO_LINES']);
});

test('the credit column is refused on a code that does not allow credits and the debit column on a credit only code', function (): void {
    $rules = new F24DelegationRules;
    $debitOnCreditCode = tpLine(['tax_code' => '6036', 'installment' => '03']);

    expect(tpCodes($rules->validate(F24ModelType::Ordinario, [$debitOnCreditCode], tpCatalog(), TransmissionChannel::CbiHomeBanking)))->toContain('F24_DEBIT_NOT_ALLOWED');
});

test('offsets need Entratel, cannot exceed the debit and are barred by the simplified model', function (): void {
    $rules = new F24DelegationRules;
    $credit = tpLine(['tax_code' => '6099', 'installment' => null, 'debit' => '0', 'credit' => '1500']);

    expect(tpCodes($rules->validate(F24ModelType::Ordinario, [tpLine(), $credit], tpCatalog(), TransmissionChannel::CbiHomeBanking)))->toContain('F24_OFFSET_REQUIRES_ENTRATEL', 'F24_NEGATIVE_BALANCE')
        ->and(tpCodes($rules->validate(F24ModelType::Semplificato, [tpLine(), tpLine(['tax_code' => '6099', 'installment' => null, 'debit' => '0', 'credit' => '100'])], tpCatalog(), TransmissionChannel::AdeF24Entratel)))->toContain('F24_MODEL_NO_OFFSETS')
        ->and(tpCodes($rules->validate(F24ModelType::Semplificato, [tpLine(['section' => 'inps', 'tax_code' => 'DM10'])], tpCatalog(), TransmissionChannel::CbiHomeBanking)))->toContain('F24_SECTION_NOT_ALLOWED');
});

test('overdue tax rolls above the threshold block the offsets, at or below they do not', function (): void {
    $rules = new F24DelegationRules;
    $lines = [tpLine(), tpLine(['tax_code' => '6099', 'installment' => null, 'debit' => '0', 'credit' => '100'])];

    expect(tpCodes($rules->validate(F24ModelType::Ordinario, $lines, tpCatalog(), TransmissionChannel::AdeF24Entratel, 150_001)))->toContain('F24_OFFSET_BLOCKED_OVERDUE_ROLLS')
        ->and(tpCodes($rules->validate(F24ModelType::Ordinario, $lines, tpCatalog(), TransmissionChannel::AdeF24Entratel, 150_000)))->not->toContain('F24_OFFSET_BLOCKED_OVERDUE_ROLLS')
        ->and(F24DelegationRules::OVERDUE_ROLLS_THRESHOLD_CENTS)->toBe(150_000);
});
