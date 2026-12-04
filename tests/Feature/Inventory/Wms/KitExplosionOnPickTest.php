<?php

declare(strict_types=1);

use App\Models\Product;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Contracts\KitExplosionResolver;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\StockReservation;
use Modules\ProductCatalog\Models\CatalogKitComponent;
use Modules\ProductCatalog\Services\InventoryKitExplosionAdapter;

require_once __DIR__.'/wms_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    $this->warehouse = logisticsWarehouse(['is_primary' => false]);
    $this->storage = logisticsBin($this->warehouse, bin: 'B1');
    $this->shipping = logisticsBin($this->warehouse, 'shipping', bin: 'S1');
});

/**
 * A phantom kit (never stocked) made of [component product, quantity] pairs.
 *
 * @param  list<array{0: Product, 1: string}>  $components
 */
function phantomKit(string $sku, array $components): Product
{
    $kit = Product::create(['sku' => $sku, 'name' => 'Kit '.$sku, 'cost_price' => '0', 'sale_price' => '30', 'tax_rate' => 22, 'track_inventory' => false, 'kit_type' => 'phantom']);

    foreach ($components as $position => [$component, $quantity]) {
        CatalogKitComponent::create(['kit_id' => $kit->id, 'component_id' => $component->id, 'quantity' => $quantity, 'is_optional' => false, 'sort_order' => $position]);
    }

    return $kit;
}

test('the catalog binds the kit explosion contract of the warehouse flows', function (): void {
    expect(app(KitExplosionResolver::class))->toBeInstanceOf(InventoryKitExplosionAdapter::class);
});

test('a sales order line of a phantom kit reserves its components with quantities multiplied, the kit line staying the owner', function (): void {
    ['product' => $screw, 'item' => $screwItem] = wmsProduct('KIT-SCREW');
    ['product' => $plate, 'item' => $plateItem] = wmsProduct('KIT-PLATE');
    wmsReceive($this->storage, $screwItem, '20');
    wmsReceive($this->storage, $plateItem, '10');
    $kit = phantomKit('KIT-FIX', [[$screw, '3'], [$plate, '1']]);
    $order = wmsSalesOrder([[$kit, '2']]);
    $orderItem = $order->items()->sole();

    $lines = $this->postJson("/api/v1/inventory/sales-orders/{$order->id}/reserve", ['warehouse_id' => $this->warehouse->id])->assertOk()->json('data');

    expect($lines)->toHaveCount(2);
    $byItem = collect($lines)->keyBy('stock_item_id');
    expect($byItem[$screwItem->id]['reserved'])->toBe('6.0000')
        ->and($byItem[$screwItem->id]['kit_product_id'])->toBe($kit->id)
        ->and($byItem[$screwItem->id]['product_id'])->toBe($screw->id)
        ->and($byItem[$plateItem->id]['reserved'])->toBe('2.0000')
        ->and($byItem[$plateItem->id]['short'])->toBe('0.0000')
        ->and(StockReservation::query()->where('reserved_for_id', $orderItem->id)->count())->toBe(2);

    // Reserving again holds nothing new: each component remembers what it already holds.
    $again = collect($this->postJson("/api/v1/inventory/sales-orders/{$order->id}/reserve", ['warehouse_id' => $this->warehouse->id])->assertOk()->json('data'))->keyBy('stock_item_id');
    expect($again[$screwItem->id]['reserved'])->toBe('0.0000')->and($again[$screwItem->id]['already_reserved'])->toBe('6.0000');
});

test('a kit inside a kit explodes down to the leaves and a short component is reported, not invented', function (): void {
    ['product' => $a, 'item' => $aItem] = wmsProduct('NEST-A');
    ['product' => $b, 'item' => $bItem] = wmsProduct('NEST-B');
    wmsReceive($this->storage, $aItem, '100');
    wmsReceive($this->storage, $bItem, '3');
    $inner = phantomKit('NEST-INNER', [[$a, '2'], [$b, '1']]);
    $outer = phantomKit('NEST-OUTER', [[$inner, '2'], [$a, '1']]);
    $order = wmsSalesOrder([[$outer, '2']]);

    $lines = collect($this->postJson("/api/v1/inventory/sales-orders/{$order->id}/reserve", ['warehouse_id' => $this->warehouse->id])->assertOk()->json('data'))->keyBy('stock_item_id');

    // Per outer kit: inner x2 (a2 + b1 each) + a1 = a5, b2; two kits: a10, b4 (only 3 of b exist).
    expect($lines[$aItem->id]['open'])->toBe('10.0000')->and($lines[$aItem->id]['reserved'])->toBe('10.0000')
        ->and($lines[$bItem->id]['open'])->toBe('4.0000')->and($lines[$bItem->id]['reserved'])->toBe('3.0000')->and($lines[$bItem->id]['short'])->toBe('1.0000')
        ->and($lines[$aItem->id]['via_kits'])->toContain('NEST-OUTER');
});

