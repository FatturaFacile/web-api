<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\SalesOrder;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Inventory\Models\AllocationOverrideLog;
use Modules\Inventory\Models\CustomerShelfLifeRule;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\StockPickList;
use Modules\Inventory\Models\StockQuant;

require_once __DIR__.'/fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->warehouse = logisticsWarehouse();
    $this->customer = Contact::factory()->create(['company_name' => 'Retail Chain', 'type' => 'client']);
    $this->order = SalesOrder::create(['contact_id' => $this->customer->id, 'order_number' => 'SO-OVR', 'date' => now()->toDateString(), 'currency' => 'EUR', 'status' => 'confirmed']);
});

/**
 * A pick list of the order with one stop per [lot, bin, quantity]: the stock is held as a generated pick list holds it.
 *
 * @param  list<array{0: StockLot, 1: StockQuant, 2: string}>  $stops
 * @return list<StockPickLine>
 */
function overridePickLines(object $test, $item, array $stops): array
{
    $list = StockPickList::create([
        'warehouse_id' => $test->warehouse->id,
        'pick_list_number' => 'PL-'.Str::random(6),
        'status' => 'picking',
        'origin_document_type' => 'sales_order',
        'origin_document_id' => $test->order->id,
    ]);
    $lines = [];

    foreach ($stops as $sequence => [$lot, $quant, $quantity]) {
        $quant->update(['quantity_reserved' => $quantity]);
        $lines[] = StockPickLine::create([
            'stock_pick_list_id' => $list->id,
            'stock_item_id' => $item->id,
            'warehouse_bin_id' => $quant->warehouse_bin_id,
            'lot_id' => $lot->id,
            'quantity_to_pick' => $quantity,
            'quantity_picked' => 0,
            'status' => 'pending',
            'sequence_number' => $sequence + 1,
        ]);
    }

    return $lines;
}

function overrideBody(array $extra = []): array
{
    return ['quantity' => 2, 'override' => array_filter([
        'reason_code' => 'customer_agreement',
        'justification_notes' => 'The buyer accepted the shorter life in writing.',
    ] + $extra)];
}

test('a pick in fefo order that meets the customer rule is confirmed without any override', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo']);
    CustomerShelfLifeRule::create(['customer_id' => $this->customer->id, 'min_residual_days' => 30, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'shipment_date']);
    $early = logisticsLot($item, ['expiration_date' => now()->addDays(60)]);
    $late = logisticsLot($item, ['expiration_date' => now()->addDays(200)]);
    $earlyQuant = logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '5', $early);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '5', $late);
    [$line] = overridePickLines($this, $item, [[$early, $earlyQuant, '2']]);
    logisticsUser($this->tenant, 'warehouse');

    $this->postJson("/api/v1/warehouse/picking/{$line->stock_pick_list_id}/lines/{$line->id}/confirm", ['quantity' => 2])
        ->assertOk()
        ->assertJsonPath('status', 'picked');

    expect(AllocationOverrideLog::query()->count())->toBe(0);
});

test('a lot below the customer hard block is refused with 422 and the violation details', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fifo', 'shelf_life_days' => 100]);
    CustomerShelfLifeRule::create(['customer_id' => $this->customer->id, 'min_residual_percent' => 70, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'shipment_date']);
    $tired = logisticsLot($item, ['production_date' => now()->subDays(60), 'expiration_date' => now()->addDays(40)]);
    $quant = logisticsQuant(logisticsBin($this->warehouse), $item, '5', $tired);
    [$line] = overridePickLines($this, $item, [[$tired, $quant, '2']]);
    logisticsUser($this->tenant, 'warehouse');

    $response = $this->postJson("/api/v1/warehouse/picking/{$line->stock_pick_list_id}/lines/{$line->id}/confirm", ['quantity' => 2])
        ->assertStatus(422)
        ->assertJsonPath('code', 'shelf_life.hard_block')
        ->assertJsonPath('severity', 'hard_block')
        ->assertJsonPath('requires_override', true)
        ->assertJsonPath('violations.0.type', 'shelf_life')
        ->assertJsonPath('violations.0.failed_on', 'percent')
        ->assertJsonPath('selected_lot.lot_id', $tired->id)
        ->assertJsonPath('requirement.min_residual_percent', 70.0);

    expect($response->json('selected_lot.residual_percent'))->toBe(40.0)
        ->and($line->fresh()->status)->toBe('pending')
        ->and(AllocationOverrideLog::query()->count())->toBe(0);
});

