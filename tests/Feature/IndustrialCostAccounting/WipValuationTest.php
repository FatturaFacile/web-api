<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/IndustrialCostSupport.php';

uses(RefreshDatabase::class);

/**
 * Finished goods at 75 % capacity utilisation: direct 10, fixed overhead 4, variable overhead 2 and administration and sales 1.5 per unit.
 *
 * @return array<string, mixed>
 */
function icaWipLine(array $overrides = []): array
{
    return array_merge([
        'item_type' => 'FINISHED_GOOD', 'product_label' => 'Bracket', 'quantity' => 100, 'direct_cost_unit' => 10, 'fixed_overhead_unit' => 4,
        'variable_overhead_unit' => 2, 'capacity_utilization' => 0.75, 'admin_commercial_unit' => 1.5,
    ], $overrides);
}

/**
 * @param  list<array<string, mixed>>  $lines
 * @return array<string, mixed>
 */
function icaWipPayload(string $standard, array $lines, int $month = 12): array
{
    return ['period_year' => 2027, 'period_month' => $month, 'accounting_standard' => $standard, 'lines' => $lines];
}

test('OIC 13 values the stock on the normal capacity and shows the sub-activity and administrative costs as excluded', function (): void {
    icaSetUp($this);

    $line = $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', [icaWipLine()]))
        ->assertCreated()
        ->assertJsonPath('meta.total_valuation', 1500.0)
        ->json('data.0');

    // Fixed overhead 4 × 75 % = 3 absorbed and 1 of idle capacity excluded; industrial overhead 2 + 3 = 5; unit value 10 + 5 = 15.
    expect($line['direct_cost_component'])->toBe(1000.0)
        ->and($line['indirect_industrial_overhead_component'])->toBe(500.0)
        ->and($line['excluded_sub_activity_cost'])->toBe(100.0)
        ->and($line['excluded_admin_commercial_cost'])->toBe(150.0)
        ->and($line['unit_valuation'])->toBe(15.0)
        ->and($line['total_valuation'])->toBe(1500.0)
        ->and($line['accounting_standard'])->toBe('IT_OIC13');
});

test('the Swiss valuation reports the Herstellkosten with the whole fixed overhead and the Selbstkosten tier excluded', function (): void {
    icaSetUp($this);

    $line = $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('CH_BAB_FER', [icaWipLine()]))->assertCreated()->json('data.0');

    expect($line['indirect_industrial_overhead_component'])->toBe(600.0)
        ->and($line['excluded_sub_activity_cost'])->toBe(0.0)
        ->and($line['excluded_admin_commercial_cost'])->toBe(150.0)
        ->and($line['unit_valuation'])->toBe(16.0)
        ->and($line['total_valuation'])->toBe(1600.0);
});

test('a work in process line is valued at its completion percentage', function (): void {
    icaSetUp($this);

    $line = $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', [
        icaWipLine(['item_type' => 'WIP_SEMILAVORATO', 'quantity' => 10, 'direct_cost_unit' => 20, 'fixed_overhead_unit' => 0, 'variable_overhead_unit' => 0, 'admin_commercial_unit' => 0, 'completion_percentage' => 50]),
    ]))->assertCreated()->json('data.0');

    expect($line['unit_valuation'])->toBe(10.0)->and($line['total_valuation'])->toBe(100.0)->and($line['item_type'])->toBe('WIP_SEMILAVORATO');
});

test('generating a period again replaces the lines that were not exported', function (): void {
    icaSetUp($this);

    $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', [icaWipLine(), icaWipLine(['product_label' => 'Plate'])]))->assertCreated();
    $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', [icaWipLine()]))->assertCreated();

    expect(DB::table('wip_inventory_valuations')->whereNull('deleted_at')->count())->toBe(1);
    $this->getJson(ICA_API.'/wip-valuations?fiscal_year=2027&period_month=12&accounting_standard=IT_OIC13')->assertOk()->assertJsonCount(1, 'data');
});

test('the valuation is exported as JSON, CSV, Excel and PDF in the language of the user', function (): void {
    icaSetUp($this);
    $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', [icaWipLine()]))->assertCreated();
    $query = '?fiscal_year=2027&period_month=12&accounting_standard=IT_OIC13&format=';

    $json = $this->get(ICA_API.'/wip-valuations/export'.$query.'json', ['Accept' => 'application/json'])->assertOk();
    expect(json_decode((string) $json->getContent(), true)['total'])->toBe(1500.0);

    $csv = $this->get(ICA_API.'/wip-valuations/export'.$query.'csv')->assertOk();
    expect((string) $csv->getContent())->toContain('Item;Type;Quantity')->toContain('Bracket');

    $xlsx = $this->get(ICA_API.'/wip-valuations/export'.$query.'xlsx')->assertOk();
    expect(substr((string) $xlsx->getContent(), 0, 2))->toBe('PK');

    $pdf = $this->get(ICA_API.'/wip-valuations/export'.$query.'pdf')->assertOk();
    expect(substr((string) $pdf->getContent(), 0, 4))->toBe('%PDF');

    expect(DB::table('wip_inventory_valuations')->whereNotNull('exported_at')->count())->toBe(1);
});

test('an export of a period without valuation is not found and an unknown format is refused', function (): void {
    icaSetUp($this);

    $this->getJson(ICA_API.'/wip-valuations/export?fiscal_year=2027&period_month=12&accounting_standard=IT_OIC13&format=csv')
        ->assertNotFound()
        ->assertJsonPath('code', 'valuation_not_found');
    $this->getJson(ICA_API.'/wip-valuations/export?fiscal_year=2027&period_month=12&accounting_standard=IT_OIC13&format=docx')
        ->assertUnprocessable()
        ->assertJsonPath('code', 'invalid_export_request');
});

test('the valuation request is validated', function (): void {
    icaSetUp($this);

    $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', []))->assertUnprocessable()->assertJsonValidationErrors(['lines']);
    $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', [icaWipLine(['item_type' => 'RAW'])]))->assertUnprocessable()->assertJsonValidationErrors(['lines.0.item_type']);
    $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', [icaWipLine(['completion_percentage' => 120])]))->assertUnprocessable()->assertJsonValidationErrors(['lines.0.completion_percentage']);
});

test('a read-only accountant reads the valuation but cannot generate it', function (): void {
    icaSetUp($this, 'accountant_readonly');

    $this->getJson(ICA_API.'/wip-valuations')->assertOk();
    $this->postJson(ICA_API.'/wip-valuations/generate', icaWipPayload('IT_OIC13', [icaWipLine()]))->assertForbidden();
});
