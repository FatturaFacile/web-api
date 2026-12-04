<?php

declare(strict_types=1);

use Illuminate\Http\Client\Request as HttpRequest;
use Illuminate\Support\Facades\Http;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Drivers\HaenelDriver;
use Modules\Wms\Vlm\Drivers\KardexDriver;
use Modules\Wms\Vlm\Drivers\ModulaDriver;
use Modules\Wms\Vlm\Enums\VlmRequestStatus;
use Modules\Wms\Vlm\Exceptions\VlmGatewayException;
use Modules\Wms\Vlm\Services\VlmDriverManager;
use Modules\Wms\Vlm\Support\VlmSignature;

/**
 * @param  array<string, mixed>  $settings
 */
function vlmUnitDevice(string $vendor, array $settings = [], ?string $endpoint = 'https://lift.example.test/gw'): WmsVlmDevice
{
    return new WmsVlmDevice(['vendor' => $vendor, 'endpoint_url' => $endpoint, 'auth_token' => 'tok', 'settings' => $settings ?: null]);
}

function vlmUnitRequest(string $type = 'pick', ?string $reference = 'EXT-1'): WmsVlmRequest
{
    return new WmsVlmRequest([
        'correlation_id' => 'corr-1', 'request_type' => $type, 'tray_code' => 'T-9', 'bay' => 3, 'quantity' => '2.0000',
        'external_reference' => $reference, 'payload' => ['sku' => 'SKU-1', 'lot_code' => 'L-1'],
    ]);
}

it('resolves the driver of each vendor and refuses an unknown one', function (): void {
    $manager = app(VlmDriverManager::class);

    expect($manager->for(vlmUnitDevice('modula')))->toBeInstanceOf(ModulaDriver::class)
        ->and($manager->for(vlmUnitDevice('kardex')))->toBeInstanceOf(KardexDriver::class)
        ->and($manager->for(vlmUnitDevice('haenel')))->toBeInstanceOf(HaenelDriver::class)
        ->and(fn () => $manager->driver('acme'))->toThrow(InvalidArgumentException::class);
});

it('posts below the endpoint of the device with the full payload of the maker', function (): void {
    Http::fake(['lift.example.test/*' => Http::response(['requestId' => 'EXT-1', 'status' => 'QUEUED'])]);

    $result = (new ModulaDriver)->dispatch(vlmUnitDevice('modula'), vlmUnitRequest(), 'https://erp.example.test/cb');

    expect($result->accepted)->toBeTrue()->and($result->externalReference)->toBe('EXT-1');
    Http::assertSent(fn (HttpRequest $request): bool => $request->url() === 'https://lift.example.test/gw/api/v1/trays/call'
        && $request->data() === [
            'reference' => 'corr-1', 'operation' => 'PICK', 'tray' => 'T-9', 'bay' => 3, 'article' => 'SKU-1', 'lot' => 'L-1',
            'quantity' => '2.0000', 'callbackUrl' => 'https://erp.example.test/cb',
        ]);
});

it('lets a device override the paths and the status words of the vendor', function (): void {
    Http::fake(['lift.example.test/*' => Http::response(['orderId' => 'K-2', 'state' => 'Waiting'])]);
    $device = vlmUnitDevice('kardex', ['dispatch_path' => '/v2/orders', 'operations' => ['pick' => 'RETRIEVE'], 'statuses' => ['Waiting' => 'in_progress']]);

    (new KardexDriver)->dispatch($device, vlmUnitRequest(), 'https://erp.example.test/cb');
    Http::assertSent(fn (HttpRequest $request): bool => str_ends_with($request->url(), '/gw/v2/orders') && $request->data()['orderType'] === 'RETRIEVE');

    Http::fake(['lift.example.test/*' => Http::response(['state' => 'Waiting'])]);
    expect((new KardexDriver)->status($device, vlmUnitRequest())->status)->toBe(VlmRequestStatus::InProgress);
});

