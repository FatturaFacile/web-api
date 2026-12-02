<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Inventory\Contracts\DoubleEntryMovementServiceInterface;
use Modules\Inventory\DTOs\StockTransferDTO;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Models\WarehouseAisle;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Models\WarehouseRack;
use Modules\Inventory\Models\WarehouseZone;
use Modules\Inventory\Services\LotTraceabilityService;
use Modules\Invoicing\Models\SalesDeliveryNote;

require_once __DIR__.'/Wms/wms_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    $this->warehouse = logisticsWarehouse();
    $this->bin = logisticsBin($this->warehouse);
});

test('bidirectional DAG genealogy resolves multi-level upstream and downstream lineage in under 2 seconds', function (): void {
    $supplier = Contact::factory()->state(['tenant_id' => $this->tenant->id])->create(['company_name' => 'Acciaieria Milano Srl', 'type' => 'supplier']);
    $customer = Contact::factory()->state(['tenant_id' => $this->tenant->id])->create(['company_name' => 'Ospedale San Marco', 'type' => 'customer']);

    $rawItem = logisticsItem(['sku' => 'RAW-STEEL-01', 'tracking_type' => 'lot']);
    $subItem = logisticsItem(['sku' => 'SUB-VALVE-01', 'tracking_type' => 'lot']);
    $finProduct = Product::factory()->create(['tenant_id' => $this->tenant->id, 'sku' => 'FIN-PUMP-01', 'name' => 'Pump']);
    $finItem = logisticsItem(['sku' => 'FIN-PUMP-01', 'tracking_type' => 'serial', 'product_id' => $finProduct->id]);

    $rawLot = logisticsLot($rawItem, ['lot_number' => 'RAW-2026-A', 'supplier_id' => $supplier->id, 'supplier_lot_number' => 'SUP-991']);
    $subLot = logisticsLot($subItem, ['lot_number' => 'SUB-2026-B', 'lot_level' => 'semi_finished']);
    $finLot = logisticsLot($finItem, ['lot_number' => 'FIN-2026-C', 'lot_level' => 'finished_good']);

    $traceability = app(LotTraceabilityService::class);
    $traceability->link($subLot, $rawLot, ['quantity_consumed' => '5.0000']);
    $traceability->link($finLot, $subLot, ['quantity_consumed' => '2.0000']);

    $serial = StockSerialNumber::create([
        'tenant_id' => $this->tenant->id,
        'company_id' => $finItem->company_id,
        'stock_item_id' => $finItem->id,
        'lot_id' => $finLot->id,
        'serial_number' => 'SN-PUMP-0001',
        'status' => 'shipped',
        'compliance_status' => 'released',
        'customer_id' => $customer->id,
    ]);

    $ddt = SalesDeliveryNote::factory()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $customer->id, 'ddt_number' => 'DDT-2026-500']);
    DB::table('delivery_note_items')->insert([
        'id' => (string) Str::uuid7(),
        'tenant_id' => $this->tenant->id,
        'delivery_note_id' => $ddt->id,
        'product_id' => $finItem->product_id,
        'description' => $finItem->name,
        'quantity' => 1,
        'batch_number' => $finLot->lot_number,
        'serial_number' => $serial->serial_number,
        'created_at' => now(),
        'updated_at' => now(),
    ]);

    $graph = $this->getJson("/api/v1/inventory/lots/{$subLot->id}/graph?direction=both")
        ->assertOk()
        ->json();

    expect($graph['summary']['elapsed_ms'])->toBeLessThan(2000)
        ->and($graph['summary']['upstream_depth'])->toBeGreaterThanOrEqual(1)
        ->and($graph['summary']['downstream_depth'])->toBeGreaterThanOrEqual(1)
        ->and($graph['summary']['affected_customers_count'])->toBe(1)
        ->and($graph['summary']['affected_serials_count'])->toBe(1)
        ->and(collect($graph['nodes'])->pluck('node_type')->all())->toContain('supplier', 'raw_lot', 'finished_lot', 'serial', 'delivery_note', 'customer');
});

test('cycle detection prevents circular lot links', function (): void {
    $item = logisticsItem(['tracking_type' => 'lot']);
    $lotA = logisticsLot($item, ['lot_number' => 'CYCLE-A']);
    $lotB = logisticsLot($item, ['lot_number' => 'CYCLE-B']);

    $this->postJson("/api/v1/inventory/lots/{$lotB->id}/components", ['component_lot_id' => $lotA->id])->assertCreated();

    expect(fn () => app(LotTraceabilityService::class)->link($lotA, $lotB))
        ->toThrow(StockRuleViolation::class);
});

