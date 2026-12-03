<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ItalianVat\Models\VatRegisterEntry;
use Modules\ItalianVat\Services\VatRegisterService;
use Modules\ItalianVat\Services\VatSectionService;
use Modules\MultiBranch\Application\Services\ActiveBranchContext;
use Modules\MultiBranch\Models\Art36InternalTransfer;

require_once __DIR__.'/MultiBranchSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mbSetUp($this);
    $this->retail = mbActivity($this->tenant, 'ATT-A', ['is_main_activity' => true, 'pro_rata_deduction_pct' => 100]);
    $this->rental = mbActivity($this->tenant, 'ATT-B', ['ateco_code' => '68.20', 'regime_type' => 'Optional_Art36_Co3', 'pro_rata_deduction_pct' => 50]);
    $this->milan = mbBranch($this->tenant, 'MI', ['rea_office_province' => 'MI', 'rea_local_unit_number' => '1', 'separate_vat_activity_art36_id' => $this->retail->id]);
    $this->transferSequence = mbSequence($this->tenant, $this->milan, [
        'document_type' => 'InternalTransferInvoice_Art36',
        'prefix_pattern' => '{{Year}}/{{ActivityCode}}/{{BranchCode}}/',
        'separate_vat_activity_art36_id' => $this->retail->id,
        'sdi_series_code' => 'MI-TD27',
    ]);
});

/**
 * Registers a line of the sales or purchases register of an activity.
 *
 * @param  array<string, mixed>  $extra
 */
