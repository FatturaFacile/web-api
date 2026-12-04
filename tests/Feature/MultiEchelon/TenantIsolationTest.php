<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Models\AbcXyzClassification;
use Modules\MultiEchelonInventory\Models\InterBranchTransferSuggestion;
use Modules\MultiEchelonInventory\Models\InventoryOptimizationPolicy;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;

require_once __DIR__.'/MultiEchelonSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    meioSetUp($this);
    meioRecalculate($this);
    $this->suggestionId = meioTransfers($this)['FAST-1']['id'];
    $this->calculationId = meioParameter($this, 'FAST-1', $this->branch->id)['id'];
});

it('never shows the optimization of one company to another', function (): void {
    billingActor($this, 'admin', $this->otherTenant);

    $matrix = $this->getJson(MEIO_API.'/matrix')->assertOk()->json('data');

    expect($matrix['totals']['items'])->toBe(0)
        ->and($matrix['calculated_at'])->toBeNull();

    $this->getJson(MEIO_API.'/matrix/items')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(MEIO_API.'/parameters')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(MEIO_API.'/transfers')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(MEIO_API.'/seasonal-indices')->assertOk()->assertJsonPath('data', []);

    $analytics = $this->getJson(MEIO_API.'/analytics')->assertOk()->json('data');
    expect($analytics['immobilized_capital'])->toEqual(0)
        ->and($analytics['cogs_annual'])->toEqual(0);

    $simulation = $this->postJson(MEIO_API.'/simulate', ['service_levels' => ['AX' => 99.9]])->assertOk()->json('data');
    expect($simulation['delta_working_capital'])->toEqual(0);
});

it('does not let one company read or decide the records of another', function (): void {
    billingActor($this, 'admin', $this->otherTenant);

    $this->getJson(MEIO_API.'/parameters/'.$this->calculationId)->assertNotFound();
    $this->postJson(MEIO_API.'/transfers/'.$this->suggestionId.'/approve')->assertNotFound();
    $this->postJson(MEIO_API.'/transfers/'.$this->suggestionId.'/reject')->assertNotFound();

    $result = $this->postJson(MEIO_API.'/transfers/bulk-approve', ['ids' => [$this->suggestionId]])->assertOk()->json('data');
    expect($result['approved'])->toBe(0)
        ->and($result['failed'])->toBe([['id' => $this->suggestionId, 'reason' => 'transfer_suggestion_unknown']]);

    expect(DB::table('inter_branch_transfer_suggestions')->where('id', $this->suggestionId)->value('status'))->toBe('PENDING')
        ->and(DB::table('transfer_orders')->count())->toBe(0);
});

it('does not take the warehouses of another company', function (): void {
    [$foreign] = meioWarehouse($this->otherTenant, 'OTH', false);

    $this->getJson(MEIO_API.'/matrix?warehouse_id='.$foreign->id)->assertUnprocessable()->assertJsonValidationErrors('warehouse_id');
    $this->getJson(MEIO_API.'/parameters?warehouse_id='.$foreign->id)->assertUnprocessable()->assertJsonValidationErrors('warehouse_id');
    $this->getJson(MEIO_API.'/analytics?warehouse_id='.$foreign->id)->assertUnprocessable()->assertJsonValidationErrors('warehouse_id');
    $this->postJson(MEIO_API.'/simulate', ['warehouse_id' => $foreign->id, 'service_levels' => ['AX' => 99.9]])->assertUnprocessable()->assertJsonValidationErrors('warehouse_id');
});

it('keeps a policy and a recalculation of its own for each company', function (): void {
    $other = billingActor($this, 'admin', $this->otherTenant);
    [$foreign, $foreignBin] = meioWarehouse($this->otherTenant, 'OTH', true);
    $item = meioItem($this->otherTenant, 'OTHER-1', 4.0);
    meioStock($this->otherTenant, $item, $foreignBin, 70);
    meioIssue($this->otherTenant, $item, $foreignBin, 9, '2026-05-02');

    $this->putJson(MEIO_API.'/policies', ['excess_stock_days' => 15, 'service_levels' => ['AX' => 97]])->assertOk();
    $summary = meioRecalculate($this);

    // One warehouse, one item: 1 company + 1 warehouse classification, 1 parameter row, nobody to lend to.
    expect($summary['classified'])->toBe(2)
        ->and($summary['calculated'])->toBe(1)
        ->and($summary['transfer_suggestions'])->toBe(0)
        ->and(DB::table('abc_xyz_classifications')->where('tenant_id', $this->otherTenant->id)->count())->toBe(2)
        ->and(DB::table('abc_xyz_classifications')->where('tenant_id', $this->tenant->id)->count())->toBe(6)
        ->and(DB::table('safety_stock_calculations')->where('tenant_id', $this->tenant->id)->count())->toBe(4)
        ->and(DB::table('inter_branch_transfer_suggestions')->where('tenant_id', $this->tenant->id)->whereNull('deleted_at')->count())->toBe(2);

    // The policy of the first company is untouched.
    billingActAs($this, $this->admin);
    $policy = $this->getJson(MEIO_API.'/policies')->assertOk()->json('data.default');

    expect($policy['excess_stock_days'])->toBe(60)
        ->and($policy['service_levels']['AX'])->toEqual(99)
        ->and(meioIn($this, fn () => InventoryOptimizationPolicy::query()->count()))->toBe(1);

    billingActAs($this, $other, $this->otherTenant);
    expect($this->getJson(MEIO_API.'/policies')->json('data.default.excess_stock_days'))->toBe(15);
});

it('scopes every model of the module to the active company', function (): void {
    expect(meioIn($this, fn () => AbcXyzClassification::query()->count()))->toBe(6)
        ->and(meioIn($this, fn () => SafetyStockCalculation::query()->count()))->toBe(4)
        ->and(meioIn($this, fn () => InterBranchTransferSuggestion::query()->count()))->toBe(2);

    billingActor($this, 'admin', $this->otherTenant);

    expect(meioIn($this, fn () => AbcXyzClassification::query()->count(), $this->otherTenant))->toBe(0)
        ->and(meioIn($this, fn () => SafetyStockCalculation::query()->count(), $this->otherTenant))->toBe(0)
        ->and(meioIn($this, fn () => InterBranchTransferSuggestion::query()->count(), $this->otherTenant))->toBe(0)
        ->and(meioIn($this, fn () => InventoryOptimizationPolicy::query()->count(), $this->otherTenant))->toBe(0);
});
