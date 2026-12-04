<?php

declare(strict_types=1);

use App\Contracts\Security\HostResolver;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\Request as HttpRequest;
use Illuminate\Support\Facades\Http;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;
use Modules\Inventory\Services\Shipping\ShippingManager;
use Tests\Support\StaticHostResolver;

require_once __DIR__.'/fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    logisticsUser($this->tenant);
    $this->recipient = ['name' => 'Rossi SA', 'address' => 'Bahnhofstrasse 1', 'city' => 'Zurich', 'postal_code' => '8001', 'country' => 'CH', 'phone' => '+41445550000'];
});

const CARRIER_ZPL = "^XA\n^FO50,50^FDLABEL^FS\n^XZ";

/**
 * @param  array<string, array{0: int, 1: array<string, mixed>}>  $responses
 * @return array<string, mixed>
 */
function carrierDriverFake(array $responses): array
{
    return array_map(static fn (array $response) => Http::response($response[1], $response[0]), $responses);
}

/**
 * @param  array<string, mixed>  $case
 */
function carrierDriverMake(array $case, string $code = 'CARR'): ShippingCarrier
{
    $credentials = $case['credentials'] + [
        'base_url' => 'https://'.$case['host'],
        'sender' => ['name' => 'Alfa SA', 'street' => 'Via Lago 2', 'zip_code' => '6900', 'city' => 'Lugano', 'country_code' => 'CH'],
    ];

    return ShippingCarrier::findOrFail(test()->postJson('/api/v1/inventory/carriers', [
        'code' => $code, 'name' => $case['name'], 'driver' => $case['driver'], 'contract_number' => $case['contract'], 'credentials' => $credentials,
    ])->assertCreated()->json('id'));
}

/**
 * @param  array<string, mixed>  $case
 * @return array<string, mixed>
 */
function carrierDriverBook(array $case, ShippingCarrier $carrier, array $extra = []): array
{
    return test()->postJson('/api/v1/inventory/shipments', [
        'shipping_carrier_id' => $carrier->id, 'recipient' => test()->recipient, 'packages_count' => 2, 'gross_weight_kg' => 3.5, 'label_format' => $case['format'],
    ] + $extra)->assertCreated()->json();
}

/**
 * One entry per carrier: its credentials, the fake answers of the carrier and what the driver must make of them.
 *
 * @return array<string, array<string, mixed>>
 */