test('1-click precautionary block cascades downstream and enforces hard movement & picking guards', function (): void {
    $rawItem = logisticsItem(['sku' => 'RAW-CHEM-01', 'tracking_type' => 'lot']);
    $finItem = logisticsItem(['sku' => 'FIN-KIT-01', 'tracking_type' => 'lot']);
    $rawLot = logisticsLot($rawItem, ['lot_number' => 'CHEM-001']);
    $finLot = logisticsLot($finItem, ['lot_number' => 'KIT-001']);

    app(LotTraceabilityService::class)->link($finLot, $rawLot, ['quantity_consumed' => '1.0000']);
    wmsReceive($this->bin, $finItem, '10', $finLot->id);

    $serial = StockSerialNumber::create([
        'tenant_id' => $this->tenant->id,
        'company_id' => $finItem->company_id,
        'stock_item_id' => $finItem->id,
        'lot_id' => $finLot->id,
        'serial_number' => 'SN-KIT-900',
        'status' => 'in_stock',
        'compliance_status' => 'released',
        'current_warehouse_bin_id' => $this->bin->id,
    ]);

    // 1-click precautionary block with cascade
    $this->postJson("/api/v1/inventory/lots/{$rawLot->id}/block", [
        'reason' => 'Supplier contamination alert',
        'compliance_status' => 'blocked',
        'cascade_downstream' => true,
    ])->assertOk()
        ->assertJsonPath('compliance_status', 'blocked')
        ->assertJsonPath('is_quarantined', true);

    expect($finLot->fresh()->compliance_status)->toBe('blocked')
        ->and($finLot->fresh()->is_quarantined)->toBeTrue()
        ->and($serial->fresh()->compliance_status)->toBe('blocked');

    // Attempt to move blocked lot to a standard bin must fail
    $secondBin = logisticsBin($this->warehouse, 'B-01');
    expect(fn () => app(DoubleEntryMovementServiceInterface::class)->executeTransfer(new StockTransferDTO(
        stockItemId: $finItem->id,
        sourceBinId: $this->bin->id,
        destinationBinId: $secondBin->id,
        quantity: 2,
        movementType: 'internal_transfer',
        lotId: $finLot->id,
    )))->toThrow(StockRuleViolation::class);

    // Moving blocked lot into a designated quarantine zone bin IS allowed
    $qZone = WarehouseZone::create([
        'tenant_id' => $this->tenant->id,
        'warehouse_id' => $this->warehouse->id,
        'code' => 'QUAR',
        'name' => 'Quarantine Zone',
        'zone_type' => 'quarantine',
    ]);
    $qAisle = WarehouseAisle::create(['tenant_id' => $this->tenant->id, 'warehouse_zone_id' => $qZone->id, 'code' => 'QA-1']);
    $qRack = WarehouseRack::create(['tenant_id' => $this->tenant->id, 'warehouse_aisle_id' => $qAisle->id, 'code' => 'QR-1']);
    $qBin = WarehouseBin::create(['tenant_id' => $this->tenant->id, 'warehouse_rack_id' => $qRack->id, 'code' => 'QB-1', 'barcode' => 'QB-1']);

    $movement = app(DoubleEntryMovementServiceInterface::class)->executeTransfer(new StockTransferDTO(
        stockItemId: $finItem->id,
        sourceBinId: $this->bin->id,
        destinationBinId: $qBin->id,
        quantity: 2,
        movementType: 'internal_transfer',
        lotId: $finLot->id,
    ));

    expect($movement->destination_location_id)->toBe($qBin->id);
});

test('CoA upload/download, warranty lookup/update, and recall dossier PDF/CSV exports work end to end', function (): void {
    Storage::fake('local');

    $item = logisticsItem(['sku' => 'MED-DEV-01', 'tracking_type' => 'serial']);
    $lot = logisticsLot($item, ['lot_number' => 'LOT-COA-01']);
    wmsReceive($this->bin, $item, '5', $lot->id);

    $this->postJson("/api/v1/inventory/lots/{$lot->id}/coa", [
        'file' => UploadedFile::fake()->create('coa-cert.pdf', 120, 'application/pdf'),
        'coa_reference' => 'COA-2026-7788',
    ])->assertOk()
        ->assertJsonPath('coa_reference', 'COA-2026-7788')
        ->assertJsonPath('has_coa', true);

    $this->get("/api/v1/inventory/lots/{$lot->id}/coa")->assertOk();

    $serial = StockSerialNumber::create([
        'tenant_id' => $this->tenant->id,
        'company_id' => $item->company_id,
        'stock_item_id' => $item->id,
        'lot_id' => $lot->id,
        'serial_number' => 'SN-WARRANTY-100',
        'status' => 'shipped',
        'compliance_status' => 'released',
        'warranty_months' => 24,
        'warranty_start_date' => now()->toDateString(),
        'warranty_end_date' => now()->addMonths(24)->toDateString(),
    ]);

    $this->getJson('/api/v1/inventory/serials/warranty-lookup?serial_number=SN-WARRANTY-100')
        ->assertOk()
        ->assertJsonPath('warranty_active', true)
        ->assertJsonPath('serial_number', 'SN-WARRANTY-100');

    $this->patchJson("/api/v1/inventory/serials/{$serial->id}/warranty", [
        'warranty_months' => 36,
    ])->assertOk()->assertJsonPath('warranty_months', 36);

    $this->getJson("/api/v1/inventory/lots/{$lot->id}/recall")
        ->assertOk()
        ->assertJsonStructure(['lot_id', 'lot_number', 'kpis', 'warehouse_breakdown', 'customer_deliveries', 'affected_serials']);

    $this->get("/api/v1/inventory/lots/{$lot->id}/recall/export?format=csv")
        ->assertOk()
        ->assertHeader('Content-Type', 'text/csv; charset=UTF-8');

    $this->get("/api/v1/inventory/lots/{$lot->id}/recall/export?format=pdf")
        ->assertOk()
        ->assertHeader('Content-Type', 'application/pdf');
});

test('RBAC denies precautionary block and recall actions when member lacks permissions', function (): void {
    $restrictedUser = User::factory()->create();
    $restrictedUser->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'viewer', 'permissions' => json_encode(['inventory.lots.view'])]);

    $item = logisticsItem(['tracking_type' => 'lot']);
    $lot = logisticsLot($item, ['lot_number' => 'RBAC-LOT-01']);
    Sanctum::actingAs($restrictedUser);

    $this
        ->postJson("/api/v1/inventory/lots/{$lot->id}/block", [
            'reason' => 'Unauthorized block attempt',
            'compliance_status' => 'blocked',
        ])
        ->assertForbidden();

    $this
        ->getJson("/api/v1/inventory/lots/{$lot->id}/recall")
        ->assertForbidden();
});