test('a warn-with-override rule answers 409 and an operator that is not a manager cannot override alone', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fifo']);
    CustomerShelfLifeRule::create(['customer_id' => $this->customer->id, 'min_residual_days' => 90, 'enforcement_mode' => 'warn_with_override', 'reference_date_type' => 'shipment_date']);
    $lot = logisticsLot($item, ['expiration_date' => now()->addDays(30)]);
    $quant = logisticsQuant(logisticsBin($this->warehouse), $item, '5', $lot);
    [$line] = overridePickLines($this, $item, [[$lot, $quant, '2']]);
    logisticsUser($this->tenant, 'warehouse');
    $url = "/api/v1/warehouse/picking/{$line->stock_pick_list_id}/lines/{$line->id}/confirm";

    $this->postJson($url, ['quantity' => 2])->assertStatus(409)->assertJsonPath('code', 'shelf_life.confirmation_required');
    $this->postJson($url, overrideBody())->assertForbidden()->assertJsonPath('code', 'shelf_life.override_not_authorized');

    expect($line->fresh()->status)->toBe('pending')
        ->and(AllocationOverrideLog::query()->count())->toBe(0);
});

test('a manager overrides their own pick and the exception is logged with the numbers', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fifo', 'shelf_life_days' => 100]);
    CustomerShelfLifeRule::create(['customer_id' => $this->customer->id, 'min_residual_percent' => 70, 'min_residual_days' => 45, 'enforcement_mode' => 'hard_block', 'reference_date_type' => 'shipment_date']);
    $tired = logisticsLot($item, ['production_date' => now()->subDays(60), 'expiration_date' => now()->addDays(40)]);
    $quant = logisticsQuant(logisticsBin($this->warehouse), $item, '5', $tired);
    [$line] = overridePickLines($this, $item, [[$tired, $quant, '2']]);
    $manager = logisticsUser($this->tenant, 'admin');

    $this->postJson("/api/v1/warehouse/picking/{$line->stock_pick_list_id}/lines/{$line->id}/confirm", overrideBody())
        ->assertOk()
        ->assertJsonPath('status', 'picked');

    $log = AllocationOverrideLog::query()->firstOrFail();

    expect($log->violation_type)->toBe('shelf_life')
        ->and($log->enforcement_mode)->toBe('hard_block')
        ->and($log->override_reason_code)->toBe('customer_agreement')
        ->and($log->selected_lot_id)->toBe($tired->id)
        ->and($log->sales_order_id)->toBe($this->order->id)
        ->and($log->pick_list_id)->toBe($line->stock_pick_list_id)
        ->and($log->calculated_residual_days)->toBe(40)
        ->and((float) $log->calculated_residual_percent)->toBe(40.0)
        ->and($log->required_residual_days)->toBe(45)
        ->and((float) $log->required_residual_percent)->toBe(70.0)
        ->and($log->authorized_by_user_id)->toBe($manager->id)
        ->and($log->requested_by_user_id)->toBe($manager->id)
        ->and($log->authorized_at)->not->toBeNull();
});

test('a supervisor authorizes with their credentials and a wrong password is refused', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fifo']);
    CustomerShelfLifeRule::create(['customer_id' => $this->customer->id, 'min_residual_days' => 90, 'enforcement_mode' => 'warn_with_override', 'reference_date_type' => 'shipment_date']);
    $lot = logisticsLot($item, ['expiration_date' => now()->addDays(30)]);
    $quant = logisticsQuant(logisticsBin($this->warehouse), $item, '5', $lot);
    [$line] = overridePickLines($this, $item, [[$lot, $quant, '2']]);
    $supervisor = User::create(['name' => 'Supervisor', 'email' => Str::uuid().'@example.com', 'password' => 'secret123']);
    $supervisor->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'admin', 'permissions' => json_encode([])]);
    $operator = logisticsUser($this->tenant, 'warehouse');
    $url = "/api/v1/warehouse/picking/{$line->stock_pick_list_id}/lines/{$line->id}/confirm";

    $this->postJson($url, overrideBody(['authorizer_id' => $supervisor->id, 'authorizer_password' => 'wrong-password']))->assertForbidden();
    expect(AllocationOverrideLog::query()->count())->toBe(0);

    $this->postJson($url, overrideBody(['authorizer_id' => $supervisor->id, 'authorizer_password' => 'secret123']))->assertOk();

    $log = AllocationOverrideLog::query()->firstOrFail();
    expect($log->authorized_by_user_id)->toBe($supervisor->id)
        ->and($log->requested_by_user_id)->toBe($operator->id)
        ->and($log->enforcement_mode)->toBe('warn_with_override');
});