function carrierDriverCases(): array
{
    $zpl = CARRIER_ZPL;
    $token = ['access_token' => 'tok', 'expires_in' => '3600'];

    return [
        'dhl' => [
            'driver' => 'dhl', 'name' => 'DHL Express', 'host' => 'dhl.test', 'contract' => '123456789',
            'credentials' => ['api_key' => 'key', 'api_secret' => 'secret'],
            'format' => 'zpl', 'label_content' => $zpl, 'content_type' => 'text/plain', 'tracking' => '1234567890', 'remote_cancel' => false,
            'fake' => [
                'dhl.test/shipments' => [201, ['shipmentTrackingNumber' => '1234567890', 'dispatchConfirmationNumber' => 'DISP1', 'documents' => [['typeCode' => 'label', 'imageFormat' => 'ZPL', 'content' => base64_encode($zpl)]]]],
                'dhl.test/shipments/1234567890/tracking*' => [200, ['shipments' => [['events' => [
                    ['date' => '2026-12-01', 'time' => '09:00:00', 'typeCode' => 'PU', 'description' => 'Shipment picked up', 'serviceArea' => [['description' => 'Lugano - SWITZERLAND']]],
                    ['date' => '2026-12-02', 'time' => '11:30:00', 'typeCode' => 'OK', 'description' => 'Delivered', 'serviceArea' => [['description' => 'Zurich - SWITZERLAND']]],
                ]]]]],
                'dhl.test/address-validate*' => [200, ['address' => []]],
            ],
            'sent' => static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/shipments') && $r->method() === 'POST'
                && $r->hasHeader('Authorization', 'Basic '.base64_encode('key:secret'))
                && $r['accounts'][0]['number'] === '123456789'
                && $r['outputImageProperties']['encodingFormat'] === 'zpl'
                && count($r['content']['packages']) === 2 && $r['content']['packages'][0]['weight'] === 1.75
                && $r['customerDetails']['receiverDetails']['postalAddress']['postalCode'] === '8001',
            'connect_ok' => ['dhl.test/address-validate*' => [200, ['address' => []]]],
            'connect_bad' => ['dhl.test/address-validate*' => [401, ['detail' => 'Unauthorized']]],
        ],
        'ups' => [
            'driver' => 'ups', 'name' => 'UPS', 'host' => 'ups.test', 'contract' => 'A1B2C3',
            'credentials' => ['client_id' => 'cid', 'client_secret' => 'csecret'],
            'format' => 'zpl', 'label_content' => $zpl, 'content_type' => 'text/plain', 'tracking' => '1Z999AA10123456784', 'remote_cancel' => true,
            'fake' => [
                'ups.test/security/v1/oauth/token' => [200, $token],
                'ups.test/api/shipments/v2409/ship' => [200, ['ShipmentResponse' => ['ShipmentResults' => ['ShipmentIdentificationNumber' => '1Z999AA10123456784', 'PackageResults' => [['TrackingNumber' => '1Z999AA10123456784', 'ShippingLabel' => ['GraphicImage' => base64_encode($zpl)]]]]]]],
                'ups.test/api/track/v1/details/1Z999AA10123456784*' => [200, ['trackResponse' => ['shipment' => [['package' => [['activity' => [
                    ['status' => ['type' => 'P', 'description' => 'Origin Scan'], 'date' => '20261201', 'time' => '091500', 'location' => ['address' => ['city' => 'Lugano', 'countryCode' => 'CH']]],
                    ['status' => ['type' => 'D', 'description' => 'Delivered'], 'date' => '20261202', 'time' => '113000', 'location' => ['address' => ['city' => 'Zurich', 'countryCode' => 'CH']]],
                ]]]]]]]],
                'ups.test/api/shipments/v2409/void/cancel/1Z999AA10123456784*' => [200, ['VoidShipmentResponse' => ['Response' => ['ResponseStatus' => ['Code' => '1', 'Description' => 'Success']]]]],
            ],
            'sent' => static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/ship') && $r->hasHeader('Authorization', 'Bearer tok')
                && $r['ShipmentRequest']['LabelSpecification']['LabelImageFormat']['Code'] === 'ZPL'
                && $r['ShipmentRequest']['Shipment']['PaymentInformation']['ShipmentCharge'][0]['BillShipper']['AccountNumber'] === 'A1B2C3'
                && count($r['ShipmentRequest']['Shipment']['Package']) === 2,
            'connect_ok' => ['ups.test/security/v1/oauth/token' => [200, $token]],
            'connect_bad' => ['ups.test/security/v1/oauth/token' => [401, ['response' => ['errors' => [['message' => 'Invalid']]]]]],
        ],
        'fedex' => [
            'driver' => 'fedex', 'name' => 'FedEx', 'host' => 'fedex.test', 'contract' => '510087780',
            'credentials' => ['client_id' => 'cid', 'client_secret' => 'csecret'],
            'format' => 'zpl', 'label_content' => $zpl, 'content_type' => 'text/plain', 'tracking' => '794600000001', 'remote_cancel' => true,
            'fake' => [
                'fedex.test/oauth/token' => [200, $token],
                'fedex.test/ship/v1/shipments' => [200, ['output' => ['transactionShipments' => [['masterTrackingNumber' => '794600000001', 'pieceResponses' => [['trackingNumber' => '794600000001', 'packageDocuments' => [['encodedLabel' => base64_encode($zpl)]]]]]]]]],
                'fedex.test/track/v1/trackingnumbers' => [200, ['output' => ['completeTrackResults' => [['trackResults' => [['scanEvents' => [
                    ['date' => '2026-12-01T09:00:00+01:00', 'derivedStatusCode' => 'PU', 'eventDescription' => 'Picked up', 'scanLocation' => ['city' => 'Lugano', 'countryCode' => 'CH']],
                    ['date' => '2026-12-02T11:30:00+01:00', 'derivedStatusCode' => 'DL', 'eventDescription' => 'Delivered', 'scanLocation' => ['city' => 'Zurich', 'countryCode' => 'CH']],
                ]]]]]]]],
                'fedex.test/ship/v1/shipments/cancel' => [200, ['output' => ['cancelledShipment' => true, 'message' => 'Shipment cancelled']]],
            ],
            'sent' => static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/ship/v1/shipments') && $r->hasHeader('Authorization', 'Bearer tok')
                && $r['accountNumber']['value'] === '510087780'
                && $r['requestedShipment']['labelSpecification']['imageType'] === 'ZPLII'
                && $r['requestedShipment']['packageCount'] === 2,
            'connect_ok' => ['fedex.test/oauth/token' => [200, $token]],
            'connect_bad' => ['fedex.test/oauth/token' => [401, ['errors' => [['message' => 'Unauthorized']]]]],
        ],
        'swiss_post' => [
            'driver' => 'swiss_post', 'name' => 'Swiss Post', 'host' => 'swisspost.test', 'contract' => '60123456',
            'credentials' => ['client_id' => 'cid', 'client_secret' => 'csecret'],
            'format' => 'zpl', 'label_content' => $zpl, 'content_type' => 'text/plain', 'tracking' => '993400000001', 'remote_cancel' => false,
            'fake' => [
                'swisspost.test/OAuth/token' => [200, $token],
                'swisspost.test/barcode/v1/generateAddressLabel' => [200, ['item' => ['itemID' => 'x', 'identCode' => '993400000001', 'label' => base64_encode($zpl)]]],
                'swisspost.test/tracking/v1/shipments/993400000001' => [200, ['shipment' => ['events' => [
                    ['timestamp' => '2026-12-01T09:00:00+01:00', 'description' => 'Parcel collected', 'city' => 'Lugano'],
                    ['timestamp' => '2026-12-02T11:30:00+01:00', 'description' => 'Parcel delivered', 'city' => 'Zurich'],
                ]]]],
            ],
            'sent' => static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/generateAddressLabel') && $r->hasHeader('Authorization', 'Bearer tok')
                && $r['frankingLicense'] === '60123456'
                && $r['labelDefinition']['imageFileType'] === 'ZPL2'
                && $r['item']['recipient']['zip'] === '8001'
                && $r['customer']['name1'] === 'Alfa SA',
            'connect_ok' => ['swisspost.test/OAuth/token' => [200, $token]],
            'connect_bad' => ['swisspost.test/OAuth/token' => [400, ['error' => 'invalid_client']]],
        ],
        'brt' => [
            'driver' => 'brt', 'name' => 'BRT', 'host' => 'brt.test', 'contract' => '0301234',
            'credentials' => ['user_id' => 'brtuser', 'password' => 'brtpass', 'departure_depot' => '031'],
            'format' => 'zpl', 'label_content' => $zpl, 'content_type' => 'text/plain', 'tracking' => '000112345678', 'remote_cancel' => true,
            'fake' => [
                'brt.test/shipments/shipment' => [200, ['createResponse' => ['executionMessage' => ['code' => 0, 'severity' => 'INFO', 'codeDesc' => 'OK'], 'parcelNumberFrom' => '000112345678', 'labels' => ['label' => [['parcelNumberGeo' => '1', 'stream' => base64_encode($zpl)]]]]]],
                'brt.test/tracking/parcelID/000112345678' => [200, ['lista_eventi' => [
                    ['evento' => ['data' => '2026-12-01', 'ora' => '09:00', 'descrizione' => 'RITIRATA DAL CORRIERE', 'filiale' => ['nome' => 'LUGANO']]],
                    ['evento' => ['data' => '2026-12-02', 'ora' => '11:30', 'descrizione' => 'CONSEGNATA', 'filiale' => ['nome' => 'ZURIGO']]],
                ]]],
                'brt.test/shipments/delete' => [200, ['deleteResponse' => ['executionMessage' => ['code' => 0, 'severity' => 'INFO', 'codeDesc' => 'DELETED']]]],
            ],
            'sent' => static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/shipments/shipment')
                && $r['account']['userID'] === 'brtuser'
                && $r['createData']['senderCustomerCode'] === '0301234'
                && $r['createData']['departureDepot'] === '031'
                && $r['createData']['numberOfParcels'] === 2
                && $r['createData']['labelParameters']['outputType'] === 'ZPL'
                && $r['createData']['consigneeZIPCode'] === '8001',
            'connect_ok' => ['brt.test/shipments/delete' => [200, ['deleteResponse' => ['executionMessage' => ['code' => -63, 'severity' => 'ERROR', 'codeDesc' => 'NOT FOUND']]]]],
            'connect_bad' => ['brt.test/shipments/delete' => [401, ['message' => 'Unauthorized']]],
        ],
        'gls' => [
            'driver' => 'gls', 'name' => 'GLS', 'host' => 'gls.test', 'contract' => '2760012345',
            'credentials' => ['username' => 'glsuser', 'password' => 'glspass'],
            'format' => 'zpl', 'label_content' => $zpl, 'content_type' => 'text/plain', 'tracking' => 'ABC12345', 'remote_cancel' => true,
            'fake' => [
                'gls.test/shipments' => [201, ['CreatedShipment' => ['ParcelData' => [['TrackID' => 'ABC12345', 'ParcelNumber' => '123456789012']], 'PrintData' => [['Data' => base64_encode($zpl), 'LabelFormat' => 'ZEBRA']]]]],
                'gls.test/tracking/parcel/ABC12345' => [200, ['parcels' => [['events' => [
                    ['timestamp' => '2026-12-01T09:00:00+01:00', 'description' => 'Parcel picked up', 'city' => 'Lugano', 'country' => 'CH'],
                    ['timestamp' => '2026-12-02T11:30:00+01:00', 'description' => 'Delivered', 'city' => 'Zurich', 'country' => 'CH'],
                ]]]]],
                'gls.test/shipments/cancel/ABC12345' => [200, ['TrackID' => 'ABC12345', 'result' => 'CANCELLED']],
            ],
            'sent' => static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/shipments') && $r->method() === 'POST'
                && $r->hasHeader('Authorization', 'Basic '.base64_encode('glsuser:glspass'))
                && $r['Shipment']['Shipper']['ContactID'] === '2760012345'
                && count($r['Shipment']['ShipmentUnit']) === 2
                && $r['PrintingOptions']['ReturnLabels']['LabelFormat'] === 'ZEBRA',
            'connect_ok' => ['gls.test/shipments/endofday*' => [404, ['message' => 'No end of day report']]],
            'connect_bad' => ['gls.test/shipments/endofday*' => [401, ['message' => 'Unauthorized']]],
        ],
        'sda' => [
            'driver' => 'sda', 'name' => 'SDA', 'host' => 'sda.test', 'contract' => 'C12345',
            'credentials' => ['username' => 'sdauser', 'password' => 'sdapass'],
            'format' => 'pdf', 'label_content' => '%PDF-sda', 'content_type' => 'application/pdf', 'tracking' => 'SDA0001', 'remote_cancel' => true,
            'fake' => [
                'sda.test/shipments' => [201, ['waybill' => 'SDA0001', 'shipmentId' => 'SH-1', 'label' => base64_encode('%PDF-sda')]],
                'sda.test/tracking/SDA0001' => [200, ['events' => [
                    ['dateTime' => '2026-12-01T09:00:00+01:00', 'description' => 'Ritirata dal mittente', 'location' => 'Lugano'],
                    ['dateTime' => '2026-12-02T11:30:00+01:00', 'description' => 'Consegnata', 'location' => 'Zurigo'],
                ]]],
                'sda.test/shipments/SH-1' => [200, ['status' => 'CANCELLED']],
                'sda.test/customers/C12345' => [200, ['code' => 'C12345']],
            ],
            'sent' => static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/shipments') && $r->method() === 'POST'
                && $r->hasHeader('Authorization', 'Basic '.base64_encode('sdauser:sdapass'))
                && $r['customerCode'] === 'C12345'
                && $r['receiver']['zipCode'] === '8001'
                && count($r['parcels']) === 2,
            'connect_ok' => ['sda.test/customers/C12345' => [200, ['code' => 'C12345']]],
            'connect_bad' => ['sda.test/customers/C12345' => [401, ['message' => 'Unauthorized']]],
        ],
    ];
}

