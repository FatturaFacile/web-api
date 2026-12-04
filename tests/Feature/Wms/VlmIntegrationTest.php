<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\Request as HttpRequest;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Laravel\Sanctum\Sanctum;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseAisle;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Models\WarehouseRack;
use Modules\Inventory\Models\WarehouseZone;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Picking\Services\PickExecutionService;
use Modules\Wms\Vlm\Services\VlmPickDispatcher;
use Modules\Wms\Vlm\Support\VlmSignature;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = vlmTenant('Logistica');
    $this->owner = vlmMember($this->tenant, 'owner');
    vlmAct($this->owner, $this->tenant);
    $this->warehouse = Warehouse::factory()->create(['tenant_id' => $this->tenant->id]);
    $this->zone = WarehouseZone::factory()->create(['tenant_id' => $this->tenant->id, 'warehouse_id' => $this->warehouse->id]);
});

afterEach(fn () => app(TenantContext::class)->clear());

function vlmTenant(string $name): Tenant
{
    return Tenant::create(['name' => $name.' '.Str::random(4), 'legal_name' => $name.' Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
}

function vlmMember(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@vlm-test.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function vlmAct(User $user, Tenant $tenant): void
{
    app(TenantContext::class)->setTenant($tenant);
    Sanctum::actingAs($user);
    test()->withHeaders(['X-Tenant-Id' => (string) $tenant->id]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function vlmDevicePayload(array $overrides = []): array
{
    return [
        'warehouse_id' => test()->warehouse->id,
        'warehouse_zone_id' => test()->zone->id,
        'code' => 'VLM-'.Str::upper(Str::random(4)),
        'name' => 'Lift A',
        'vendor' => 'modula',
        'endpoint_url' => 'https://vlm.example.test',
        'auth_token' => 'gateway-token',
        ...$overrides,
    ];
}

function vlmDevice(string $vendor = 'modula', array $overrides = []): WmsVlmDevice
{
    $id = test()->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload(['vendor' => $vendor, ...$overrides]))->assertCreated()->json('data.id');

    return WmsVlmDevice::query()->findOrFail($id);
}

function vlmBin(Tenant $tenant, Warehouse $warehouse, WarehouseZone $zone, string $code): WarehouseBin
{
    $aisle = WarehouseAisle::factory()->create(['tenant_id' => $tenant->id, 'warehouse_zone_id' => $zone->id]);
    $rack = WarehouseRack::factory()->create(['tenant_id' => $tenant->id, 'warehouse_aisle_id' => $aisle->id]);

    return WarehouseBin::factory()->create(['tenant_id' => $tenant->id, 'warehouse_rack_id' => $rack->id, 'bin_type' => 'picking', 'code' => $code]);
}

/**
 * A released wave with one task holding one stop per bin.
 *
 * @param  list<WarehouseBin>  $bins
 */
function vlmTask(array $bins): PickingTask
{
    $tenantId = test()->tenant->id;
    $wave = PickingWave::create(['tenant_id' => $tenantId, 'warehouse_id' => test()->warehouse->id, 'wave_number' => 'W-'.Str::random(5), 'status' => 'released']);
    $task = PickingTask::create(['tenant_id' => $tenantId, 'picking_wave_id' => $wave->id, 'warehouse_id' => test()->warehouse->id, 'status' => 'pending']);
    $item = StockItem::factory()->create(['tenant_id' => $tenantId, 'sku' => 'SKU-'.Str::random(6)]);

    foreach ($bins as $index => $bin) {
        PickingTaskLine::create([
            'tenant_id' => $tenantId, 'picking_task_id' => $task->id, 'picking_wave_id' => $wave->id, 'stock_item_id' => $item->id,
            'source_location_id' => $bin->id, 'route_sequence' => $index + 1, 'quantity_requested' => '3', 'status' => 'pending',
        ]);
    }

    return $task;
}

/**
 * @param  array<string, mixed>  $payload
 */
function vlmCallback(WmsVlmDevice $device, string $secret, array $payload, ?string $signature = null): TestResponse
{
    $body = json_encode($payload, JSON_THROW_ON_ERROR);

    return test()->call('POST', '/api/v1/wms/vlm/callbacks/'.$device->id, [], [], [], [
        'CONTENT_TYPE' => 'application/json',
        'HTTP_ACCEPT' => 'application/json',
        'HTTP_X_VLM_SIGNATURE' => $signature ?? VlmSignature::sign($body, $secret),
    ], $body);
}

// --- Device registry -----------------------------------------------------------------------------------------------------------------

it('registers a lift, returns the callback secret once and never shows the gateway token', function (): void {
    $response = $this->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload(['code' => 'VLM-1']))->assertCreated();

    expect($response->json('meta.callback_secret'))->toBeString()->not->toBe('')
        ->and($response->json('data.has_auth_token'))->toBeTrue()
        ->and($response->json('data'))->not->toHaveKeys(['auth_token', 'callback_secret'])
        ->and($response->json('data.status'))->toBe('offline')
        ->and($response->json('data.callback_url'))->toContain('/api/v1/wms/vlm/callbacks/'.$response->json('data.id'));

    $this->getJson('/api/v1/wms/vlm/devices/'.$response->json('data.id'))->assertOk()->assertJsonMissingPath('meta.callback_secret');
    expect(WmsVlmDevice::query()->first()->getRawOriginal('auth_token'))->not->toBe('gateway-token');
});

it('rejects a duplicate code in the warehouse, an unknown vendor and a zone of another warehouse', function (): void {
    vlmDevice('modula', ['code' => 'VLM-DUP']);
    $other = Warehouse::factory()->create(['tenant_id' => $this->tenant->id]);
    $foreignZone = WarehouseZone::factory()->create(['tenant_id' => $this->tenant->id, 'warehouse_id' => $other->id]);

    $this->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload(['code' => 'VLM-DUP']))->assertUnprocessable()->assertJsonValidationErrors('code');
    $this->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload(['vendor' => 'acme']))->assertUnprocessable()->assertJsonValidationErrors('vendor');
    $this->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload(['warehouse_zone_id' => $foreignZone->id]))->assertUnprocessable()->assertJsonValidationErrors('warehouse_zone_id');
});

