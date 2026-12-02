<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\TaxPaymentCompliance\Models\RavvedimentoOperosoCalculation;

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
function tpRavvedimento(array $overrides = []): array
{
    return array_merge(['original_tax_code' => '6002', 'original_tax_amount' => '1000.00', 'original_due_date' => '2025-03-17', 'planned_late_payment_date' => '2025-03-20'], $overrides);
}

test('the simulator gives the band, the penalty with its code and the interest with its code', function (): void {
    $this->postJson(TP_API.'/ravvedimento/simulate', tpRavvedimento())->assertOk()
        ->assertJsonPath('data.delay_days_count', 3)
        ->assertJsonPath('data.regime', 'dlgs_87_2024')
        ->assertJsonPath('data.ravvedimento_tier', 'sprint_within_14_days')
        ->assertJsonPath('data.reduced_penalty_percentage', 0.2499)
        ->assertJsonPath('data.calculated_penalty_amount', '2.50')
        ->assertJsonPath('data.penalty_tax_code', '8904')
        ->assertJsonPath('data.calculated_interest_amount', '0.16')
        ->assertJsonPath('data.interest_tax_code', '1991')
        ->assertJsonPath('data.interest_added_to_tax', false)
        ->assertJsonPath('data.total_to_pay', '1002.66')
        ->assertJsonPath('data.interest_breakdown_by_year.0.year', 2025);
});

test('the interest of a delay across two years is split by calendar year', function (): void {
    $response = $this->postJson(TP_API.'/ravvedimento/simulate', tpRavvedimento(['original_due_date' => '2024-12-16', 'planned_late_payment_date' => '2025-01-16']))->assertOk();

    expect($response->json('data.ravvedimento_tier'))->toBe('intermedio_31_90_days')
        ->and($response->json('data.interest_breakdown_by_year'))->toHaveCount(2)
        ->and($response->json('data.interest_breakdown_by_year.0'))->toMatchArray(['year' => 2024, 'days' => 15])
        ->and($response->json('data.interest_breakdown_by_year.1'))->toMatchArray(['year' => 2025, 'days' => 16])
        ->and($response->json('data.calculated_interest_amount'))->toBe('1.90');
});

test('a violation before September 2024 uses the 30 percent regime', function (): void {
    $this->postJson(TP_API.'/ravvedimento/simulate', tpRavvedimento(['original_due_date' => '2024-06-17', 'planned_late_payment_date' => '2024-07-17']))->assertOk()
        ->assertJsonPath('data.regime', 'legacy_472_1997')
        ->assertJsonPath('data.ravvedimento_tier', 'breve_15_30_days')
        ->assertJsonPath('data.calculated_penalty_amount', '15.00');
});

test('withholdings have no interest code, so the interest is added to the tax row', function (): void {
    $this->postJson(TP_API.'/ravvedimento/simulate', tpRavvedimento(['original_tax_code' => '1040']))->assertOk()
        ->assertJsonPath('data.penalty_tax_code', '8906')
        ->assertJsonPath('data.interest_tax_code', null)
        ->assertJsonPath('data.interest_added_to_tax', true);
});

test('an unknown code, a payment before the due date and a missing field are refused', function (): void {
    $this->postJson(TP_API.'/ravvedimento/simulate', tpRavvedimento(['original_tax_code' => '0000']))->assertNotFound()->assertJsonPath('code', 'TAX_CODE_UNKNOWN');
    $this->postJson(TP_API.'/ravvedimento/simulate', tpRavvedimento(['planned_late_payment_date' => '2025-03-10']))->assertStatus(422)->assertJsonValidationErrors('planned_late_payment_date');
    $this->postJson(TP_API.'/ravvedimento/simulate', ['original_tax_code' => '6002'])->assertStatus(422)->assertJsonValidationErrors(['original_tax_amount', 'original_due_date', 'planned_late_payment_date']);
    $this->postJson(TP_API.'/ravvedimento/simulate', tpRavvedimento(['original_due_date' => '2010-01-01', 'planned_late_payment_date' => '2010-02-01']))->assertStatus(422)->assertJsonPath('code', 'INTEREST_RATE_MISSING');
});

test('the detail of the refusal is written in the language of the user', function (): void {
    $this->actor->update(['locale' => 'it']);

    $this->postJson(TP_API.'/ravvedimento/simulate', tpRavvedimento(['original_tax_code' => '0000']))->assertNotFound()
        ->assertJsonPath('detail', 'Codice tributo 0000 non presente nel catalogo.');
});

test('a stored calculation is kept for the audit trail', function (): void {
    $this->postJson(TP_API.'/ravvedimento', tpRavvedimento())->assertCreated()->assertJsonPath('data.calculated_penalty_amount', '2.50');

    expect(RavvedimentoOperosoCalculation::query()->count())->toBe(1)
        ->and(RavvedimentoOperosoCalculation::query()->firstOrFail()->interest_breakdown_by_year)->toBeArray();
});

test('applying a ravvedimento appends the tax, penalty and interest rows to the F24', function (): void {
    $f24 = tpCreateF24($this, ['lines' => [tpLinePayload(['tax_code' => '6001', 'installment' => '01', 'debit_amount' => '50.00'])]]);

    $updated = $this->postJson(TP_API.'/f24/'.$f24['id'].'/ravvedimento', tpRavvedimento(['reference_year' => '2025']))->assertOk()->json('data');

    expect(array_column($updated['lines'], 'tax_code'))->toBe(['6001', '6002', '8904', '1991'])
        ->and(array_column($updated['lines'], 'debit_amount'))->toBe(['50.00', '1000.00', '2.50', '0.16'])
        ->and($updated['lines'][2]['source'])->toBe('ravvedimento')
        ->and($updated['lines'][2]['ravvedimento_reference_id'])->not->toBeNull()
        ->and($updated['total_debit'])->toBe('1052.66');
});

test('with an interest that has no code the tax row carries it', function (): void {
    $f24 = tpCreateF24($this);

    $lines = $this->postJson(TP_API.'/f24/'.$f24['id'].'/ravvedimento', tpRavvedimento(['original_tax_code' => '1040', 'installment' => '02', 'reference_year' => '2025']))->assertOk()->json('data.lines');

    expect(array_column($lines, 'tax_code'))->toBe(['6002', '1040', '8906'])
        ->and($lines[1]['debit_amount'])->toBe('1000.16');
});

test('the catalogue and the legal interest rates are served by the API', function (): void {
    $codes = $this->getJson(TP_API.'/tax-codes?search=60')->assertOk()->json('data');

    expect(array_column($codes, 'code'))->toContain('6001', '6099')
        ->and(collect($codes)->firstWhere('code', '6001'))->toMatchArray(['requires_mese' => true, 'allowed_debit' => true, 'penalty_tax_code' => '8904', 'interest_tax_code' => '1991']);

    $this->getJson(TP_API.'/tax-codes?section=inps')->assertOk()->assertJsonPath('data.0.section', 'inps');

    $rates = $this->getJson(TP_API.'/legal-interest-rates')->assertOk()->json('data');
    expect($rates[0]['valid_from'])->toBe('2026-01-01')->and($rates[0]['annual_percent'])->toBe(1.6);
});