/**
 * The cases as datasets (one argument each), optionally only those whose carrier does (not) have a void call.
 *
 * @return array<string, array{0: array<string, mixed>}>
 */
function carrierDriverDataset(?bool $remoteCancel = null): array
{
    $cases = array_filter(carrierDriverCases(), static fn (array $case): bool => $remoteCancel === null || $case['remote_cancel'] === $remoteCancel);

    return array_map(static fn (array $case): array => [$case], $cases);
}

test('every external driver is registered with its credential keys and capabilities', function (): void {
    $definitions = collect($this->getJson('/api/v1/inventory/carrier-drivers')->assertOk()->json('data'))->keyBy('driver');

    expect($definitions->keys()->all())->toEqualCanonicalizing(ShippingManager::driverNames())
        ->and(collect($definitions['dhl']['fields'])->pluck('key')->all())->toContain('api_key', 'api_secret', 'base_url')
        ->and(collect($definitions['dhl']['fields'])->firstWhere('key', 'api_secret')['type'])->toBe('secret')
        ->and($definitions['dhl']['capabilities']['rates'])->toBeTrue()
        ->and($definitions['gls']['capabilities']['rates'])->toBeFalse()
        ->and($definitions['ups']['capabilities']['label_formats'])->toBe(['png', 'zpl'])
        ->and($definitions['local']['sender'])->toBeFalse();
});

