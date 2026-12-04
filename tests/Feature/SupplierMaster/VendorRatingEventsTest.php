<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\SupplierMaster\Models\RatingSnapshot;

require_once dirname(__DIR__).'/Procurement/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

const VRE_BASE = '/api/v1/procurement/supplier-master';

beforeEach(function (): void {
    $this->tenant = procTenant('Rating Fornitori');
    $this->buyer = procMember($this->tenant, 'admin');
    $this->receiver = procMember($this->tenant, 'procurement_manager');
    procActAs($this->buyer, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An approved order whose promised date is already past.
 *
 * @return array{order: string, line: string, supplier: string, warehouse: string}
 */
function vreLateOrder(object $tenant, string $quantity, int $daysLate): array
{
    $supplier = procSupplier('Fornitore Rating');
    ['warehouse' => $warehouse, 'catalog_id' => $catalog] = procStockedCatalog($tenant, $supplier, 'VRE-'.strtoupper(Str::random(4)));
    $order = procOrder($supplier, [['quantity_ordered' => $quantity, 'unit_price' => '2.50', 'supplier_catalog_id' => $catalog, 'tax_rate' => '22']], [
        'order_date' => now()->subDays($daysLate + 10)->toDateString(),
        'expected_delivery_date' => now()->subDays($daysLate)->toDateString(),
    ]);
    test()->postJson("/api/v1/procurement/purchase-orders/{$order}/submit-approval")->assertOk()->assertJsonPath('status', 'approved');

    return ['order' => $order, 'line' => (string) PurchaseOrder::find($order)->lines()->sole()->id, 'supplier' => $supplier, 'warehouse' => (string) $warehouse->id];
}

test('a late and partial delivery gives a zero OTIF and a goods receipt snapshots the rating by itself', function (): void {
    $data = vreLateOrder($this->tenant, '10', 5);

    procActAs($this->receiver, $this->tenant);
    $this->postJson("/api/v1/procurement/purchase-orders/{$data['order']}/goods-receipt", [
        'supplier_delivery_note_ref' => 'DDT-VRE-1', 'received_date' => now()->toDateString(), 'warehouse_id' => $data['warehouse'],
        'lines' => [['purchase_order_line_id' => $data['line'], 'quantity_received' => '4']],
    ])->assertCreated();

    expect(RatingSnapshot::query()->where('supplier_id', $data['supplier'])->where('trigger', 'goods_receipt')->exists())->toBeTrue();

    procActAs($this->buyer, $this->tenant);
    $rating = $this->postJson(VRE_BASE."/suppliers/{$data['supplier']}/rating/recalculate")->assertOk()->json('data');

    expect($rating['components']['otif'])->toEqual(0)
        ->and($rating['components']['quality'])->toEqual(100)
        ->and($rating['components']['price'])->toBeNull()
        ->and($rating['sample']['receipt_lines'])->toBe(1);
});

test('the OTIF tolerance days and quantity percent turn a slightly late, slightly short delivery into an in-full on-time one', function (): void {
    $data = vreLateOrder($this->tenant, '10', 2);

    procActAs($this->receiver, $this->tenant);
    $this->postJson("/api/v1/procurement/purchase-orders/{$data['order']}/goods-receipt", [
        'supplier_delivery_note_ref' => 'DDT-VRE-2', 'received_date' => now()->toDateString(), 'warehouse_id' => $data['warehouse'],
        'lines' => [['purchase_order_line_id' => $data['line'], 'quantity_received' => '9']],
    ])->assertCreated();

    procActAs($this->buyer, $this->tenant);
    $this->postJson(VRE_BASE."/suppliers/{$data['supplier']}/rating/recalculate")->assertOk()->assertJsonPath('data.components.otif', 0.0);

    $settings = $this->getJson(VRE_BASE.'/settings')->json('data');
    $this->putJson(VRE_BASE.'/settings', [...$settings, 'otif_tolerance_days' => 3, 'otif_tolerance_percent' => 10])->assertOk();
    $this->postJson(VRE_BASE."/suppliers/{$data['supplier']}/rating/recalculate")->assertOk()->assertJsonPath('data.components.otif', 100.0);
});

test('an on-time, in-full delivery without rejections gives full OTIF and quality and a tier from the weights', function (): void {
    $data = vreLateOrder($this->tenant, '10', -3);

    procActAs($this->receiver, $this->tenant);
    $this->postJson("/api/v1/procurement/purchase-orders/{$data['order']}/goods-receipt", [
        'supplier_delivery_note_ref' => 'DDT-VRE-3', 'received_date' => now()->toDateString(), 'warehouse_id' => $data['warehouse'],
        'lines' => [['purchase_order_line_id' => $data['line'], 'quantity_received' => '10']],
    ])->assertCreated();

    procActAs($this->buyer, $this->tenant);
    $rating = $this->postJson(VRE_BASE."/suppliers/{$data['supplier']}/rating/recalculate")->assertOk()->json('data');

    expect($rating['components']['otif'])->toEqual(100)
        ->and($rating['components']['quality'])->toEqual(100)
        ->and($rating['weights'])->toBe(['otif' => 35, 'quality' => 30, 'price' => 15, 'compliance' => 20]);

    // Compliance has no valid certificate (0 %), so the weighted score is (35 + 30) / 85.
    expect($rating['score'])->toEqualWithDelta(76.47, 0.01)->and($rating['tier'])->toBe('B');
});
