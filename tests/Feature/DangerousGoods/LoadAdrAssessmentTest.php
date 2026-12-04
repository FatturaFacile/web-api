<?php

declare(strict_types=1);

use App\Contracts\AdrLoadAssessor;
use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\DangerousGoods\Application\Services\AdrLoadAssessmentAdapter;

require_once __DIR__.'/DangerousGoodsSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dgSetUp($this);
    config(['adr_load_assessment' => ['cross_dock' => 'block', 'dock_appointment' => 'warn', 'transport_order' => 'warn']]);
    $this->warehouse = logisticsWarehouse();
});

/**
 * A prohibited pair (flammable liquid with an oxidiser, ADR 7.5.2).
 *
 * @return array{0: Product, 1: Product}
 */
function adrLoadPair(object $test): array
{
    return [
        dgProduct($test, '1263-II'),
        dgProduct($test, '1942-III', ['content_per_unit' => 25, 'content_unit' => 'kg', 'density_kg_l' => null], 'Nitrato'),
    ];
}

/**
 * @param  list<array{0: Product, 1: string}>  $lines  product and inbound quantity
 * @return array<string, mixed>
 */
function adrCrossDockPayload(object $test, array $lines): array
{
    return [
        'warehouse_id' => $test->warehouse->id, 'inbound_reference' => 'PO-1', 'outbound_reference' => 'SO-1',
        'lines' => array_map(static fn (array $line): array => ['stock_item_id' => logisticsItem(['product_id' => $line[0]->id])->id, 'inbound_quantity' => $line[1]], $lines),
    ];
}

test('the dangerous goods module implements the platform load assessment contract', function (): void {
    expect(app(AdrLoadAssessor::class))->toBeInstanceOf(AdrLoadAssessmentAdapter::class);

    [$paint, $oxidiser] = adrLoadPair($this);
    $assessment = app(AdrLoadAssessor::class)->assess([['product_id' => $paint->id, 'quantity' => 1], ['product_id' => $oxidiser->id, 'quantity' => 1]]);

    expect($assessment->hasDangerousGoods)->toBeTrue()
        ->and($assessment->blocked)->toBeTrue()
        ->and($assessment->totalPoints)->toBeGreaterThan(0.0)
        ->and($assessment->violations)->toHaveCount(1)
        ->and($assessment->violations[0]['class_a'])->toBe('3')
        ->and($assessment->violations[0]['class_b'])->toBe('5.1');
});

test('a cross-dock consolidation of incompatible goods is refused in block mode with the conflicting pair', function (): void {
    [$paint, $oxidiser] = adrLoadPair($this);

    $this->postJson('/api/v1/wms/cross-dock-orders', adrCrossDockPayload($this, [[$paint, '1'], [$oxidiser, '1']]))
        ->assertStatus(422)
        ->assertJsonValidationErrors(['adr']);
});

test('a compatible cross-dock stores the ADR points and the check endpoint recomputes them', function (): void {
    [$paint] = adrLoadPair($this);
    $plain = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Carta', 'unit_measure' => 'PZ']);

    $order = $this->postJson('/api/v1/wms/cross-dock-orders', adrCrossDockPayload($this, [[$paint, '2'], [$plain, '5']]))
        ->assertCreated()
        ->assertJsonPath('data.adr.has_dangerous_goods', true)
        ->assertJsonPath('data.adr.blocked', false)
        ->json('data');

    expect($order['adr']['total_points'])->toBeGreaterThan(0);

    $this->postJson('/api/v1/wms/cross-dock-orders/'.$order['id'].'/adr-check')
        ->assertOk()
        ->assertJsonPath('data.adr.total_points', $order['adr']['total_points'])
        ->assertJsonPath('data.adr.violations', []);
});

test('in warn mode the cross-dock is stored with its incompatible pairs and the check reports them', function (): void {
    config(['adr_load_assessment.cross_dock' => 'warn']);
    [$paint, $oxidiser] = adrLoadPair($this);

    $this->postJson('/api/v1/wms/cross-dock-orders', adrCrossDockPayload($this, [[$paint, '1'], [$oxidiser, '1']]))
        ->assertCreated()
        ->assertJsonPath('data.adr.blocked', true)
        ->assertJsonPath('data.adr.violations.0.rule', 'prohibited');
});