test('a driver books with the documented body and the shipment keeps the label', function (array $case): void {
    Http::fake(carrierDriverFake($case['fake']));
    $carrier = carrierDriverMake($case);

    $shipment = carrierDriverBook($case, $carrier);

    expect($shipment['tracking_number'])->toBe($case['tracking'])
        ->and($shipment['label_format'])->toBe($case['format'])
        ->and($shipment['status'])->toBe('booked');

    Http::assertSent($case['sent']);

    $label = $this->get("/api/v1/inventory/shipments/{$shipment['id']}/label")->assertOk();

    expect($label->getContent())->toBe($case['label_content'])
        ->and($label->headers->get('Content-Type'))->toStartWith($case['content_type']);
})->with(carrierDriverDataset());

test('refreshing maps the carrier events to the normalized statuses', function (array $case): void {
    $this->travelTo('2026-11-30 08:00:00');
    Http::fake(carrierDriverFake($case['fake']));
    $shipment = carrierDriverBook($case, carrierDriverMake($case));

    $this->postJson("/api/v1/inventory/shipments/{$shipment['id']}/refresh")
        ->assertOk()
        ->assertJsonPath('status', 'delivered')
        ->assertJsonCount(3, 'tracking_events')
        ->assertJsonPath('tracking_events.1.status', 'picked_up')
        ->assertJsonPath('tracking_events.2.status', 'delivered');

    // The same news again stores nothing new.
    $this->postJson("/api/v1/inventory/shipments/{$shipment['id']}/refresh")->assertOk()->assertJsonCount(3, 'tracking_events');

    expect(Shipment::findOrFail($shipment['id'])->delivered_at)->not->toBeNull();
})->with(carrierDriverDataset());

