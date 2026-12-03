<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\InventoryCostLayer;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\ManufacturingCosting\Models\ProductionCostVarianceBreakdown;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;

require_once __DIR__.'/ManufacturingCostingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mfgSetUp($this);
    $this->product = mfgProductSetUp($this);
});

/**
 * Standard 220 / 120 / 60 (material / labor / overhead) for the 10 units; actual 230 / 126 / 63; variances 10 / 6 / 3.
 */
test('the settlement preview shows the split of the WIP and the variance decomposition without posting anything', function (): void {
    $order = mfcCompletedOrder($this);

    $preview = $this->postJson(MFC_API."/orders/{$order['id']}/settlement/preview", ['valuation_method' => 'standard_cost'])->assertOk()
        ->assertJsonPath('data.preview', true)
        ->assertJsonPath('data.valuation_method', 'standard_cost')
        ->assertJsonPath('data.standard_for_output', '400.0000')
        ->assertJsonPath('data.actual.gross_total', '419.0000')
        ->assertJsonPath('data.actual.main_product', '419.0000')
        ->assertJsonPath('data.total_variance', '19.0000')
        ->assertJsonPath('data.finished_goods_value', '400.0000')
        ->assertJsonPath('data.identity_holds', true);

    expect($preview->json('data.variance_totals.material_usage_variance'))->toBe('10.0000')
        ->and($preview->json('data.variance_totals.labor_efficiency_variance'))->toBe('6.0000')
        ->and($preview->json('data.variance_totals.overhead_absorption_variance'))->toBe('3.0000');

    $this->postJson(MFC_API."/orders/{$order['id']}/settlement/preview", ['valuation_method' => 'actual_cost'])->assertOk()
        ->assertJsonPath('data.valuation_method', 'actual_cost')
        ->assertJsonPath('data.finished_goods_value', '419.0000')
        ->assertJsonPath('data.actual_unit_cost', '41.900000')
        ->assertJsonPath('data.standard_unit_cost', '40.000000');

    expect(MfgProductionOrder::query()->findOrFail($order['id'])->status)->toBe('completed')
        ->and(ProductionCostVarianceBreakdown::query()->count())->toBe(0)
        ->and(mfgLedgerBalance((string) $this->tenant->id, '5910'))->toBe('0.00');
});

test('settling at standard cost keeps the finished goods at standard and posts the decomposed variance to the variance accounts', function (): void {
    $order = mfcCompletedOrder($this);
    $id = $order['id'];

    $this->postJson(MFC_API."/orders/{$id}/settle", ['valuation_method' => 'standard_cost'])->assertOk()
        ->assertJsonPath('data.preview', false)
        ->assertJsonPath('data.valuation_method', 'standard_cost')
        ->assertJsonPath('data.finished_goods_value', '400.0000')
        ->assertJsonPath('data.total_variance', '19.0000');

    $ledger = ProductionOrderCostLedger::query()->where('production_order_id', $id)->firstOrFail();
    expect($ledger->status->value)->toBe('settled_closed')
        ->and($ledger->current_wip_balance)->toBe('0.0000')
        ->and($ledger->settled_finished_goods_value)->toBe('400.0000')
        ->and($ledger->total_variance_amount)->toBe('19.0000')
        ->and($ledger->actual_unit_cost)->toBe('41.900000')
        ->and($ledger->settled_at)->not->toBeNull()
        ->and(MfgProductionOrder::query()->findOrFail($id)->status)->toBe('closed');

    $tenantId = (string) $this->tenant->id;
    expect(mfgLedgerBalance($tenantId, '1210'))->toBe('0.00')
        ->and(mfgLedgerBalance($tenantId, '5910'))->toBe('10.00')
        ->and(mfgLedgerBalance($tenantId, '5920'))->toBe('6.00')
        ->and(mfgLedgerBalance($tenantId, '5930'))->toBe('3.00');

    $order = ProductionCostVarianceBreakdown::query()->where('production_order_id', $id)->where('scope', 'order')->firstOrFail();
    expect($order->material_usage_variance)->toBe('10.0000')
        ->and($order->labor_efficiency_variance)->toBe('6.0000')
        ->and($order->overhead_absorption_variance)->toBe('3.0000')
        ->and($order->total_variance)->toBe('19.0000')
        ->and(bcadd((string) $order->standard_cost_for_output, (string) $order->total_variance, 4))->toBe(bcadd((string) $order->actual_cost, '0', 4));

    $this->getJson(MFC_API."/orders/{$id}/variances")->assertOk()->assertJsonPath('data.0.scope', 'order')->assertJsonPath('data.0.total_variance', 19.0);
    $this->getJson(MFC_API."/orders/{$id}/entries?entry_type=variance_posting")->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.wip_balance_after', 0.0);
});

test('the sum of all variances of every line equals the order variance', function (): void {
    $order = mfcCompletedOrder($this);
    $this->postJson(MFC_API."/orders/{$order['id']}/settle", [])->assertOk();

    $rows = ProductionCostVarianceBreakdown::query()->where('production_order_id', $order['id'])->get();
    $orderRow = $rows->firstWhere('scope', 'order');
    $lineTotal = $rows->where('scope', 'line')->reduce(static fn (string $sum, ProductionCostVarianceBreakdown $row): string => bcadd($sum, (string) $row->total_variance, 4), '0');

    expect($rows->where('scope', 'line'))->not->toBeEmpty()->and($lineTotal)->toBe((string) $orderRow->total_variance);
});