test('a dock appointment keeps the ADR flag and points of its declared goods and recomputes them on change', function (): void {
    [$paint, $oxidiser] = adrLoadPair($this);
    $id = dockAppointmentAdr($this, [['product_id' => $paint->id, 'quantity' => 2]])
        ->assertCreated()
        ->assertJsonPath('data.adr.has_dangerous_goods', true)
        ->assertJsonPath('data.adr.blocked', false)
        ->json('data.id');

    $this->putJson('/api/v1/dock-scheduling/appointments/'.$id, ['adr_items' => [['product_id' => $paint->id, 'quantity' => 2], ['product_id' => $oxidiser->id, 'quantity' => 1]]])
        ->assertOk()
        ->assertJsonPath('data.adr.blocked', true)
        ->assertJsonPath('data.adr.violations.0.class_b', '5.1');

    $this->putJson('/api/v1/dock-scheduling/appointments/'.$id, ['adr_items' => []])
        ->assertOk()
        ->assertJsonPath('data.adr.has_dangerous_goods', false)
        ->assertJsonPath('data.adr.total_points', 0);
});

test('a transport order carries the ADR assessment of its declared goods', function (): void {
    [$paint, $oxidiser] = adrLoadPair($this);
    $base = [
        'origin_name' => 'Magazzino Nord', 'origin_location' => 'Via Roma 1, Milano', 'destination_name' => 'Cliente Sud', 'destination_location' => 'Via Napoli 9, Bari',
        'weight_kg' => '80', 'volume_cbm' => '2',
    ];

    $id = $this->postJson('/api/v1/transportation/transport-orders', [...$base, 'adr_items' => [['product_id' => $paint->id, 'quantity' => 3]]])
        ->assertCreated()
        ->assertJsonPath('data.adr.has_dangerous_goods', true)
        ->json('data.id');

    $this->putJson('/api/v1/transportation/transport-orders/'.$id, ['adr_items' => [['product_id' => $paint->id, 'quantity' => 3], ['product_id' => $oxidiser->id, 'quantity' => 1]]])
        ->assertOk()
        ->assertJsonPath('data.adr.blocked', true);

    // Fields that do not touch the goods keep the stored assessment.
    $this->putJson('/api/v1/transportation/transport-orders/'.$id, ['notes' => 'urgent'])
        ->assertOk()
        ->assertJsonPath('data.adr.blocked', true);
});

test('declared goods of another company are refused', function (): void {
    $foreign = dgInForeignTenant($this);

    $this->postJson('/api/v1/transportation/transport-orders', [
        'origin_name' => 'A', 'origin_location' => 'Via 1', 'destination_name' => 'B', 'destination_location' => 'Via 2', 'weight_kg' => '10',
        'adr_items' => [['product_id' => $foreign, 'quantity' => 1]],
    ])->assertStatus(422)->assertJsonValidationErrors(['adr_items.0.product_id']);

    dockAppointmentAdr($this, [['product_id' => $foreign, 'quantity' => 1]])->assertStatus(422)->assertJsonValidationErrors(['adr_items.0.product_id']);
});

/**
 * @param  list<array{product_id: string, quantity: int|float}>  $items
 */
function dockAppointmentAdr(object $test, array $items): TestResponse
{
    return $test->postJson('/api/v1/dock-scheduling/appointments', [
        'warehouse_id' => $test->warehouse->id, 'reference_type' => 'manual', 'pallet_count' => 2, 'adr_items' => $items,
    ]);
}

function dgInForeignTenant(object $test): string
{
    $context = app(TenantContext::class);
    $context->setTenant($test->otherTenant);
    $product = Product::create(['sku' => 'F-'.Str::random(6), 'name' => 'Estraneo', 'unit_measure' => 'PZ']);
    $context->setTenant($test->tenant);

    return (string) $product->id;
}