test('a driver whose carrier has a void call cancels the shipment there', function (array $case): void {
    Http::fake(carrierDriverFake($case['fake']));
    $shipment = carrierDriverBook($case, carrierDriverMake($case));

    $this->postJson("/api/v1/inventory/shipments/{$shipment['id']}/cancel")
        ->assertOk()
        ->assertJsonPath('carrier_notified', true)
        ->assertJsonPath('shipment.status', 'cancelled');

    Http::assertSent(static fn (HttpRequest $r): bool => in_array($r->method(), ['DELETE', 'PUT', 'POST'], true) && (str_contains($r->url(), 'cancel') || str_contains($r->url(), 'delete') || str_ends_with($r->url(), '/shipments/SH-1')));

    expect(Shipment::findOrFail($shipment['id'])->status)->toBe('cancelled');

    // A cancelled shipment stays cancelled when the carrier still reports on it, and cannot be cancelled twice.
    $this->postJson("/api/v1/inventory/shipments/{$shipment['id']}/refresh")->assertOk()->assertJsonPath('status', 'cancelled');
    $this->postJson("/api/v1/inventory/shipments/{$shipment['id']}/cancel")->assertStatus(422);
})->with(carrierDriverDataset(true));

test('a driver without a void call cancels a booked shipment here only and refuses one on its way', function (array $case): void {
    Http::fake(carrierDriverFake($case['fake']));
    $carrier = carrierDriverMake($case);
    $first = carrierDriverBook($case, $carrier);

    $this->postJson("/api/v1/inventory/shipments/{$first['id']}/cancel")
        ->assertOk()
        ->assertJsonPath('carrier_notified', false)
        ->assertJsonPath('shipment.status', 'cancelled');

    $second = carrierDriverBook($case, $carrier);
    $this->postJson("/api/v1/inventory/shipments/{$second['id']}/tracking", ['status' => 'in_transit'])->assertCreated();

    $this->postJson("/api/v1/inventory/shipments/{$second['id']}/cancel")->assertStatus(422);
})->with(carrierDriverDataset(false));

test('the connection test accepts good credentials', function (array $case): void {
    $carrier = carrierDriverMake($case);
    Http::fake(carrierDriverFake($case['connect_ok']));

    $this->postJson("/api/v1/inventory/carriers/{$carrier->id}/test-connection")->assertOk()->assertJsonPath('ok', true)->assertJsonPath('driver', $case['driver']);

    Http::assertSentCount(1);
})->with(carrierDriverDataset());