test('a kit that contains itself through another kit is refused with 422 instead of looping', function (): void {
    ['product' => $part] = wmsProduct('LOOP-PART');
    $first = phantomKit('LOOP-1', [[$part, '1']]);
    $second = phantomKit('LOOP-2', [[$first, '1']]);
    // The catalog refuses this when components are saved; the rows are written directly to prove the explosion is cycle-safe on its own.
    CatalogKitComponent::create(['kit_id' => $first->id, 'component_id' => $second->id, 'quantity' => '1', 'is_optional' => false, 'sort_order' => 1]);
    $order = wmsSalesOrder([[$second, '1']]);

    $this->postJson("/api/v1/inventory/sales-orders/{$order->id}/reserve", ['warehouse_id' => $this->warehouse->id])->assertStatus(422);
    expect(StockReservation::query()->count())->toBe(0);
});

test('a wave picks the components of a kit line and every pick line names the kit', function (): void {
    ['product' => $screw, 'item' => $screwItem] = wmsProduct('WAVEKIT-SCREW');
    ['product' => $plate, 'item' => $plateItem] = wmsProduct('WAVEKIT-PLATE');
    logisticsBin($this->warehouse, aisle: 'A0', bin: 'A0');
    wmsReceive($this->storage, $screwItem, '20');
    wmsReceive($this->storage, $plateItem, '10');
    $kit = phantomKit('WAVEKIT', [[$screw, '3'], [$plate, '1']]);
    $order = wmsSalesOrder([[$kit, '2']]);

    $wave = $this->postJson('/api/v1/inventory/waves', ['warehouse_id' => $this->warehouse->id, 'staging_bin_id' => $this->shipping->id, 'sales_order_ids' => [$order->id]])->assertCreated()->json();

    $lines = StockPickLine::query()->where('stock_pick_list_id', $wave['pick_lists'][0]['id'])->get();
    $quantities = $lines->groupBy('stock_item_id')->map(static fn ($group): string => (string) $group->sum('quantity_to_pick'));

    expect($lines)->toHaveCount(2)
        ->and((float) $quantities[$screwItem->id])->toBe(6.0)
        ->and((float) $quantities[$plateItem->id])->toBe(2.0)
        ->and($lines->pluck('kit_product_id')->unique()->all())->toBe([$kit->id]);
});

test('a pick list asked for the stock item of a kit is generated from its components', function (): void {
    ['product' => $screw, 'item' => $screwItem] = wmsProduct('LIST-SCREW');
    wmsReceive($this->storage, $screwItem, '12');
    $kit = phantomKit('LISTKIT', [[$screw, '4']]);
    $kitItem = logisticsItem(['product_id' => $kit->id, 'sku' => 'LISTKIT', 'tracking_type' => 'none']);

    $list = $this->postJson('/api/v1/inventory/pick-lists', [
        'warehouse_id' => $this->warehouse->id,
        'items' => [['stock_item_id' => $kitItem->id, 'quantity' => 2]],
    ])->assertCreated()->json();

    $line = StockPickLine::query()->where('stock_pick_list_id', $list['id'])->sole();
    expect($line->stock_item_id)->toBe($screwItem->id)
        ->and((float) $line->quantity_to_pick)->toBe(8.0)
        ->and($line->kit_product_id)->toBe($kit->id);
});

test('a plain product line is untouched by the explosion and carries no kit trace', function (): void {
    ['product' => $product, 'item' => $item] = wmsProduct('PLAIN-1');
    wmsReceive($this->storage, $item, '5');
    $order = wmsSalesOrder([[$product, '2']]);

    $lines = $this->postJson("/api/v1/inventory/sales-orders/{$order->id}/reserve", ['warehouse_id' => $this->warehouse->id])->assertOk()->json('data');

    expect($lines)->toHaveCount(1)->and($lines[0]['kit_product_id'])->toBeNull()->and($lines[0]['reserved'])->toBe('2.0000');
});

test('kits of another company are not exploded for this one', function (): void {
    $foreignKit = wmsInOtherTenant(static function (): Product {
        ['product' => $part] = wmsProduct('FOREIGN-PART');

        return phantomKit('FOREIGN-KIT', [[$part, '2']]);
    });

    $resolved = app(KitExplosionResolver::class)->explode((string) $foreignKit->id, '1');

    // The product is not visible in this company: it resolves to itself and never to the foreign components.
    expect($resolved)->toHaveCount(1)->and($resolved[0]['product_id'])->toBe($foreignKit->id)->and($resolved[0]['via_kits'])->toBe([]);
});