it('updates a lift, rotates its secret and refuses to delete it while requests are open', function (): void {
    Http::fake(['vlm.example.test/*' => Http::response(['requestId' => 'R-1', 'status' => 'QUEUED'])]);
    $device = vlmDevice();
    $old = $device->callback_secret;

    $this->putJson('/api/v1/wms/vlm/devices/'.$device->id, ['name' => 'Lift B'])->assertOk()->assertJsonPath('data.name', 'Lift B');
    $rotated = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/rotate-secret')->assertOk()->json('data.callback_secret');
    expect($rotated)->not->toBe($old)->and($device->refresh()->callback_secret)->toBe($rotated);

    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-01'])->assertCreated();
    $this->deleteJson('/api/v1/wms/vlm/devices/'.$device->id)->assertUnprocessable();
});

it('pings the gateway and records whether it answers', function (): void {
    $device = vlmDevice('kardex');

    Http::fake(['vlm.example.test/api/ping' => Http::response(['ok' => true])]);
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/ping')->assertOk()->assertJsonPath('data.status', 'idle')->assertJsonPath('data.last_error', null);

    Http::fake(['vlm.example.test/api/ping' => Http::response([], 503)]);
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/ping')->assertOk()->assertJsonPath('data.status', 'offline');
});

// --- Requests and the three gateways ----------------------------------------------------------------------------------------------------