test('the connection test answers 502 when the carrier refuses the credentials', function (array $case): void {
    $carrier = carrierDriverMake($case);
    Http::fake(carrierDriverFake($case['connect_bad']));

    $this->postJson("/api/v1/inventory/carriers/{$carrier->id}/test-connection")->assertStatus(502);
})->with(carrierDriverDataset());

test('rates are quoted by the drivers whose carrier has a rating api', function (): void {
    Http::fake(carrierDriverFake([
        'dhl.test/rates' => [200, ['products' => [['productName' => 'EXPRESS DOMESTIC', 'productCode' => 'N', 'totalPrice' => [['currencyType' => 'PULCL', 'priceCurrency' => 'CHF', 'price' => 30], ['currencyType' => 'BILLC', 'priceCurrency' => 'CHF', 'price' => 25.5]], 'deliveryCapabilities' => ['totalTransitDays' => 1, 'estimatedDeliveryDateAndTime' => '2026-12-05T12:00:00']]]]],
        'ups.test/security/v1/oauth/token' => [200, ['access_token' => 'tok', 'expires_in' => '3600']],
        'ups.test/api/rating/v2409/Shop' => [200, ['RateResponse' => ['RatedShipment' => [['Service' => ['Code' => '11'], 'TotalCharges' => ['CurrencyCode' => 'CHF', 'MonetaryValue' => '18.40'], 'GuaranteedDelivery' => ['BusinessDaysInTransit' => '2']]]]]],
        'fedex.test/oauth/token' => [200, ['access_token' => 'tok', 'expires_in' => '3600']],
        'fedex.test/rate/v1/rates/quotes' => [200, ['output' => ['rateReplyDetails' => [['serviceType' => 'FEDEX_EXPRESS_SAVER', 'serviceName' => 'FedEx Express Saver', 'ratedShipmentDetails' => [['totalNetCharge' => 21.0, 'currency' => 'CHF']]]]]]],
    ]));
    $cases = carrierDriverCases();
    $request = ['recipient' => $this->recipient, 'packages_count' => 1, 'gross_weight_kg' => 2];

    $dhl = $this->postJson('/api/v1/inventory/carriers/'.carrierDriverMake($cases['dhl'], 'DHL')->id.'/rates', $request)->assertOk();
    expect($dhl->json('data.0'))->toBe(['service_code' => 'N', 'service_name' => 'EXPRESS DOMESTIC', 'amount' => '25.50', 'currency' => 'CHF', 'transit_days' => 1, 'estimated_delivery' => '2026-12-05T11:00:00+00:00']);

    $ups = $this->postJson('/api/v1/inventory/carriers/'.carrierDriverMake($cases['ups'], 'UPS')->id.'/rates', $request)->assertOk();
    expect($ups->json('data.0.service_name'))->toBe('UPS Standard')
        ->and($ups->json('data.0.amount'))->toBe('18.40')
        ->and($ups->json('data.0.transit_days'))->toBe(2);

    $fedex = $this->postJson('/api/v1/inventory/carriers/'.carrierDriverMake($cases['fedex'], 'FDX')->id.'/rates', $request)->assertOk();
    expect($fedex->json('data.0.service_code'))->toBe('FEDEX_EXPRESS_SAVER')
        ->and($fedex->json('data.0.amount'))->toBe('21.00');

    Http::assertSent(static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/rates')
        && $r['accounts'][0]['number'] === '123456789'
        && $r['packages'][0]['weight'] === 2.0
        && $r['customerDetails']['shipperDetails']['postalCode'] === '6900');
});

test('a carrier without a rating api answers 422 to a rate request', function (): void {
    $carrier = carrierDriverMake(carrierDriverCases()['gls']);

    $this->postJson("/api/v1/inventory/carriers/{$carrier->id}/rates", ['recipient' => $this->recipient])->assertStatus(422);
});

test('a carrier refusal answers 502 and books nothing', function (): void {
    Http::fake(['dhl.test/shipments' => Http::response(['detail' => '<b>Invalid</b> postal code'], 400)]);
    $carrier = carrierDriverMake(carrierDriverCases()['dhl']);

    $message = $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $carrier->id, 'recipient' => $this->recipient])->assertStatus(502)->json('message');

    expect($message)->toStartWith('DHL refused the shipment:')->and($message)->not->toContain('<');
    expect(Shipment::query()->count())->toBe(0);
});

