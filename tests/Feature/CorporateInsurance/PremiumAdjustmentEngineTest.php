<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\CorporateInsurance\Models\PremiumAdjustment;
use Modules\Payroll\Models\PayrollRun;

require_once __DIR__.'/InsuranceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    ciSetUp($this);
    $this->revenue = ciAccount($this->tenant, '4000', 'Ricavi vendite', 'revenue');
    $this->receivable = ciAccount($this->tenant, '1200', 'Crediti clienti', 'asset');
});

/**
 * The 2026 sales used by the revenue tests: CH 400,000, IT 100,000, EU 300,000, USA 200,000, Japan 50,000 (and noise that must not count).
 */
function ciSalesOf2026(object $test): void
{
    $sales = [
        ['CH', '400000.00', '2026-03-10'], ['IT', '100000.00', '2026-07-01'], ['DE', '300000.00', '2026-05-20'], ['US', '200000.00', '2026-09-15'], ['JP', '50000.00', '2026-11-02'],
    ];

    foreach ($sales as [$country, $amount, $date]) {
        ciRevenue($test, $test->revenue, $test->receivable, ciCustomer($test->tenant, $country, 'Cliente '.$country), $amount, $date);
    }

    $swiss = ciCustomer($test->tenant, 'CH', 'Cliente CH 2');
    // Noise: another year, a draft entry and an insurance reimbursement.
    ciRevenue($test, $test->revenue, $test->receivable, $swiss, '77000.00', '2027-02-01');
    ciRevenue($test, $test->revenue, $test->receivable, $swiss, '123456.00', '2026-04-04', 'draft');
    ciRevenue($test, ciAccount($test->tenant, '4850', 'Risarcimenti assicurativi', 'revenue'), $test->receivable, $swiss, '99999.00', '2026-04-05');
}