it('sends a pick request to the gateway of each maker with its own vocabulary', function (string $vendor, string $path, array $response, string $operation, string $trayKey, string $referenceKey): void {
    Http::fake(['vlm.example.test/*' => Http::response($response)]);
    $device = vlmDevice($vendor);
    $item = StockItem::factory()->create(['tenant_id' => $this->tenant->id, 'sku' => 'SKU-PICK']);

    $record = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', [
        'request_type' => 'pick', 'tray_code' => 'T-07', 'bay' => 2, 'stock_item_id' => $item->id, 'quantity' => '4',
    ])->assertCreated()->assertJsonPath('data.status', 'dispatched')->assertJsonPath('data.external_reference', 'EXT-9');

    Http::assertSent(function (HttpRequest $request) use ($path, $operation, $trayKey, $referenceKey, $record): bool {
        $data = $request->data();

        return $request->method() === 'POST'
            && str_ends_with($request->url(), $path)
            && $request->hasHeader('Authorization', 'Bearer gateway-token')
            && in_array($operation, $data, true)
            && $data[$trayKey] === 'T-07'
            && $data[$referenceKey] === $record->json('data.correlation_id')
            && str_contains(json_encode($data), '/api/v1/wms/vlm/callbacks/');
    });
    expect($device->refresh()->status)->toBe('busy');
})->with([
    'modula' => ['modula', '/api/v1/trays/call', ['requestId' => 'EXT-9', 'status' => 'QUEUED'], 'PICK', 'tray', 'reference'],
    'kardex' => ['kardex', '/api/orders', ['orderId' => 'EXT-9', 'state' => 'Waiting'], 'PICK', 'carrier', 'externalId'],
    'haenel' => ['haenel', '/rest/tasks', ['taskId' => 'EXT-9', 'status' => 'OPEN'], 'RETRIEVE', 'shelf', 'clientReference'],
]);

it('maps put-away and inventory to the verbs of the maker', function (): void {
    Http::fake(['vlm.example.test/*' => Http::response(['orderId' => 'K-1', 'state' => 'Waiting'])]);
    $device = vlmDevice('kardex');
    $item = StockItem::factory()->create(['tenant_id' => $this->tenant->id]);

    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'put_away', 'tray_code' => 'T-1', 'stock_item_id' => $item->id, 'quantity' => '2'])->assertCreated();
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-2'])->assertCreated();

    Http::assertSent(fn (HttpRequest $request): bool => ($request->data()['orderType'] ?? null) === 'STORE');
    Http::assertSent(fn (HttpRequest $request): bool => ($request->data()['orderType'] ?? null) === 'COUNT');
});

it('validates the request payload', function (): void {
    $device = vlmDevice();
    $foreignItem = vlmForeignStockItem();

    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'pick', 'tray_code' => 'T-1'])->assertUnprocessable()->assertJsonValidationErrors('quantity');
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'fly', 'tray_code' => 'T-1'])->assertUnprocessable()->assertJsonValidationErrors('request_type');
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'pick', 'tray_code' => 'T-1', 'quantity' => '1', 'stock_item_id' => $foreignItem->id])->assertUnprocessable()->assertJsonValidationErrors('stock_item_id');
});

function vlmForeignStockItem(): StockItem
{
    $current = app(TenantContext::class)->getTenant();
    $other = vlmTenant('Altra');
    app(TenantContext::class)->setTenant($other);
    $item = StockItem::factory()->create(['tenant_id' => $other->id]);
    app(TenantContext::class)->setTenant($current);

    return $item;
}

it('keeps a gateway failure on the request and sends it again on retry', function (): void {
    $device = vlmDevice();
    Http::fake(['vlm.example.test/*' => Http::response(['message' => 'Tray locked'], 500)]);

    $id = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])
        ->assertCreated()->assertJsonPath('data.status', 'failed')->assertJsonPath('data.attempts', 1)->json('data.id');

    expect(WmsVlmRequest::query()->findOrFail($id)->error_message)->toContain('500')->toContain('Tray locked')
        ->and($device->refresh()->status)->toBe('error');

    Http::fake(['vlm.example.test/*' => Http::response(['requestId' => 'R-2', 'status' => 'QUEUED'])]);
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/retry')->assertOk()->assertJsonPath('data.status', 'dispatched')->assertJsonPath('data.attempts', 2);
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/retry')->assertUnprocessable();
});