test('an unreachable carrier answers 502', function (): void {
    Http::fake(static function (): never {
        throw new ConnectionException('timeout');
    });
    $carrier = carrierDriverMake(carrierDriverCases()['dhl']);

    $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $carrier->id, 'recipient' => $this->recipient])->assertStatus(502)->assertJsonPath('message', 'DHL cannot be reached.');
});

test('a carrier with incomplete credentials is refused before any call', function (): void {
    Http::fake();
    $carrier = ShippingCarrier::findOrFail($this->postJson('/api/v1/inventory/carriers', [
        'code' => 'DHL', 'name' => 'DHL', 'driver' => 'dhl', 'contract_number' => '1', 'credentials' => ['api_key' => 'k'],
    ])->assertCreated()->json('id'));

    $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $carrier->id, 'recipient' => $this->recipient])->assertStatus(422);

    Http::assertNothingSent();
});

test('a parcel crossing a customs border is refused and an unsupported label format too', function (): void {
    Http::fake();
    $dhl = carrierDriverMake(carrierDriverCases()['dhl']);
    $ups = carrierDriverMake(carrierDriverCases()['ups'], 'UPS');

    $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $dhl->id, 'recipient' => ['country' => 'DE'] + $this->recipient])->assertStatus(422);
    $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $ups->id, 'recipient' => $this->recipient, 'label_format' => 'pdf'])->assertStatus(422);
    $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $ups->id, 'recipient' => $this->recipient, 'label_format' => 'gif'])->assertStatus(422);

    Http::assertNothingSent();
});

test('the label format defaults to the one configured on the carrier', function (): void {
    $case = carrierDriverCases()['fedex'];
    $case['credentials'] += ['label_format' => 'png'];
    Http::fake(carrierDriverFake(['fedex.test/oauth/token' => [200, ['access_token' => 'tok']], 'fedex.test/ship/v1/shipments' => [200, ['output' => ['transactionShipments' => [['masterTrackingNumber' => '7946', 'pieceResponses' => [['trackingNumber' => '7946', 'packageDocuments' => [['encodedLabel' => base64_encode('PNGDATA')]]]]]]]]]]));
    $carrier = carrierDriverMake($case);

    $shipment = $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $carrier->id, 'recipient' => $this->recipient])->assertCreated()->assertJsonPath('label_format', 'png')->json();

    Http::assertSent(static fn (HttpRequest $r): bool => str_ends_with($r->url(), '/ship/v1/shipments') && $r['requestedShipment']['labelSpecification']['imageType'] === 'PNG');

    $label = $this->get("/api/v1/inventory/shipments/{$shipment['id']}/label")->assertOk();
    expect($label->getContent())->toBe('PNGDATA')->and($label->headers->get('Content-Type'))->toBe('image/png');
});

test('sda prints a zpl label itself from the waybill', function (): void {
    $case = carrierDriverCases()['sda'];
    Http::fake(carrierDriverFake($case['fake']));
    $carrier = carrierDriverMake($case);

    $shipment = $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $carrier->id, 'recipient' => ['name' => 'Rossi ^SA'] + $this->recipient, 'label_format' => 'zpl'])
        ->assertCreated()->assertJsonPath('label_format', 'zpl')->assertJsonPath('tracking_number', 'SDA0001')->json();

    $label = $this->get("/api/v1/inventory/shipments/{$shipment['id']}/label")->assertOk()->getContent();

    expect($label)->toStartWith('^XA')->toContain('^BCN')->toContain('SDA0001')->toContain('Rossi  SA')->not->toContain('Rossi ^SA')->toEndWith('^XZ');
});