function mbVatEntry(object $test, string $type, string $activityId, string $date, string $taxable, array $extra = []): VatRegisterEntry
{
    $tenantId = (string) $test->tenant->id;
    $code = $type === 'sales' ? 'VEN' : 'ACQ';
    $section = app(VatSectionService::class)->list($tenantId, $type)->first(static fn ($row): bool => $row->code === $code);

    return app(VatRegisterService::class)->record($tenantId, null, array_merge([
        'section_id' => (string) $section->id,
        'entry_date' => $date,
        'taxable_amount' => $taxable,
        'vat_rate' => '22',
        'separate_vat_activity_art36_id' => $activityId,
    ], $extra));
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mbTransferPayload(object $test, array $overrides = []): array
{
    return array_merge([
        'from_activity_id' => (string) $test->retail->id,
        'to_activity_id' => (string) $test->rental->id,
        'transfer_date' => '2026-03-15',
        'taxable_amount' => 1000,
        'vat_rate' => 22,
        'description' => 'Passaggio di beni tra attività separate',
    ], $overrides);
}

test('an internal transfer invoice is numbered in the dedicated sequence and booked in the registers of both activities', function (): void {
    $this->postJson(MB_API.'/art36/transfers', mbTransferPayload($this))->assertCreated()
        ->assertJsonPath('data.document_number', '2026/ATT-A/MI/0001')
        ->assertJsonPath('data.document_type_code', 'TD27')
        ->assertJsonPath('data.vat_amount', 220)
        ->assertJsonPath('data.deduction_percentage', 50)
        ->assertJsonPath('data.deductible_vat', 110)
        ->assertJsonPath('data.from_activity_code', 'ATT-A')
        ->assertJsonPath('data.to_activity_code', 'ATT-B');

    $transfer = Art36InternalTransfer::query()->firstOrFail();
    $output = VatRegisterEntry::query()->findOrFail($transfer->sales_register_entry_id);
    $input = VatRegisterEntry::query()->findOrFail($transfer->purchase_register_entry_id);

    expect($output->register_type)->toBe('sales')
        ->and($output->separate_vat_activity_art36_id)->toBe((string) $this->retail->id)
        ->and($output->document_type_code)->toBe('TD27')
        ->and($output->source_type)->toBe('art36_transfer')
        ->and((float) $output->vat_amount)->toBe(220.0)
        ->and($input->register_type)->toBe('purchases')
        ->and($input->separate_vat_activity_art36_id)->toBe((string) $this->rental->id)
        ->and((float) $input->deductible_vat)->toBe(110.0)
        ->and((float) $input->non_deductible_vat)->toBe(110.0)
        ->and($input->non_deductible_reason)->toBe('pro_rata')
        ->and($this->transferSequence->fresh()->current_last_number)->toBe(1);

    $this->getJson(MB_API.'/art36/transfers')->assertOk()->assertJsonCount(1, 'data');
});

test('an internal transfer is refused between the same activity, without a sequence and for a date out of order', function (): void {
    $this->postJson(MB_API.'/art36/transfers', mbTransferPayload($this, ['to_activity_id' => (string) $this->retail->id]))->assertStatus(422)->assertJsonValidationErrors('to_activity_id');

    $this->postJson(MB_API.'/art36/transfers', mbTransferPayload($this))->assertCreated();
    $this->postJson(MB_API.'/art36/transfers', mbTransferPayload($this, ['transfer_date' => '2026-03-14']))->assertStatus(409)->assertJsonPath('code', 'chronological_order_violated');

    // No sequence for the transfers of the rental activity: nothing is booked.
    $this->postJson(MB_API.'/art36/transfers', mbTransferPayload($this, ['from_activity_id' => (string) $this->rental->id, 'to_activity_id' => (string) $this->retail->id]))
        ->assertStatus(422)->assertJsonPath('code', 'branch_required_for_transfer');

    expect(Art36InternalTransfer::query()->count())->toBe(1)->and(VatRegisterEntry::query()->count())->toBe(2);
});

test('the settlement of each activity applies its pro-rata and the transfer is not counted as an external operation', function (): void {
    mbVatEntry($this, 'sales', (string) $this->retail->id, '2026-03-10', '10000');
    mbVatEntry($this, 'purchases', (string) $this->retail->id, '2026-03-11', '2000');
    mbVatEntry($this, 'sales', (string) $this->rental->id, '2026-03-12', '1000');
    mbVatEntry($this, 'purchases', (string) $this->rental->id, '2026-03-13', '4000');
    $this->postJson(MB_API.'/art36/transfers', mbTransferPayload($this))->assertCreated();

    $response = $this->getJson(MB_API.'/art36/settlement?year=2026&period_type=monthly&period=3')->assertOk()
        ->assertJsonPath('data.period_from', '2026-03-01')
        ->assertJsonPath('data.period_to', '2026-03-31')
        ->assertJsonCount(2, 'data.activities')
        // ATT-A: 2200 + 220 of the transfer due, 440 deducted.
        ->assertJsonPath('data.activities.0.activity_code', 'ATT-A')
        ->assertJsonPath('data.activities.0.settlement.vp2_sales_taxable', 10000)
        ->assertJsonPath('data.activities.0.settlement.vp4_output_vat', 2420)
        ->assertJsonPath('data.activities.0.settlement.vp5_input_vat_deducted', 440)
        ->assertJsonPath('data.activities.0.settlement.vp6_period_balance', 1980)
        // ATT-B at 50%: 880 -> 440 plus the 110 of the transfer, already at 50%.
        ->assertJsonPath('data.activities.1.activity_code', 'ATT-B')
        ->assertJsonPath('data.activities.1.settlement.vp3_purchases_taxable', 4000)
        ->assertJsonPath('data.activities.1.settlement.vp4_output_vat', 220)
        ->assertJsonPath('data.activities.1.settlement.vp5_input_vat_registered', 990)
        ->assertJsonPath('data.activities.1.settlement.vp5_input_vat_deducted', 550)
        ->assertJsonPath('data.activities.1.settlement.vp6_period_balance', -330);

    // The LIPE Quadro VP and the F24 are the sum of the activities.
    $response
        ->assertJsonPath('data.consolidated.vp.vp2_sales_taxable', 11000)
        ->assertJsonPath('data.consolidated.vp.vp3_purchases_taxable', 6000)
        ->assertJsonPath('data.consolidated.vp.vp4_output_vat', 2640)
        ->assertJsonPath('data.consolidated.vp.vp5_input_vat_deducted', 990)
        ->assertJsonPath('data.consolidated.vp.vp6_period_balance', 1650)
        ->assertJsonPath('data.consolidated.vp.vp14_vat_due', 1650)
        ->assertJsonPath('data.consolidated.f24.tax_code', '6003')
        ->assertJsonPath('data.consolidated.f24.amount_due', 1650)
        ->assertJsonPath('data.consolidated.f24.payable', true);
});

test('the credit of a period is carried to the next ones and the opening credit of the year is used first', function (): void {
    mbVatEntry($this, 'purchases', (string) $this->retail->id, '2026-02-10', '1000');
    mbVatEntry($this, 'sales', (string) $this->retail->id, '2026-03-10', '5000');

    $this->getJson(MB_API.'/art36/settlement?year=2026&period_type=monthly&period=2')->assertOk()
        ->assertJsonPath('data.consolidated.f24.amount_due', 0)
        ->assertJsonPath('data.consolidated.f24.amount_credit', 220);

    // 1100 due in March less the 220 credit of February.
    $this->getJson(MB_API.'/art36/settlement?year=2026&period_type=monthly&period=3')->assertOk()
        ->assertJsonPath('data.consolidated.vp.vp8_credit_carried_forward', 220)
        ->assertJsonPath('data.consolidated.f24.amount_due', 880);

    $this->getJson(MB_API.'/art36/settlement?year=2026&period_type=monthly&period=3&opening_credit=100')->assertOk()
        ->assertJsonPath('data.consolidated.f24.amount_due', 780);
});

test('a quarterly settlement covers three months and adds the interest of the first three quarters', function (): void {
    mbVatEntry($this, 'sales', (string) $this->retail->id, '2026-04-10', '10000');
    mbVatEntry($this, 'sales', (string) $this->retail->id, '2026-06-30', '10000');

    $this->getJson(MB_API.'/art36/settlement?year=2026&period_type=quarterly&period=2')->assertOk()
        ->assertJsonPath('data.period_from', '2026-04-01')
        ->assertJsonPath('data.period_to', '2026-06-30')
        ->assertJsonPath('data.consolidated.vp.vp4_output_vat', 4400)
        ->assertJsonPath('data.consolidated.vp.vp11_interest', 44)
        ->assertJsonPath('data.consolidated.f24.tax_code', '6032')
        ->assertJsonPath('data.consolidated.f24.amount_due', 4444);
});

test('the settlement is refused for an invalid period and when no activity is configured', function (): void {
    $this->getJson(MB_API.'/art36/settlement?year=2026&period_type=quarterly&period=5')->assertStatus(422);
    $this->getJson(MB_API.'/art36/settlement?year=2026&period_type=weekly&period=1')->assertStatus(422);

    $this->retail->update(['is_active' => false]);
    $this->rental->update(['is_active' => false]);

    $this->getJson(MB_API.'/art36/settlement?year=2026&period_type=monthly&period=3')->assertStatus(422)->assertJsonPath('code', 'no_art36_activities');
});

test('only one activity is the main one, the code and the ATECO code are checked and a used activity cannot be deleted', function (): void {
    $id = $this->postJson(MB_API.'/art36/activities', [
        'activity_code' => 'att-c', 'ateco_code' => '56.10.11', 'description' => 'Ristorazione', 'regime_type' => 'Optional_Art36_Co3', 'pro_rata_deduction_pct' => 75.5, 'is_main_activity' => true,
    ])->assertCreated()->assertJsonPath('data.activity_code', 'ATT-C')->json('data.id');

    expect($this->retail->fresh()->is_main_activity)->toBeFalse()
        ->and($this->rental->fresh()->is_main_activity)->toBeFalse();

    $this->postJson(MB_API.'/art36/activities', ['activity_code' => 'ATT-C', 'description' => 'x', 'regime_type' => 'Optional_Art36_Co3'])->assertStatus(422)->assertJsonValidationErrors('activity_code');
    $this->postJson(MB_API.'/art36/activities', ['activity_code' => 'ATT-D', 'ateco_code' => '4711', 'description' => 'x', 'regime_type' => 'Optional_Art36_Co3'])->assertStatus(422)->assertJsonValidationErrors('ateco_code');
    $this->postJson(MB_API.'/art36/activities', ['activity_code' => 'ATT-D', 'description' => 'x', 'regime_type' => 'Optional_Art36_Co3', 'pro_rata_deduction_pct' => 120])->assertStatus(422)->assertJsonValidationErrors('pro_rata_deduction_pct');

    $this->deleteJson(MB_API.'/art36/activities/'.$this->retail->id)->assertStatus(409)->assertJsonPath('code', 'art36_activity_in_use');
    $this->deleteJson(MB_API.'/art36/activities/'.$id)->assertOk();
});

test('a Swiss company has no separate VAT activities', function (): void {
    $swiss = logisticsTenant('Filiali Svizzera');
    $swiss->update(['country' => 'CH', 'default_currency' => 'CHF']);
    app(TenantContext::class)->setTenant($swiss->fresh());
    $this->tenant = $swiss;
    logisticsUser($swiss, 'admin');
    app(ActiveBranchContext::class)->reset();

    $this->postJson(MB_API.'/art36/activities', ['activity_code' => 'ATT-X', 'description' => 'x', 'regime_type' => 'Mandatory_Art36_Co2_4'])->assertStatus(422)->assertJsonPath('code', 'art36_not_applicable_ch');
    $this->postJson(MB_API.'/art36/transfers', mbTransferPayload($this))->assertStatus(422);
});