it('fails the request when the gateway cannot be reached', function (): void {
    $device = vlmDevice();
    Http::fake(['vlm.example.test/*' => fn () => throw new ConnectionException('timeout')]);

    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])
        ->assertCreated()->assertJsonPath('data.status', 'failed');
    expect($device->refresh()->last_error)->toContain('cannot be reached');
});

it('does not send anything to a lift that is switched off', function (): void {
    Http::fake();
    $device = vlmDevice('modula', ['is_active' => false]);

    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->assertUnprocessable();
    Http::assertNothingSent();
});

it('polls the gateway and completes the request with the quantity handled', function (): void {
    $device = vlmDevice('haenel');
    Http::fake(['vlm.example.test/rest/tasks' => Http::response(['taskId' => 'H-5', 'status' => 'OPEN'])]);
    $item = StockItem::factory()->create(['tenant_id' => $this->tenant->id]);
    $id = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'pick', 'tray_code' => 'T-3', 'stock_item_id' => $item->id, 'quantity' => '5'])->assertCreated()->json('data.id');

    Http::fake(['vlm.example.test/rest/tasks/H-5' => Http::response(['taskId' => 'H-5', 'status' => 'IN_PROGRESS'])]);
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/poll')->assertOk()->assertJsonPath('data.status', 'in_progress');

    Http::fake(['vlm.example.test/rest/tasks/H-5' => Http::response(['taskId' => 'H-5', 'status' => 'CONFIRMED', 'confirmedQty' => '4'])]);
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/poll')->assertOk()->assertJsonPath('data.status', 'completed')->assertJsonPath('data.quantity_confirmed', '4.0000');
    expect($device->refresh()->status)->toBe('idle');

    // A closed request does not change again, whatever the gateway says.
    Http::fake(['vlm.example.test/rest/tasks/H-5' => Http::response(['taskId' => 'H-5', 'status' => 'REJECTED'])]);
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/poll')->assertOk()->assertJsonPath('data.status', 'completed');
});

it('turns an unknown gateway state into a failed request', function (): void {
    $device = vlmDevice();
    Http::fake(['vlm.example.test/api/v1/trays/call' => Http::response(['requestId' => 'M-1', 'status' => 'QUEUED'])]);
    $id = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->json('data.id');

    Http::fake(['vlm.example.test/api/v1/requests/M-1' => Http::response(['status' => 'WEIRD'])]);
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/poll')->assertOk()->assertJsonPath('data.status', 'failed');
});

it('cancels an open request at the gateway and refuses to cancel a closed one', function (): void {
    $device = vlmDevice('haenel');
    Http::fake(['vlm.example.test/rest/tasks' => Http::response(['taskId' => 'H-8', 'status' => 'OPEN'])]);
    $id = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->json('data.id');

    Http::fake(['vlm.example.test/rest/tasks/H-8' => Http::response([], 200)]);
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/cancel')->assertOk()->assertJsonPath('data.status', 'cancelled');
    Http::assertSent(fn (HttpRequest $request): bool => $request->method() === 'DELETE' && str_ends_with($request->url(), '/rest/tasks/H-8'));
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/cancel')->assertUnprocessable();
});

it('keeps the request open when the gateway refuses to withdraw it', function (): void {
    $device = vlmDevice();
    Http::fake(['vlm.example.test/api/v1/trays/call' => Http::response(['requestId' => 'M-2', 'status' => 'QUEUED'])]);
    $id = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->json('data.id');

    Http::fake(['vlm.example.test/api/v1/requests/M-2/abort' => Http::response([], 409)]);
    $this->postJson('/api/v1/wms/vlm/requests/'.$id.'/cancel')->assertUnprocessable();
    expect(WmsVlmRequest::query()->findOrFail($id)->status)->toBe('dispatched');
});