test('settling at actual cost capitalises the WIP into the finished goods and posts no variance', function (): void {
    $order = mfcCompletedOrder($this);
    $id = $order['id'];

    $this->postJson(MFC_API."/orders/{$id}/settle", ['valuation_method' => 'actual_cost'])->assertOk()
        ->assertJsonPath('data.valuation_method', 'actual_cost')
        ->assertJsonPath('data.finished_goods_value', '419.0000')
        ->assertJsonPath('data.actual_unit_cost', '41.900000');

    $ledger = ProductionOrderCostLedger::query()->where('production_order_id', $id)->firstOrFail();
    $tenantId = (string) $this->tenant->id;
    expect($ledger->status->value)->toBe('settled_closed')
        ->and($ledger->valuation_method->value)->toBe('actual_cost')
        ->and($ledger->settled_finished_goods_value)->toBe('419.0000')
        ->and(MfgProductionOrder::query()->findOrFail($id)->status)->toBe('closed')
        ->and(mfgLedgerBalance($tenantId, '1210'))->toBe('0.00')
        ->and(mfgLedgerBalance($tenantId, '5910'))->toBe('0.00')
        ->and(mfgLedgerBalance($tenantId, '5920'))->toBe('0.00')
        ->and(mfgLedgerBalance($tenantId, '5930'))->toBe('0.00');

    // FIFO layers of the receipt carry the 19 left in WIP (1.90 per unit) when the item is layer costed.
    $layer = InventoryCostLayer::withoutGlobalScopes()->where('stock_item_id', $this->product['fg']->stock_item_id)->first();
    if ($layer !== null) {
        expect((float) $layer->landed_cost_unit)->toBe(1.9);
    }
});

test('co-products take their share of the actual joint cost into stock and the main product keeps the rest', function (): void {
    $co = mfgItem($this, 'CO-OFFCUT', 'raw_material');
    $this->postJson(MFC_API.'/co-product-rules', [
        'bom_id' => $this->product['bom_id'], 'product_item_id' => $this->product['fg']->id, 'product_type' => 'main_product', 'allocation_method' => 'relative_sales_value',
        'output_ratio_qty' => 1, 'unit_sales_price' => 6,
    ])->assertCreated();
    $this->postJson(MFC_API.'/co-product-rules', [
        'bom_id' => $this->product['bom_id'], 'product_item_id' => $co->id, 'product_type' => 'co_product', 'allocation_method' => 'relative_sales_value',
        'output_ratio_qty' => 1, 'unit_sales_price' => 4,
    ])->assertCreated();

    $order = mfcCompletedOrder($this);
    $id = $order['id'];

    // 40 % of the 419 charged to the order goes to the 10 co-product units, 251.40 stays with the main product.
    $this->postJson(MFC_API."/orders/{$id}/settlement/preview", [])->assertOk()
        ->assertJsonPath('data.co_products.0.share_percentage', '40.0000')
        ->assertJsonPath('data.co_products.0.allocated_cost', '167.6000')
        ->assertJsonPath('data.co_products.0.quantity', '10.0000')
        ->assertJsonPath('data.actual.main_product', '251.4000')
        ->assertJsonPath('data.identity_holds', true);

    $this->postJson(MFC_API."/orders/{$id}/settle", [])->assertOk();

    $ledger = ProductionOrderCostLedger::query()->where('production_order_id', $id)->firstOrFail();
    expect(mfgQuantities($co, $this->warehouse)['on_hand'])->toBe('10.0000')
        ->and($ledger->co_product_allocated_cost)->toBe('167.6000')
        ->and($ledger->current_wip_balance)->toBe('0.0000')
        ->and(mfgLedgerBalance((string) $this->tenant->id, '1210'))->toBe('0.00')
        ->and(MfgItem::query()->findOrFail($co->id)->item_code)->toBe('CO-OFFCUT');
});

test('only a completed order can be settled and only once', function (): void {
    $order = mfcReleasedOrder($this);

    $this->postJson(MFC_API."/orders/{$order['id']}/settle", [])->assertUnprocessable()->assertJsonPath('code', 'order_not_completed');

    $completed = mfcCompletedOrder($this);
    $this->postJson(MFC_API."/orders/{$completed['id']}/settle", [])->assertOk();
    $this->postJson(MFC_API."/orders/{$completed['id']}/settle", [])->assertConflict()->assertJsonPath('code', 'order_already_settled');
    $this->postJson(MFC_API."/orders/{$completed['id']}/entries", ['entry_type' => 'labor_time', 'amount' => 5])->assertUnprocessable()->assertJsonPath('code', 'order_not_open');
});

test('settling needs the settle ability: finance roles or the permission', function (): void {
    $order = mfcCompletedOrder($this);

    mfgActAs($this, mfgUser($this, 'operations_manager'));
    $this->postJson(MFC_API."/orders/{$order['id']}/settle", [])->assertForbidden();
    // Reading the preview needs read access only.
    $this->postJson(MFC_API."/orders/{$order['id']}/settlement/preview", [])->assertOk();

    mfgActAs($this, $this->reader);
    $this->postJson(MFC_API."/orders/{$order['id']}/settle", [])->assertOk();
});

test('the cost sheet of an order reports the stored waterfall once it is settled', function (): void {
    $order = mfcCompletedOrder($this);
    $this->postJson(MFC_API."/orders/{$order['id']}/settle", [])->assertOk();

    $sheet = $this->getJson(MFC_API."/orders/{$order['id']}")->assertOk()->assertJsonPath('data.is_settled', true)->assertJsonPath('data.wip_balance', 0.0);
    $steps = collect($sheet->json('data.waterfall'));

    expect($steps)->toHaveCount(11)
        ->and($steps->first()['key'])->toBe('standard_cost')
        ->and($steps->first()['value'])->toBe(400.0)
        ->and($steps->last()['key'])->toBe('actual_cost')
        ->and($steps->last()['value'])->toBe(419.0)
        ->and(round($steps->where('type', 'delta')->sum('value'), 4))->toBe(19.0);
});