test('picking a later expiry while an earlier lot is free is a fefo violation, blocked outright in strict mode', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo_strict']);
    $early = logisticsLot($item, ['expiration_date' => now()->addDays(60)]);
    $late = logisticsLot($item, ['expiration_date' => now()->addDays(200)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '5', $early);
    $lateQuant = logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '5', $late);
    [$line] = overridePickLines($this, $item, [[$late, $lateQuant, '2']]);
    logisticsUser($this->tenant, 'warehouse');
    $url = "/api/v1/warehouse/picking/{$line->stock_pick_list_id}/lines/{$line->id}/confirm";

    $this->postJson($url, ['quantity' => 2])
        ->assertStatus(422)
        ->assertJsonPath('violations.0.type', 'fefo_sequence')
        ->assertJsonPath('recommended_lot.lot_id', $early->id);

    $item->update(['shelf_life_tracking_mode' => 'fefo']);
    $this->postJson($url, ['quantity' => 2])->assertStatus(409)->assertJsonPath('violations.0.severity', 'warn_with_override');
});

test('an earlier lot that is fully held by another pick does not make the pick out of sequence', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo_strict']);
    $early = logisticsLot($item, ['expiration_date' => now()->addDays(60)]);
    $late = logisticsLot($item, ['expiration_date' => now()->addDays(200)]);
    $earlyQuant = logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '5', $early);
    $earlyQuant->update(['quantity_reserved' => '5']);
    $lateQuant = logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '5', $late);
    [$line] = overridePickLines($this, $item, [[$late, $lateQuant, '2']]);
    logisticsUser($this->tenant, 'warehouse');

    $this->postJson("/api/v1/warehouse/picking/{$line->stock_pick_list_id}/lines/{$line->id}/confirm", ['quantity' => 2])->assertOk();
});

test('the override logs are filterable and immutable', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fifo']);
    CustomerShelfLifeRule::create(['customer_id' => $this->customer->id, 'min_residual_days' => 90, 'enforcement_mode' => 'warn_with_override', 'reference_date_type' => 'shipment_date']);
    $lot = logisticsLot($item, ['expiration_date' => now()->addDays(30)]);
    $quant = logisticsQuant(logisticsBin($this->warehouse), $item, '5', $lot);
    [$line] = overridePickLines($this, $item, [[$lot, $quant, '2']]);
    logisticsUser($this->tenant, 'admin');
    $this->postJson("/api/v1/warehouse/picking/{$line->stock_pick_list_id}/lines/{$line->id}/confirm", overrideBody())->assertOk();

    $this->getJson('/api/v1/inventory/shelf-life/override-logs')->assertOk()
        ->assertJsonPath('meta.total', 1)
        ->assertJsonPath('data.0.override_reason_code', 'customer_agreement')
        ->assertJsonPath('data.0.selected_lot_number', $lot->lot_number)
        ->assertJsonPath('data.0.item_name', $item->name)
        ->assertJsonPath('data.0.residual_percent_delta', null);

    $this->getJson('/api/v1/inventory/shelf-life/override-logs?override_reason_code=sample_request')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson('/api/v1/inventory/shelf-life/override-logs?violation_type=fefo_sequence')->assertOk()->assertJsonPath('meta.total', 0);

    $log = AllocationOverrideLog::query()->firstOrFail();

    expect(fn () => $log->update(['justification_notes' => 'edited']))->toThrow(LogicException::class)
        ->and(fn () => $log->delete())->toThrow(LogicException::class)
        ->and(AllocationOverrideLog::query()->count())->toBe(1);
});

test('the override log of another tenant is invisible', function (): void {
    AllocationOverrideLog::create([
        'violation_type' => 'shelf_life',
        'enforcement_mode' => 'hard_block',
        'override_reason_code' => 'manager_exception',
        'justification_notes' => 'Some other tenant',
        'authorized_by_user_id' => (string) Str::uuid7(),
        'authorized_at' => now(),
    ]);
    $other = logisticsTenant('Beta Logistica');
    logisticsUser($other);

    $this->getJson('/api/v1/inventory/shelf-life/override-logs')->assertOk()->assertJsonPath('meta.total', 0);
});
