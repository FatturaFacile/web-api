<?php

declare(strict_types=1);

namespace Modules\Inventory\Services\Shipping\Carriers;

use Carbon\CarbonImmutable;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Modules\Inventory\Contracts\QuotesCarrierRates;
use Modules\Inventory\DTOs\CarrierBooking;
use Modules\Inventory\DTOs\CarrierRate;
use Modules\Inventory\DTOs\CarrierTrackingEvent;
use Modules\Inventory\Exceptions\CarrierException;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * DHL Express through the MyDHL API (REST, basic authentication with the API key and secret). The carrier contract
 * number is the DHL Express account number. The API has no call to void a shipment, so a cancel is local only.
 */
final class DhlExpressDriver extends AbstractCarrierDriver implements QuotesCarrierRates
{
    private const string PRODUCTION_URL = 'https://express.api.dhl.com/mydhlapi';

    /** DHL event type codes as the steps of this application. */
    private const array STATUS_MAP = [
        'PU' => 'picked_up',
        'PL' => 'in_transit',
        'DF' => 'in_transit',
        'AF' => 'in_transit',
        'AR' => 'in_transit',
        'CC' => 'in_transit',
        'WC' => 'out_for_delivery',
        'OK' => 'delivered',
        'OH' => 'failed',
        'MS' => 'failed',
        'NH' => 'failed',
        'RT' => 'returned',
    ];

    public static function definition(): array
    {
        return [
            'code' => 'dhl',
            'name' => 'DHL Express',
            'fields' => [
                ['key' => 'api_key', 'type' => 'text', 'required' => true],
                ['key' => 'api_secret', 'type' => 'secret', 'required' => true],
                ['key' => 'content_description', 'type' => 'text', 'required' => false],
                ...self::commonFields(),
            ],
            'capabilities' => ['rates' => true, 'cancel' => false, 'label_formats' => ['pdf', 'zpl']],
        ];
    }

    protected function brand(): string
    {
        return 'DHL';
    }

    protected function defaultBaseUrl(): string
    {
        return self::PRODUCTION_URL;
    }

    protected function client(ShippingCarrier $carrier): PendingRequest
    {
        $credentials = $this->credentials($carrier);

        return $this->http()->withBasicAuth((string) $credentials['api_key'], (string) $credentials['api_secret']);
    }

    public function testConnection(ShippingCarrier $carrier): void
    {
        $sender = $this->sender($carrier);
        $this->credentials($carrier);

        $response = $this->call(fn (): Response => $this->client($carrier)->get($this->url($carrier, '/address-validate'), [
            'type' => 'delivery',
            'countryCode' => $sender['country_code'] ?? 'CH',
            'postalCode' => $sender['zip_code'] ?? '',
            'cityName' => $sender['city'] ?? '',
            'strictValidation' => 'false',
        ]));

        if ($response->status() === 401 || $response->status() === 403) {
            throw new CarrierException('DHL refused the login of carrier ['.$carrier->code.'].');
        }

        $this->ensureSuccessful($response, 'connection test', ['detail', 'message']);
    }

