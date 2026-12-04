<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/ManufacturingCostingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mfgSetUp($this);
    $this->product = mfgProductSetUp($this);

    // One settled order (variance 19) and one order still in WIP with 20 steel issued (200).
    $this->settled = mfcCompletedOrder($this);
    $this->postJson(MFC_API."/orders/{$this->settled['id']}/settle", [])->assertOk();

    $this->open = mfcReleasedOrder($this, '5');
    $this->postJson("/api/v1/manufacturing/production-orders/{$this->open['id']}/issues", ['lines' => [['line_id' => $this->open['steel_line'], 'quantity' => '10']]])->assertCreated();
});

test('the variance analysis reports the KPIs of the settled orders', function (): void {
    $this->getJson(MFC_API.'/reports/variance-analysis')->assertOk()
        ->assertJsonPath('data.kpis.orders_count', '1')
        ->assertJsonPath('data.kpis.standard_cost', '400.0000')
        ->assertJsonPath('data.kpis.actual_cost', '419.0000')
        ->assertJsonPath('data.kpis.total_variance', '19.0000')
        ->assertJsonPath('data.kpis.unfavorable_variance', '19.0000')
        ->assertJsonPath('data.kpis.favorable_variance', '0.0000')
        ->assertJsonPath('data.kpis.material_variance', '10.0000')
        ->assertJsonPath('data.kpis.conversion_variance', '9.0000')
        ->assertJsonPath('data.kpis.wip_balance', '100.0000');
});

test('the Pareto ranks the variances by cause, work center and item with the cumulative percentage', function (): void {
    $report = $this->getJson(MFC_API.'/reports/variance-analysis')->assertOk();
    $causes = collect($report->json('data.pareto.category'));

    expect($causes->pluck('key')->all())->toBe(['material_usage_variance', 'labor_efficiency_variance', 'overhead_absorption_variance'])
        ->and($causes->pluck('value')->all())->toBe(['10.0000', '6.0000', '3.0000'])
        ->and($causes->last()['cumulative_percentage'])->toBe('100.00')
        ->and($causes->first()['cumulative_percentage'])->toBe('52.63');

    $workCenters = $report->json('data.pareto.work_center');
    expect($workCenters)->toHaveCount(1)->and($workCenters[0]['value'])->toBe('6.0000')->and($workCenters[0]['label'])->toContain('WC-ASSY');

    $items = $report->json('data.pareto.item');
    expect($items)->toHaveCount(1)->and($items[0]['value'])->toBe('19.0000')->and($items[0]['label'])->toContain('FG-PUMP');
});

test('the waterfall goes from the standard cost through every variance to the actual cost', function (): void {
    $steps = collect($this->getJson(MFC_API.'/reports/variance-analysis')->assertOk()->json('data.waterfall'));

    expect($steps)->toHaveCount(11)
        ->and($steps->first())->toBe(['key' => 'standard_cost', 'type' => 'total', 'value' => '400.0000'])
        ->and($steps->last())->toBe(['key' => 'actual_cost', 'type' => 'total', 'value' => '419.0000']);
});

test('the report is filtered by category, period and item', function (): void {
    $labor = $this->getJson(MFC_API.'/reports/variance-analysis?category=labor')->assertOk();
    expect(collect($labor->json('data.pareto.category'))->pluck('key')->all())->toBe(['labor_efficiency_variance'])
        ->and(collect($labor->json('data.waterfall'))->last()['value'])->toBe('406.0000');

    $this->getJson(MFC_API.'/reports/variance-analysis?from='.now()->addDay()->toDateString())->assertOk()->assertJsonPath('data.kpis.orders_count', '0');
    $this->getJson(MFC_API.'/reports/variance-analysis?item_id='.$this->product['steel']->id)->assertOk()->assertJsonPath('data.kpis.orders_count', '0');
    $this->getJson(MFC_API.'/reports/variance-analysis?item_id='.$this->product['fg']->id.'&work_center_id='.$this->product['wc']->id)->assertOk()->assertJsonPath('data.kpis.orders_count', '1');
    $this->getJson(MFC_API.'/reports/variance-analysis?category=bogus')->assertUnprocessable()->assertJsonValidationErrors(['category']);
});

test('the WIP schedule values the open orders under the Italian and the Swiss standard and keeps the non-production cost apart', function (): void {
    $italian = $this->getJson(MFC_API.'/reports/wip-valuation?standard=italian_oic13_tuir')->assertOk()
        ->assertJsonPath('data.standard', 'italian_oic13_tuir')
        ->assertJsonPath('data.legal_basis', 'OIC 13 / art. 92 TUIR')
        ->assertJsonCount(1, 'data.rows')
        ->assertJsonPath('data.rows.0.order_number', fn (string $number): bool => $number !== '')
        ->assertJsonPath('data.rows.0.direct_production_cost', '100.0000')
        ->assertJsonPath('data.rows.0.absorbed_industrial_overhead', '0.0000')
        ->assertJsonPath('data.rows.0.excluded_non_production_cost', '8.0000')
        ->assertJsonPath('data.rows.0.valuation', '100.0000')
        ->assertJsonPath('data.totals.valuation', '100.0000');

    $swiss = $this->getJson(MFC_API.'/reports/wip-valuation?standard=swiss_co_fer17')->assertOk()
        ->assertJsonPath('data.legal_basis', 'Art. 960c CO / Swiss GAAP FER 17')
        ->assertJsonPath('data.totals.production_cost', '100.0000');

    expect($italian->json('data.rows.0.wip_balance'))->toBe('100.0000')->and($swiss->json('data.totals.write_down'))->toBe('0.0000');
});

test('the report is exported as csv, xlsx, pdf and json', function (): void {
    $csv = $this->get(MFC_API.'/reports/export?dataset=variance&format=csv')->assertOk();
    expect($csv->headers->get('Content-Type'))->toContain('text/csv')
        ->and($csv->headers->get('Content-Disposition'))->toContain('manufacturing-costing-variance-')
        ->and($csv->getContent())->toContain('Total variance')
        ->and($csv->getContent())->toContain('19.0000');

    $json = $this->get(MFC_API.'/reports/export?dataset=wip&format=json')->assertOk();
    expect(json_decode($json->getContent(), true)['wip_schedule']['rows'])->toHaveCount(1);

    expect($this->get(MFC_API.'/reports/export?dataset=wip&format=xlsx')->assertOk()->headers->get('Content-Type'))->toContain('spreadsheetml')
        ->and($this->get(MFC_API.'/reports/export?dataset=variance&format=pdf')->assertOk()->headers->get('Content-Type'))->toContain('application/pdf');

    $this->getJson(MFC_API.'/reports/export?format=docx')->assertUnprocessable()->assertJsonValidationErrors(['format']);
});

test('the reports of a company never show the orders of another company', function (): void {
    mfgActAs($this, mfgUser($this, 'owner', $this->otherTenant), $this->otherTenant);

    $this->getJson(MFC_API.'/reports/variance-analysis')->assertOk()->assertJsonPath('data.kpis.orders_count', '0')->assertJsonPath('data.kpis.wip_balance', '0.0000')->assertJsonCount(0, 'data.wip_schedule.rows');
});
