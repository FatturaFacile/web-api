<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\GeneralLedger\Models\JournalEntry;

require_once __DIR__.'/TaxPaymentSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    tpSetUp($this);
    tpProfile($this);
});

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function tpCompilePayload(array $overrides = []): array
{
    return array_merge(['year' => 2026, 'period_type' => 'month', 'period' => 2, 'sources' => ['vat'], 'payment_due_date' => '2026-03-16'], $overrides);
}

test('the VAT settlement of the month becomes the 6002 row and the giroconto is posted', function (): void {
    tpVatSettlement($this, '2026-02-01', '2026-02-28');

    $response = $this->postJson(TP_API.'/f24/compile', tpCompilePayload())->assertCreated();
    $f24 = $response->json('data.f24');

    expect($f24['lines'])->toHaveCount(1)
        ->and($f24['lines'][0])->toMatchArray(['section' => 'erario', 'tax_code' => '6002', 'installment' => '02', 'reference_year' => '2026', 'debit_amount' => '300.00', 'source' => 'vat'])
        ->and($f24['final_net_balance'])->toBe('300.00')
        ->and($f24['accounting_journal_entry_id'])->not->toBeNull()
        ->and($response->json('data.warnings'))->toBe([]);

    $entry = JournalEntry::query()->where('source_document_type', 'tax_f24_accrual')->where('source_document_id', $f24['id'])->firstOrFail();
    expect((float) $entry->lines()->sum('debit_amount'))->toBe(300.0)->and((float) $entry->lines()->sum('credit_amount'))->toBe(300.0);
});

test('a source that already sits in an F24 is never taken twice', function (): void {
    tpVatSettlement($this, '2026-02-01', '2026-02-28');

    $this->postJson(TP_API.'/f24/compile', tpCompilePayload())->assertCreated();
    $this->postJson(TP_API.'/f24/compile', tpCompilePayload())->assertStatus(422)->assertJsonPath('code', 'NOTHING_TO_COMPILE');
});

test('withholdings on professionals are added with their 1040 code', function (): void {
    tpWithholding($this, 2, '340.00');

    $lines = $this->postJson(TP_API.'/f24/compile', tpCompilePayload(['sources' => ['withholding']]))->assertCreated()->json('data.f24.lines');

    expect($lines)->toHaveCount(1)->and($lines[0])->toMatchArray(['tax_code' => '1040', 'installment' => '02', 'debit_amount' => '340.00', 'source' => 'withholding']);
});

test('VAT and withholdings are compiled together and the quarter covers its three months', function (): void {
    tpVatSettlement($this, '2026-01-01', '2026-01-31');
    tpWithholding($this, 3, '100.00');

    $f24 = $this->postJson(TP_API.'/f24/compile', tpCompilePayload(['period_type' => 'quarter', 'period' => 1, 'sources' => ['vat', 'withholding', 'payroll']]))->assertCreated()->json('data.f24');

    expect(array_column($f24['lines'], 'tax_code'))->toBe(['6001', '1040'])
        ->and($f24['total_debit'])->toBe('400.00')
        ->and($f24['compile_sources'])->toMatchArray(['year' => 2026, 'period_type' => 'quarter', 'period' => 1]);
});

test('available credits are applied as horizontal offsets and the channel becomes Entratel', function (): void {
    tpVatSettlement($this, '2026-02-01', '2026-02-28');
    $this->postJson(TP_API.'/credits', ['tax_code' => '6099', 'credit_type' => 'vat_annual', 'credit_year' => 2025, 'original_amount' => '120.00'])->assertCreated();

    $f24 = $this->postJson(TP_API.'/f24/compile', tpCompilePayload(['apply_credits' => true]))->assertCreated()->json('data.f24');

    expect($f24['transmission_channel'])->toBe('ade_f24_entratel')
        ->and($f24['total_credit_offset'])->toBe('120.00')
        ->and($f24['final_net_balance'])->toBe('180.00')
        ->and($f24['lines'][1])->toMatchArray(['tax_code' => '6099', 'credit_amount' => '120.00', 'source' => 'credit']);

    $this->getJson(TP_API.'/credits/drawer')->assertJsonPath('data.credits.0.residual_amount', '0.00');
});

test('the offsets are skipped with a warning when the overdue tax rolls exceed the threshold', function (): void {
    tpProfile($this, ['overdue_tax_rolls_amount' => '1500.01']);
    tpVatSettlement($this, '2026-02-01', '2026-02-28');
    $this->postJson(TP_API.'/credits', ['tax_code' => '6099', 'credit_type' => 'vat_annual', 'credit_year' => 2025, 'original_amount' => '120.00'])->assertCreated();

    $response = $this->postJson(TP_API.'/f24/compile', tpCompilePayload(['apply_credits' => true]))->assertCreated();

    expect($response->json('data.warnings'))->toBe(['F24_OFFSET_BLOCKED_OVERDUE_ROLLS'])
        ->and($response->json('data.f24.total_credit_offset'))->toBe('0.00')
        ->and($response->json('data.f24.transmission_channel'))->toBe('cbi_home_banking');
});

test('a December settlement in credit registers an annual VAT credit for the drawer', function (): void {
    tpVatSettlement($this, '2025-12-01', '2025-12-31', ['payable_amount' => '-450.00', 'net_vat_payable' => '0.00', 'net_vat_credit' => '450.00']);
    tpVatSettlement($this, '2026-02-01', '2026-02-28');

    $this->postJson(TP_API.'/f24/compile', tpCompilePayload(['year' => 2025, 'period' => 12]))->assertStatus(422)->assertJsonPath('code', 'NOTHING_TO_COMPILE');

    $this->getJson(TP_API.'/credits/drawer')->assertOk()
        ->assertJsonPath('data.credits.0.tax_code', '6099')
        ->assertJsonPath('data.credits.0.credit_year', 2025)
        ->assertJsonPath('data.credits.0.original_amount', '450.00');
});

test('the compile request is validated', function (): void {
    $this->postJson(TP_API.'/f24/compile', tpCompilePayload(['period_type' => 'quarter', 'period' => 5]))->assertStatus(422)->assertJsonValidationErrors('period');
    $this->postJson(TP_API.'/f24/compile', tpCompilePayload(['sources' => ['unknown']]))->assertStatus(422)->assertJsonValidationErrors('sources.0');
    $this->postJson(TP_API.'/f24/compile', tpCompilePayload(['sources' => []]))->assertStatus(422)->assertJsonValidationErrors('sources');
});
