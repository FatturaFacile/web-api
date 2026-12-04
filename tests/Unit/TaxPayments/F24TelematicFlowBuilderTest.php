<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Infrastructure\F24TelematicFlowBuilder;

/**
 * @return array<string, mixed>
 */
function tpSnapshot(): array
{
    return [
        'reference' => 'F24-2025-0001',
        'taxpayer_fiscal_code' => '01234567890',
        'vat_number' => '01234567890',
        'taxpayer_name' => 'Alfa Bianchi',
        'payment_due_date' => '2025-03-17',
        'total_debit' => 150_000,
        'total_credit' => 50_000,
        'lines' => [
            ['section' => 'erario', 'tax_code' => '6001', 'entity_code' => null, 'installment' => '02', 'reference_number' => null, 'year' => '2025', 'debit_cents' => 100_000, 'credit_cents' => 0],
            ['section' => 'erario', 'tax_code' => '6099', 'entity_code' => null, 'installment' => null, 'reference_number' => null, 'year' => '2024', 'debit_cents' => 0, 'credit_cents' => 50_000],
            ['section' => 'inps', 'tax_code' => 'DM10', 'entity_code' => '1234', 'installment' => '02', 'reference_number' => '9876543210', 'year' => '2025', 'debit_cents' => 50_000, 'credit_cents' => 0],
        ],
    ];
}

test('the CBI flow has fixed 120 character records with the totals in cents', function (): void {
    $flow = (new F24TelematicFlowBuilder)->cbi(tpSnapshot(), CarbonImmutable::parse('2025-03-10 09:00:00'));
    $records = array_values(array_filter(explode("\r\n", $flow), static fn (string $line): bool => $line !== ''));

    expect($records)->toHaveCount(7)
        ->and(array_unique(array_map('strlen', $records)))->toBe([F24TelematicFlowBuilder::CBI_LENGTH])
        ->and(substr($records[0], 0, 2))->toBe('IB')
        ->and(substr($records[1], 0, 2))->toBe('10')
        ->and($records[1])->toContain('000000000150000')
        ->and(substr($records[2], 0, 2))->toBe('20')
        ->and($records[2])->toContain('ALFA BIANCHI')
        ->and(substr($records[3], 0, 2))->toBe('30')
        ->and(substr($records[6], 0, 2))->toBe('EF');
});

test('the Entratel flow has the supplier header, one delegation, one record per line and a trailer', function (): void {
    $flow = (new F24TelematicFlowBuilder)->entratel(tpSnapshot(), CarbonImmutable::parse('2025-03-10 09:00:00'), 'RSSMRA80A01H501U');
    $records = array_values(array_filter(explode("\r\n", $flow), static fn (string $line): bool => $line !== ''));

    expect($records)->toHaveCount(6)
        ->and(array_unique(array_map('strlen', $records)))->toBe([F24TelematicFlowBuilder::ENTRATEL_LENGTH])
        ->and(substr($records[0], 0, 1))->toBe('A')
        ->and($records[0])->toContain('RSSMRA80A01H501U')
        ->and(substr($records[1], 0, 1))->toBe('M')
        ->and(substr($records[2], 0, 1))->toBe('V')
        ->and(substr($records[5], 0, 1))->toBe('Z')
        // delegations, lines, debit and credit of the trailer
        ->and($records[5])->toStartWith('Z000001000003'.'000000000150000'.'000000000050000');
});

test('text is folded to upper-case ASCII, so no accent or typographic quote reaches the flow', function (): void {
    $snapshot = tpSnapshot();
    $snapshot['taxpayer_name'] = 'Müller Höhenweg ’s';
    $flow = (new F24TelematicFlowBuilder)->cbi($snapshot, CarbonImmutable::parse('2025-03-10'));

    expect($flow)->not->toContain('ü')->and($flow)->not->toContain('Ü')->and($flow)->not->toContain('’');
});