test('the one-click extraction reads the certified revenue by zone and calculates the adjustment against the provisional premium', function (): void {
    ciSalesOf2026($this);
    $policy = ciAdjustablePolicy($this);

    $response = $this->postJson(CI_API.'/premium-adjustments/extract-certified-data', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertOk();

    $revenue = $response->json('data.extraction.revenue_by_zone');
    expect($revenue)->toBe(['CH' => '400000.00', 'IT' => '100000.00', 'EU' => '300000.00', 'USA_CANADA' => '200000.00', 'REST_OF_WORLD' => '50000.00']);

    // 2.5 per mille, 6 per mille on the USA and Canada: 1,000 + 250 + 750 + 1,200 + 125 = 3,325 against 3,000 paid; 5% stamp duty on the 325.
    $calculation = $response->json('data.calculation');
    expect(collect($calculation['components'])->pluck('premium', 'key')->all())->toBe(['CH' => '1000.00', 'IT' => '250.00', 'EU' => '750.00', 'USA_CANADA' => '1200.00', 'REST_OF_WORLD' => '125.00'])
        ->and($calculation['declared_base'])->toBe('1050000.00')
        ->and($calculation['computed_premium'])->toBe('3325.00')
        ->and($calculation['minimum_applied'])->toBeFalse()
        ->and($calculation['final_premium'])->toBe('3325.00')
        ->and($calculation['adjustment_delta'])->toBe('325.00')
        ->and($calculation['tax_amount'])->toBe('16.25')
        ->and($calculation['gross_delta'])->toBe('341.25')
        ->and($calculation['direction'])->toBe('payable');

    // Nothing is stored by the extraction.
    expect(PremiumAdjustment::query()->count())->toBe(0);
});

test('the minimum guaranteed premium is the floor and a lower final premium gives a credit', function (): void {
    ciRevenue($this, $this->revenue, $this->receivable, ciCustomer($this->tenant, 'CH', 'Cliente piccolo'), '100000.00', '2026-03-10');
    $policy = ciAdjustablePolicy($this);

    $calculation = $this->postJson(CI_API.'/premium-adjustments/extract-certified-data', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertOk()->json('data.calculation');

    // 100,000 x 2.5 per mille = 250, below the minimum of 2,000: the premium is 2,000, 1,000 less than the 3,000 paid.
    expect($calculation['computed_premium'])->toBe('250.00')
        ->and($calculation['minimum_applied'])->toBeTrue()
        ->and($calculation['final_premium'])->toBe('2000.00')
        ->and($calculation['adjustment_delta'])->toBe('-1000.00')
        ->and($calculation['tax_amount'])->toBe('-50.00')
        ->and($calculation['gross_delta'])->toBe('-1050.00')
        ->and($calculation['direction'])->toBe('credit');
});

test('the payroll basis sums the gross pay of the closed runs by risk class and ignores the draft ones', function (): void {
    $policy = ciAdjustablePolicy($this, [
        'policy_number' => 'POL-LAINF', 'category' => 'LAINF_UVG', 'adjustment_basis' => 'PAYROLL_BY_RISK_CLASS', 'adjustment_rate_per_mille' => 12,
        'adjustment_rate_overrides' => ['BLUE_COLLAR' => 30], 'minimum_guaranteed_premium' => 100, 'provisional_premium' => 5000,
    ]);

    ciPayslip($this, 'BLUE_COLLAR', '100000.00', '100000.00', PayrollRun::StatusFinal, 6);
    ciPayslip($this, 'WHITE_COLLAR', '200000.00', '50000.00', PayrollRun::StatusFinal, 7);
    ciPayslip($this, 'BLUE_COLLAR', '500000.00', '500000.00', PayrollRun::StatusDraft, 8);

    $data = $this->postJson(CI_API.'/premium-adjustments/extract-certified-data', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertOk()->json('data');

    expect($data['extraction']['payroll']['by_risk_class'])->toBe(['BLUE_COLLAR' => '100000.00', 'WHITE_COLLAR' => '200000.00'])
        ->and($data['extraction']['payroll']['occupational_accident_basis'])->toBe('150000.00')
        ->and($data['extraction']['payroll']['non_occupational_basis'])->toBe('150000.00')
        ->and($data['extraction']['payroll']['employees'])->toBe(2)
        // 100,000 x 30 per mille + 200,000 x 12 per mille = 3,000 + 2,400.
        ->and($data['calculation']['computed_premium'])->toBe('5400.00')
        ->and($data['calculation']['adjustment_delta'])->toBe('400.00')
        // The stamp duty of the UVG is nil.
        ->and($data['calculation']['tax_amount'])->toBe('0.00');
});

test('the inventory basis averages the stock valuation snapshots of the year', function (): void {
    $policy = ciAdjustablePolicy($this, ['policy_number' => 'POL-STOCK', 'adjustment_basis' => 'AVERAGE_INVENTORY_VALUE', 'adjustment_rate_per_mille' => 1.5, 'adjustment_rate_overrides' => [], 'minimum_guaranteed_premium' => 100, 'provisional_premium' => 250]);

    ciStockSnapshot($this, '2026-03-31', '100000.00');
    ciStockSnapshot($this, '2026-06-30', '200000.00');
    ciStockSnapshot($this, '2026-12-31', '300000.00');
    ciStockSnapshot($this, '2027-01-31', '900000.00');

    $data = $this->postJson(CI_API.'/premium-adjustments/extract-certified-data', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertOk()->json('data');

    expect($data['extraction']['inventory'])->toBe(['average_value' => '200000.00', 'snapshots' => 3])
        // 200,000 x 1.5 per mille = 300 against 250 paid.
        ->and($data['calculation']['final_premium'])->toBe('300.00')
        ->and($data['calculation']['adjustment_delta'])->toBe('50.00');
});

test('the asset basis takes the insured values of the assets covered by the policy during the year', function (): void {
    $policy = ciAdjustablePolicy($this, ['policy_number' => 'POL-PAR', 'category' => 'PROPERTY_ALL_RISKS', 'adjustment_basis' => 'ASSET_VALUE', 'adjustment_rate_per_mille' => 1, 'adjustment_rate_overrides' => [], 'minimum_guaranteed_premium' => 100, 'provisional_premium' => 400]);
    $machine = FixedAsset::factory()->create(['tenant_id' => $this->tenant->id, 'status' => 'in_service', 'carrying_amount' => 420000, 'replacement_cost' => 520000]);
    $this->postJson(CI_API.'/policies/'.$policy->id.'/assets', ['assets' => [['asset_type' => 'fixed_asset', 'asset_id' => (string) $machine->id, 'declared_value' => 500000]]])->assertCreated();

    $data = $this->postJson(CI_API.'/premium-adjustments/extract-certified-data', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertOk()->json('data');

    expect($data['extraction']['assets']['total_declared_value'])->toBe('500000.00')
        ->and($data['extraction']['assets']['total_book_value'])->toBe('420000.00')
        ->and($data['calculation']['final_premium'])->toBe('500.00')
        ->and($data['calculation']['adjustment_delta'])->toBe('100.00');
});

test('the adjustment path is draft, certified, submitted, settled and the accrual is posted once', function (): void {
    ciSalesOf2026($this);
    $policy = ciAdjustablePolicy($this);

    $created = $this->postJson(CI_API.'/premium-adjustments', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertCreated();
    $id = (string) $created->json('data.id');
    $created->assertJsonPath('data.status', 'DRAFT')->assertJsonPath('data.final_premium', 3325.0)->assertJsonPath('data.adjustment_delta', 325.0)->assertJsonPath('data.direction', 'payable');
    expect($created->json('data.extracted_data.revenue_by_zone.USA_CANADA'))->toBe('200000.00');

    // One adjustment per policy and year.
    $this->postJson(CI_API.'/premium-adjustments', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertUnprocessable()->assertJsonPath('code', 'adjustment_exists');

    // Overrides need a reason and a known component.
    $this->putJson(CI_API.'/premium-adjustments/'.$id, ['manual_overrides' => ['USA_CANADA' => 100000]])->assertUnprocessable()->assertJsonPath('code', 'override_notes_required');
    $this->putJson(CI_API.'/premium-adjustments/'.$id, ['manual_overrides' => ['MARS' => 1], 'override_notes' => 'x'])->assertUnprocessable()->assertJsonPath('code', 'override_unknown_component');

    // Half of the USA revenue was a pass-through: 100,000 x 6 per mille = 600 instead of 1,200, so 2,725 in total, 275 less than paid.
    $this->putJson(CI_API.'/premium-adjustments/'.$id, ['manual_overrides' => ['USA_CANADA' => 100000], 'override_notes' => 'Pass-through sales to the US distributor'])->assertOk()
        ->assertJsonPath('data.final_premium', 2725.0)
        ->assertJsonPath('data.adjustment_delta', -275.0)
        ->assertJsonPath('data.tax_amount', -13.75)
        ->assertJsonPath('data.gross_delta', -288.75)
        ->assertJsonPath('data.direction', 'credit');

    // The accrual needs a certified adjustment.
    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/post-accrual')->assertUnprocessable()->assertJsonPath('code', 'adjustment_not_certified');
    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/submit')->assertUnprocessable()->assertJsonPath('code', 'adjustment_not_certified');

    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/certify')->assertOk()->assertJsonPath('data.status', 'CERTIFIED');
    $this->putJson(CI_API.'/premium-adjustments/'.$id, ['override_notes' => 'late'])->assertUnprocessable()->assertJsonPath('code', 'adjustment_not_draft');

    // A credit: Dr credit notes to receive / Cr insurance cost, at the end of the fiscal year.
    $posted = $this->postJson(CI_API.'/premium-adjustments/'.$id.'/post-accrual')->assertOk();
    $posted->assertJsonPath('data.accrual_posting_date', '2026-12-31');
    $entryId = (string) $posted->json('data.accrual_journal_entry_id');
    expect($entryId)->not->toBe('')
        ->and(ciDebitsOn($this, '1360'))->toBe('288.75')
        ->and(ciCreditsOn($this, '6310'))->toBe('288.75');

    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/post-accrual')->assertUnprocessable()->assertJsonPath('code', 'accrual_already_posted');
    expect(DB::table('journal_entries')->where('tenant_id', $this->tenant->id)->where('source_document_type', 'corporate_insurance_adjustment')->count())->toBe(1);

    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/settle')->assertUnprocessable()->assertJsonPath('code', 'adjustment_not_submitted');
    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/submit')->assertOk()->assertJsonPath('data.status', 'SUBMITTED');
    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/settle', ['settlement_reference' => 'NC-2027-14'])->assertOk()
        ->assertJsonPath('data.status', 'INVOICED_SETTLED')
        ->assertJsonPath('data.settlement_reference', 'NC-2027-14');

    $this->deleteJson(CI_API.'/premium-adjustments/'.$id)->assertUnprocessable()->assertJsonPath('code', 'adjustment_not_draft');
});

test('a premium to pay is booked as an invoice to receive', function (): void {
    ciSalesOf2026($this);
    $policy = ciAdjustablePolicy($this);
    $id = (string) $this->postJson(CI_API.'/premium-adjustments', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertCreated()->json('data.id');

    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/certify')->assertOk();
    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/post-accrual', ['posting_date' => '2026-12-30'])->assertOk()->assertJsonPath('data.accrual_posting_date', '2026-12-30');

    // 325 net + 16.25 stamp duty: Dr insurance cost / Cr invoices to receive.
    expect(ciDebitsOn($this, '6310'))->toBe('341.25')->and(ciCreditsOn($this, '2350'))->toBe('341.25');
});

test('only an adjustable policy can be adjusted and a draft can be deleted', function (): void {
    $plain = ciPolicy($this);
    $this->postJson(CI_API.'/premium-adjustments/extract-certified-data', ['policy_id' => (string) $plain->id, 'fiscal_year' => 2026])->assertUnprocessable()->assertJsonPath('code', 'policy_not_adjustable');
    $this->postJson(CI_API.'/premium-adjustments', ['policy_id' => (string) $plain->id, 'fiscal_year' => 2026])->assertUnprocessable()->assertJsonPath('code', 'policy_not_adjustable');

    $policy = ciAdjustablePolicy($this);
    $id = (string) $this->postJson(CI_API.'/premium-adjustments', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertCreated()->json('data.id');
    $this->deleteJson(CI_API.'/premium-adjustments/'.$id)->assertOk();
    expect(PremiumAdjustment::query()->count())->toBe(0);
});

test('adjustments and the extraction are isolated by company', function (): void {
    $policy = ciAdjustablePolicy($this);
    $id = (string) $this->postJson(CI_API.'/premium-adjustments', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertCreated()->json('data.id');

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $this->getJson(CI_API.'/premium-adjustments')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(CI_API.'/premium-adjustments/'.$id)->assertNotFound();
    $this->postJson(CI_API.'/premium-adjustments/'.$id.'/certify')->assertNotFound();
    $this->postJson(CI_API.'/premium-adjustments/extract-certified-data', ['policy_id' => (string) $policy->id, 'fiscal_year' => 2026])->assertUnprocessable()->assertJsonValidationErrors(['policy_id']);
});