test('credentials are encrypted, never returned, and only the keys of the driver are accepted', function (): void {
    $case = carrierDriverCases()['dhl'];
    $carrier = carrierDriverMake($case);

    $listed = $this->getJson('/api/v1/inventory/carriers')->assertOk()->json('data.0');

    expect($listed)->not->toHaveKey('credentials')
        ->and(json_encode($listed))->not->toContain('"secret"')->not->toContain('newkey')
        ->and($listed['configured_credentials'])->toContain('api_key', 'api_secret', 'sender')
        ->and(ShippingCarrier::query()->toBase()->where('id', $carrier->id)->value('credentials'))->not->toContain('secret');

    $this->postJson('/api/v1/inventory/carriers', ['code' => 'X1', 'name' => 'X', 'driver' => 'dhl', 'credentials' => ['api_key' => 'k', 'proxy' => 'http://10.0.0.1']])
        ->assertUnprocessable()->assertJsonValidationErrors('credentials');
    $this->postJson('/api/v1/inventory/carriers', ['code' => 'X2', 'name' => 'X', 'driver' => 'dhl', 'credentials' => ['api_key' => 'k', 'label_format' => 'gif']])
        ->assertUnprocessable()->assertJsonValidationErrors('credentials.label_format');
    $this->postJson('/api/v1/inventory/carriers', ['code' => 'CARR', 'name' => 'Duplicate', 'driver' => 'dhl'])
        ->assertUnprocessable()->assertJsonValidationErrors('code');
});

test('carrier base urls must be public https addresses', function (): void {
    app()->instance(HostResolver::class, new StaticHostResolver(['dhl.internal-staging.com' => ['10.20.0.5']]));

    foreach (['http://dhl.test', 'https://127.0.0.1', 'https://dhl.internal-staging.com', 'file:///etc/passwd'] as $url) {
        $this->postJson('/api/v1/inventory/carriers', ['code' => 'X', 'name' => 'X', 'driver' => 'ups', 'credentials' => ['base_url' => $url]])
            ->assertUnprocessable()->assertJsonValidationErrors('credentials.base_url');
    }
});

test('a stored base url that points at a private network is never called', function (): void {
    Http::fake();
    $carrier = carrierDriverMake(carrierDriverCases()['dhl']);
    $carrier->forceFill(['credentials' => array_merge($carrier->credentials, ['base_url' => 'https://metadata.dhl.test'])])->save();
    app()->instance(HostResolver::class, new StaticHostResolver(['metadata.dhl.test' => ['169.254.169.254']]));

    $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $carrier->id, 'recipient' => $this->recipient])->assertStatus(502);

    Http::assertNothingSent();
});

test('updating a carrier keeps the secrets that are not sent', function (): void {
    $carrier = carrierDriverMake(carrierDriverCases()['dhl']);

    $this->putJson("/api/v1/inventory/carriers/{$carrier->id}", [
        'name' => 'DHL Express CH',
        'is_active' => false,
        'credentials' => ['api_key' => 'newkey', 'api_secret' => '', 'sender' => ['city' => 'Bellinzona']],
    ])->assertOk()->assertJsonPath('name', 'DHL Express CH')->assertJsonPath('is_active', false)->assertJsonPath('sender.city', 'Bellinzona')->assertJsonPath('sender.name', 'Alfa SA');

    $stored = ShippingCarrier::findOrFail($carrier->id);

    expect($stored->credentials['api_key'])->toBe('newkey')
        ->and($stored->credentials['api_secret'])->toBe('secret')
        ->and($stored->credentials['sender']['street'])->toBe('Via Lago 2')
        ->and($stored->driver)->toBe('dhl');

    $this->putJson("/api/v1/inventory/carriers/{$carrier->id}", ['credentials' => ['proxy' => 'x']])->assertUnprocessable();

    $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $carrier->id, 'recipient' => $this->recipient])->assertStatus(422);
});

test('another tenant sees, edits, tests, quotes and cancels nothing of this tenant', function (): void {
    Http::fake(carrierDriverFake(carrierDriverCases()['dhl']['fake']));
    $case = carrierDriverCases()['dhl'];
    $carrier = carrierDriverMake($case);
    $shipment = carrierDriverBook($case, $carrier);

    logisticsUser(logisticsTenant('Beta Logistica'));

    expect($this->getJson('/api/v1/inventory/carriers')->assertOk()->json('data'))->toBe([]);

    $this->putJson("/api/v1/inventory/carriers/{$carrier->id}", ['name' => 'Hijacked'])->assertNotFound();
    $this->postJson("/api/v1/inventory/carriers/{$carrier->id}/test-connection")->assertNotFound();
    $this->postJson("/api/v1/inventory/carriers/{$carrier->id}/rates", ['recipient' => $this->recipient])->assertNotFound();
    $this->postJson("/api/v1/inventory/shipments/{$shipment['id']}/cancel")->assertNotFound();
    $this->postJson('/api/v1/inventory/shipments', ['shipping_carrier_id' => $carrier->id, 'recipient' => $this->recipient])->assertUnprocessable();
});