it('lists requests with filters', function (): void {
    Http::fake(['vlm.example.test/*' => Http::response(['requestId' => 'M-3', 'status' => 'QUEUED'])]);
    $device = vlmDevice();
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->assertCreated();
    Http::fake(['vlm.example.test/*' => Http::response([], 500)]);
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-2'])->assertCreated();

    $this->getJson('/api/v1/wms/vlm/requests')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson('/api/v1/wms/vlm/requests?status=failed')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.tray_code', 'T-2');
    $this->getJson('/api/v1/wms/vlm/requests?status=bogus')->assertUnprocessable();
});

// --- Gateway callback -------------------------------------------------------------------------------------------------------------------

it('accepts a signed callback, completes the request and ignores a repeated one', function (): void {
    Http::fake(['vlm.example.test/*' => Http::response(['requestId' => 'M-4', 'status' => 'QUEUED'])]);
    $created = $this->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload())->assertCreated();
    $device = WmsVlmDevice::query()->findOrFail($created->json('data.id'));
    $secret = (string) $created->json('meta.callback_secret');
    $request = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->json('data');
    app(TenantContext::class)->clear();

    vlmCallback($device, $secret, ['correlation_id' => $request['correlation_id'], 'status' => 'in_progress'])->assertOk()->assertJsonPath('data.status', 'in_progress');
    vlmCallback($device, $secret, ['correlation_id' => $request['correlation_id'], 'status' => 'completed', 'quantity' => 6])->assertOk()->assertJsonPath('data.status', 'completed');
    vlmCallback($device, $secret, ['correlation_id' => $request['correlation_id'], 'status' => 'failed', 'error' => 'late'])->assertOk()->assertJsonPath('data.status', 'completed');

    $stored = WmsVlmRequest::withoutGlobalScopes()->findOrFail($request['id']);
    expect($stored->status)->toBe('completed')->and($stored->quantity_confirmed)->toBe('6.0000')->and($stored->completed_at)->not->toBeNull();
});

it('rejects a callback with a wrong, missing or foreign signature', function (): void {
    Http::fake(['vlm.example.test/*' => Http::response(['requestId' => 'M-5', 'status' => 'QUEUED'])]);
    $created = $this->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload())->assertCreated();
    $device = WmsVlmDevice::query()->findOrFail($created->json('data.id'));
    $other = $this->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload(['code' => 'VLM-OTHER']))->assertCreated();
    $request = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->json('data');
    $payload = ['correlation_id' => $request['correlation_id'], 'status' => 'completed'];
    app(TenantContext::class)->clear();

    vlmCallback($device, 'wrong-secret', $payload)->assertUnauthorized();
    vlmCallback($device, (string) $other->json('meta.callback_secret'), $payload)->assertUnauthorized();
    vlmCallback($device, 'x', $payload, 'sha256=deadbeef')->assertUnauthorized();
    test()->postJson('/api/v1/wms/vlm/callbacks/'.$device->id, $payload)->assertUnauthorized();
    test()->postJson('/api/v1/wms/vlm/callbacks/'.Str::uuid(), $payload)->assertUnauthorized();

    expect(WmsVlmRequest::withoutGlobalScopes()->findOrFail($request['id'])->status)->toBe('dispatched');
});

it('answers 404 to a signed callback for an unknown request and 422 for a bad payload', function (): void {
    $created = $this->postJson('/api/v1/wms/vlm/devices', vlmDevicePayload())->assertCreated();
    $device = WmsVlmDevice::query()->findOrFail($created->json('data.id'));
    $secret = (string) $created->json('meta.callback_secret');
    app(TenantContext::class)->clear();

    vlmCallback($device, $secret, ['correlation_id' => (string) Str::uuid(), 'status' => 'completed'])->assertNotFound();
    vlmCallback($device, $secret, ['correlation_id' => (string) Str::uuid(), 'status' => 'exploded'])->assertUnprocessable();
});