it('translates the words of every maker into WMS statuses', function (string $driver, string $vendor, array $body, VlmRequestStatus $expected, ?string $quantity): void {
    Http::fake(['lift.example.test/*' => Http::response($body)]);

    $state = (new $driver)->status(vlmUnitDevice($vendor), vlmUnitRequest());

    expect($state->status)->toBe($expected)->and($state->quantity)->toBe($quantity);
})->with([
    'modula running' => [ModulaDriver::class, 'modula', ['status' => 'RUNNING'], VlmRequestStatus::InProgress, null],
    'modula done' => [ModulaDriver::class, 'modula', ['status' => 'DONE', 'pickedQuantity' => 2], VlmRequestStatus::Completed, '2'],
    'modula aborted' => [ModulaDriver::class, 'modula', ['status' => 'ABORTED'], VlmRequestStatus::Cancelled, null],
    'kardex waiting' => [KardexDriver::class, 'kardex', ['state' => 'Waiting'], VlmRequestStatus::Dispatched, null],
    'kardex finished' => [KardexDriver::class, 'kardex', ['state' => 'Finished', 'quantityDone' => '1.5'], VlmRequestStatus::Completed, '1.5'],
    'kardex failed' => [KardexDriver::class, 'kardex', ['state' => 'Failed'], VlmRequestStatus::Failed, null],
    'haenel confirmed' => [HaenelDriver::class, 'haenel', ['status' => 'CONFIRMED', 'confirmedQty' => 3], VlmRequestStatus::Completed, '3'],
    'haenel canceled' => [HaenelDriver::class, 'haenel', ['status' => 'CANCELED'], VlmRequestStatus::Cancelled, null],
    'haenel rejected' => [HaenelDriver::class, 'haenel', ['status' => 'REJECTED'], VlmRequestStatus::Failed, null],
]);

it('reports a rejected dispatch with the status and message of the gateway', function (): void {
    Http::fake(['lift.example.test/*' => Http::response(['message' => 'Bay busy'], 409)]);

    $result = (new HaenelDriver)->dispatch(vlmUnitDevice('haenel'), vlmUnitRequest(), 'https://erp.example.test/cb');

    expect($result->accepted)->toBeFalse()->and($result->error)->toBe('HTTP 409: Bay busy');
});

it('refuses an acceptance that carries no identifier', function (): void {
    Http::fake(['lift.example.test/*' => Http::response(['status' => 'QUEUED'])]);

    $result = (new ModulaDriver)->dispatch(vlmUnitDevice('modula'), vlmUnitRequest(), 'https://erp.example.test/cb');

    expect($result->accepted)->toBeFalse()->and($result->error)->toContain('without an identifier');
});

it('throws when the device has no endpoint and answers false to a ping that fails', function (): void {
    expect(fn () => (new ModulaDriver)->dispatch(vlmUnitDevice('modula', [], null), vlmUnitRequest(), 'x'))->toThrow(VlmGatewayException::class);
    expect((new ModulaDriver)->ping(vlmUnitDevice('modula', [], null)))->toBeFalse();

    Http::fake(['lift.example.test/*' => Http::response([], 500)]);
    expect((new ModulaDriver)->ping(vlmUnitDevice('modula')))->toBeFalse();

    Http::fake(['lift.example.test/*' => Http::response(['ok' => true])]);
    expect((new ModulaDriver)->ping(vlmUnitDevice('modula')))->toBeTrue();
});

it('withdraws a request with the verb of the maker', function (): void {
    Http::fake(['lift.example.test/*' => Http::response([], 200)]);

    expect((new ModulaDriver)->cancel(vlmUnitDevice('modula'), vlmUnitRequest()))->toBeTrue();
    expect((new HaenelDriver)->cancel(vlmUnitDevice('haenel'), vlmUnitRequest()))->toBeTrue();

    Http::assertSent(fn (HttpRequest $request): bool => $request->method() === 'POST' && str_ends_with($request->url(), '/gw/api/v1/requests/EXT-1/abort'));
    Http::assertSent(fn (HttpRequest $request): bool => $request->method() === 'DELETE' && str_ends_with($request->url(), '/gw/rest/tasks/EXT-1'));
});

it('signs and verifies the callback body', function (): void {
    $signature = VlmSignature::sign('{"a":1}', 'secret');

    expect($signature)->toStartWith('sha256=')
        ->and(VlmSignature::verify('{"a":1}', $signature, 'secret'))->toBeTrue()
        ->and(VlmSignature::verify('{"a":2}', $signature, 'secret'))->toBeFalse()
        ->and(VlmSignature::verify('{"a":1}', $signature, 'other'))->toBeFalse()
        ->and(VlmSignature::verify('{"a":1}', null, 'secret'))->toBeFalse()
        ->and(VlmSignature::verify('{"a":1}', $signature, null))->toBeFalse()
        ->and(VlmSignature::verify('{"a":1}', $signature, ''))->toBeFalse();
});

it('knows which request statuses are final', function (): void {
    expect(VlmRequestStatus::Completed->isTerminal())->toBeTrue()
        ->and(VlmRequestStatus::Failed->isTerminal())->toBeTrue()
        ->and(VlmRequestStatus::Cancelled->isTerminal())->toBeTrue()
        ->and(VlmRequestStatus::Queued->isTerminal())->toBeFalse()
        ->and(VlmRequestStatus::open())->toBe(['queued', 'dispatched', 'in_progress']);
});