    public function rates(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $receiver = $this->receiver($shipment);

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/rates'), [
            'customerDetails' => [
                'shipperDetails' => $this->postal($sender),
                'receiverDetails' => $this->postal($receiver),
            ],
            'accounts' => [['typeCode' => 'shipper', 'number' => (string) $carrier->contract_number]],
            'plannedShippingDateAndTime' => $this->shipDate(),
            'unitOfMeasurement' => 'metric',
            'isCustomsDeclarable' => false,
            'packages' => $this->packages($shipment),
        ]));

        $this->ensureSuccessful($response, 'rate request', ['detail', 'message']);

        $rates = [];

        foreach ((array) $response->json('products') as $product) {
            $price = collect((array) ($product['totalPrice'] ?? []))->firstWhere('currencyType', 'BILLC') ?? ($product['totalPrice'][0] ?? null);

            if (! is_array($price) || ! isset($price['price'])) {
                continue;
            }

            $estimate = $product['deliveryCapabilities']['estimatedDeliveryDateAndTime'] ?? null;

            $rates[] = new CarrierRate(
                serviceCode: (string) ($product['productCode'] ?? ''),
                serviceName: (string) ($product['productName'] ?? $product['productCode'] ?? ''),
                amount: number_format((float) $price['price'], 2, '.', ''),
                currency: (string) ($price['priceCurrency'] ?? 'CHF'),
                transitDays: isset($product['deliveryCapabilities']['totalTransitDays']) ? (int) $product['deliveryCapabilities']['totalTransitDays'] : null,
                estimatedDelivery: is_string($estimate) ? $this->utc($estimate) : null,
            );
        }

        return $rates;
    }

    public function book(ShippingCarrier $carrier, Shipment $shipment): CarrierBooking
    {
        $credentials = $this->credentials($carrier);
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $receiver = $this->receiver($shipment);
        $format = $this->labelFormat($carrier, $shipment);
        $domestic = ($sender['country_code'] ?? '') === ($receiver['country_code'] ?? '');

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/shipments'), [
            'plannedShippingDateAndTime' => $this->shipDate(),
            'pickup' => ['isRequested' => false],
            'productCode' => $this->serviceCode($carrier, $shipment, $domestic ? 'N' : 'U'),
            'accounts' => [['typeCode' => 'shipper', 'number' => (string) $carrier->contract_number]],
            'customerDetails' => [
                'shipperDetails' => $this->party($sender),
                'receiverDetails' => $this->party($receiver),
            ],
            'content' => [
                'packages' => $this->packages($shipment),
                'isCustomsDeclarable' => false,
                'description' => (string) ($credentials['content_description'] ?? 'Goods'),
                'unitOfMeasurement' => 'metric',
            ],
            'outputImageProperties' => [
                'encodingFormat' => $format,
                'imageOptions' => [['typeCode' => 'label', 'templateName' => 'ECOM26_84_001']],
            ],
        ]));

        $tracking = $response->json('shipmentTrackingNumber');
        $label = collect((array) $response->json('documents'))->firstWhere('typeCode', 'label');

        if (! $response->successful() || ! is_string($tracking) || $tracking === '' || ! is_array($label)) {
            throw new CarrierException('DHL refused the shipment: '.$this->reasonOf($response, ['detail', 'message']));
        }

        return $this->booking($tracking, $format, (string) ($label['content'] ?? ''), $response->json('dispatchConfirmationNumber'));
    }

    public function track(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->get($this->url($carrier, '/shipments/'.rawurlencode((string) $shipment->tracking_number).'/tracking'), ['trackingView' => 'all-checkpoints', 'levelOfDetail' => 'all']));

        if ($response->status() === 404) {
            return [];
        }

        $this->ensureSuccessful($response, 'tracking', ['detail', 'message']);

        $events = [];

        foreach ((array) $response->json('shipments.0.events') as $event) {
            $status = self::STATUS_MAP[$event['typeCode'] ?? ''] ?? $this->statusFromText((string) ($event['description'] ?? ''));

            if ($status === null || empty($event['date'])) {
                continue;
            }

            $events[] = new CarrierTrackingEvent(
                status: $status,
                occurredAt: $this->utc($event['date'].' '.($event['time'] ?? '00:00:00')),
                description: isset($event['description']) ? $this->cut((string) $event['description'], 255) : null,
                location: isset($event['serviceArea'][0]['description']) ? $this->cut((string) $event['serviceArea'][0]['description'], 150) : null,
            );
        }

        return $events;
    }

    /**
     * @param  array<string, string>  $address
     * @return array<string, array<string, string>>
     */
    private function party(array $address): array
    {
        return [
            'postalAddress' => $this->postal($address) + ['addressLine1' => $this->cut($address['street'] ?? '')],
            'contactInformation' => array_filter([
                'companyName' => $this->cut($address['name'] ?? ''),
                'fullName' => $this->cut($address['name'] ?? ''),
                'phone' => $address['phone'] ?? '0000000000',
                'email' => $address['email'] ?? null,
            ], static fn (?string $value): bool => $value !== null && $value !== ''),
        ];
    }

    /**
     * @param  array<string, string>  $address
     * @return array<string, string>
     */
    private function postal(array $address): array
    {
        return [
            'postalCode' => $address['zip_code'] ?? '',
            'cityName' => $this->cut($address['city'] ?? ''),
            'countryCode' => $address['country_code'] ?? '',
        ];
    }

    /**
     * @return list<array{weight: float, dimensions: array{length: int, width: int, height: int}}>
     */
    private function packages(Shipment $shipment): array
    {
        return array_fill(0, $this->parcels($shipment), [
            'weight' => $this->parcelWeightKg($shipment),
            'dimensions' => ['length' => 20, 'width' => 15, 'height' => 10],
        ]);
    }

    /** DHL refuses a planned date in the past: the next day at noon, in the GMT+01:00 notation of its documentation. */
    private function shipDate(): string
    {
        return CarbonImmutable::now('Europe/Zurich')->addDay()->setTime(12, 0)->format('Y-m-d\TH:i:s \G\M\TP');
    }
}