// --- Pick tasks -------------------------------------------------------------------------------------------------------------------------

it('dispatches the stops of a task that sit in a lift zone and skips the others and the ones already sent', function (): void {
    Http::fake(['vlm.example.test/*' => Http::response(['requestId' => 'M-6', 'status' => 'QUEUED'])]);
    $device = vlmDevice();
    $plainZone = WarehouseZone::factory()->create(['tenant_id' => $this->tenant->id, 'warehouse_id' => $this->warehouse->id]);
    $inLift = vlmBin($this->tenant, $this->warehouse, $this->zone, 'LIFT-TRAY-1');
    $inLiftToo = vlmBin($this->tenant, $this->warehouse, $this->zone, 'LIFT-TRAY-2');
    $onFloor = vlmBin($this->tenant, $this->warehouse, $plainZone, 'FLOOR-1');
    $task = vlmTask([$inLift, $onFloor, $inLiftToo]);

    $response = $this->postJson('/api/v1/wms/vlm/picking-tasks/'.$task->id.'/dispatch')->assertOk()->assertJsonCount(2, 'data');
    expect(collect($response->json('data'))->pluck('tray_code')->all())->toBe(['LIFT-TRAY-1', 'LIFT-TRAY-2'])
        ->and(collect($response->json('data'))->pluck('picking_task_id')->unique()->all())->toBe([$task->id])
        ->and(collect($response->json('data'))->pluck('vlm_device_id')->unique()->all())->toBe([$device->id]);

    $this->postJson('/api/v1/wms/vlm/picking-tasks/'.$task->id.'/dispatch')->assertOk()->assertJsonCount(0, 'data');
    expect(WmsVlmRequest::query()->count())->toBe(2);
});

it('sends the lift stops when the operator starts the task', function (): void {
    Http::fake(['vlm.example.test/*' => Http::response(['requestId' => 'M-7', 'status' => 'QUEUED'])]);
    vlmDevice();
    $task = vlmTask([vlmBin($this->tenant, $this->warehouse, $this->zone, 'LIFT-TRAY-9')]);

    $started = app(PickExecutionService::class)->start($task, (string) $this->owner->id);

    expect($started->status)->toBe(PickingTask::InProgress)
        ->and(WmsVlmRequest::query()->where('picking_task_id', $task->id)->where('status', 'dispatched')->count())->toBe(1);
});

it('does not touch a task whose zone has no lift', function (): void {
    Http::fake();
    $task = vlmTask([vlmBin($this->tenant, $this->warehouse, $this->zone, 'NO-LIFT-1')]);

    expect(app(VlmPickDispatcher::class)->dispatchTask($task))->toBe([]);
    Http::assertNothingSent();
});

// --- Tenant isolation ------------------------------------------------------------------------------------------------------------------

it('keeps lifts and requests inside the company', function (): void {
    Http::fake(['vlm.example.test/*' => Http::response(['requestId' => 'M-8', 'status' => 'QUEUED'])]);
    $device = vlmDevice();
    $request = $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->json('data');

    $stranger = vlmTenant('Concorrente');
    vlmAct(vlmMember($stranger, 'owner'), $stranger);

    $this->getJson('/api/v1/wms/vlm/devices')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/wms/vlm/requests')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/wms/vlm/devices/'.$device->id)->assertNotFound();
    $this->putJson('/api/v1/wms/vlm/devices/'.$device->id, ['name' => 'Hacked'])->assertNotFound();
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/requests', ['request_type' => 'inventory', 'tray_code' => 'T-1'])->assertNotFound();
    $this->postJson('/api/v1/wms/vlm/requests/'.$request['id'].'/cancel')->assertNotFound();
    $this->postJson('/api/v1/wms/vlm/devices/'.$device->id.'/rotate-secret')->assertNotFound();
    $this->postJson('/api/v1/wms/vlm/picking-tasks/'.Str::uuid().'/dispatch')->assertNotFound();
});
