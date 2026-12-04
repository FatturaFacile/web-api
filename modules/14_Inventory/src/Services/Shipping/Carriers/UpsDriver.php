<?php

declare(strict_types=1);

namespace Modules\Inventory\Services\Shipping\Carriers;

use Carbon\CarbonImmutable;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Str;
use Modules\Inventory\Contracts\CancelsCarrierShipments;
use Modules\Inventory\Contracts\QuotesCarrierRates;
use Modules\Inventory\DTOs\CarrierBooking;
use Modules\Inventory\DTOs\CarrierRate;
use Modules\Inventory\DTOs\CarrierTrackingEvent;
use Modules\Inventory\Exceptions\CarrierException;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * UPS through its OAuth REST APIs (rating, shipping, void, tracking). The carrier contract number is the UPS shipper
 * number. UPS prints labels as GIF/PNG images or as ZPL, never as PDF.
 */
final class UpsDriver extends AbstractCarrierDriver implements CancelsCarrierShipments, QuotesCarrierRates
{
    private const string PRODUCTION_URL = 'https://onlinetools.ups.com';

    private const string VERSION = 'v2409';

    private const array SERVICES = ['01' => 'UPS Next Day Air', '02' => 'UPS 2nd Day Air', '03' => 'UPS Ground', '07' => 'UPS Express', '08' => 'UPS Expedited', '11' => 'UPS Standard', '54' => 'UPS Express Plus', '65' => 'UPS Saver'];

    /** UPS activity status types as the steps of this application. */
    private const array STATUS_MAP = [
        'M' => 'booked',
        'MV' => 'cancelled',
        'P' => 'picked_up',
        'I' => 'in_transit',
        'O' => 'out_for_delivery',
        'D' => 'delivered',
        'X' => 'failed',
        'RS' => 'returned',
    ];

    public static function definition(): array
    {
        return [
            'code' => 'ups',
            'name' => 'UPS',
            'fields' => [
                ['key' => 'client_id', 'type' => 'text', 'required' => true],
                ['key' => 'client_secret', 'type' => 'secret', 'required' => true],
                ...self::commonFields(),
            ],
            'capabilities' => ['rates' => true, 'cancel' => true, 'label_formats' => ['png', 'zpl']],
        ];
    }

    protected function brand(): string
    {
        return 'UPS';
    }

    protected function defaultBaseUrl(): string
    {
        return self::PRODUCTION_URL;
    }

    protected function client(ShippingCarrier $carrier): PendingRequest
    {
        $credentials = $this->credentials($carrier);

        $token = $this->oauthToken($carrier, $this->url($carrier, '/security/v1/oauth/token'), [
            'grant_type' => 'client_credentials',
            'client_id' => (string) $credentials['client_id'],
            'client_secret' => (string) $credentials['client_secret'],
        ], true);

        return $this->http()->withToken($token)->withHeaders(['transId' => (string) Str::uuid(), 'transactionSrc' => 'FatturaFacile']);
    }

    public function rates(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/api/rating/'.self::VERSION.'/Shop'), [
            'RateRequest' => [
                'Request' => ['RequestOption' => 'Shop'],
                'Shipment' => $this->shipmentBody($carrier, $shipment, $sender, 'PackagingType'),
            ],
        ]));

        $this->ensureSuccessful($response, 'rate request', ['response.errors.0.message']);

        $rates = [];

        foreach ((array) $response->json('RateResponse.RatedShipment') as $rated) {
            $code = (string) ($rated['Service']['Code'] ?? '');
            $charge = $rated['NegotiatedRateCharges']['TotalCharge'] ?? $rated['TotalCharges'] ?? null;

            if ($code === '' || ! is_array($charge) || ! isset($charge['MonetaryValue'])) {
                continue;
            }

            $days = $rated['GuaranteedDelivery']['BusinessDaysInTransit'] ?? null;

            $rates[] = new CarrierRate(
                serviceCode: $code,
                serviceName: self::SERVICES[$code] ?? 'UPS '.$code,
                amount: number_format((float) $charge['MonetaryValue'], 2, '.', ''),
                currency: (string) ($charge['CurrencyCode'] ?? 'CHF'),
                transitDays: $days === null ? null : (int) $days,
            );
        }

        return $rates;
    }

    public function book(ShippingCarrier $carrier, Shipment $shipment): CarrierBooking
    {
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $format = $this->labelFormat($carrier, $shipment);

        $body = $this->shipmentBody($carrier, $shipment, $sender, 'Packaging') + [
            'Description' => 'Goods',
            'PaymentInformation' => ['ShipmentCharge' => [['Type' => '01', 'BillShipper' => ['AccountNumber' => (string) $carrier->contract_number]]]],
        ];
        $body['Service'] = ['Code' => $this->serviceCode($carrier, $shipment, '11')];

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/api/shipments/'.self::VERSION.'/ship'), [
            'ShipmentRequest' => [
                'Request' => ['RequestOption' => 'nonvalidate'],
                'Shipment' => $body,
                'LabelSpecification' => $format === 'zpl'
                    ? ['LabelImageFormat' => ['Code' => 'ZPL'], 'LabelStockSize' => ['Height' => '6', 'Width' => '4']]
                    : ['LabelImageFormat' => ['Code' => 'PNG']],
            ],
        ]));

        $results = $response->json('ShipmentResponse.ShipmentResults');
        $tracking = $results['PackageResults'][0]['TrackingNumber'] ?? null;
        $label = $results['PackageResults'][0]['ShippingLabel']['GraphicImage'] ?? null;

        if (! $response->successful() || ! is_string($tracking) || ! is_string($label)) {
            throw new CarrierException('UPS refused the shipment: '.$this->reasonOf($response, ['response.errors.0.message']));
        }

        return $this->booking($tracking, $format, $label, isset($results['ShipmentIdentificationNumber']) ? (string) $results['ShipmentIdentificationNumber'] : $tracking);
    }

    public function track(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->get($this->url($carrier, '/api/track/v1/details/'.rawurlencode((string) $shipment->tracking_number)), ['locale' => 'en_US']));

        if ($response->status() === 404) {
            return [];
        }

        $this->ensureSuccessful($response, 'tracking', ['response.errors.0.message']);

        $events = [];

        foreach ((array) $response->json('trackResponse.shipment.0.package.0.activity') as $activity) {
            $status = self::STATUS_MAP[$activity['status']['type'] ?? ''] ?? $this->statusFromText((string) ($activity['status']['description'] ?? ''));

            if ($status === null || empty($activity['date'])) {
                continue;
            }

            $address = $activity['location']['address'] ?? [];
            $location = trim(($address['city'] ?? '').' '.($address['countryCode'] ?? ''));

            $events[] = new CarrierTrackingEvent(
                status: $status,
                occurredAt: CarbonImmutable::createFromFormat('YmdHis', $activity['date'].str_pad((string) ($activity['time'] ?? '000000'), 6, '0', STR_PAD_LEFT), 'Europe/Zurich')->utc()->toIso8601String(),
                description: isset($activity['status']['description']) ? $this->cut((string) $activity['status']['description'], 255) : null,
                location: $location === '' ? null : $this->cut($location, 150),
            );
        }

        return $events;
    }

    public function cancel(ShippingCarrier $carrier, Shipment $shipment): void
    {
        $reference = (string) ($shipment->carrier_reference ?: $shipment->tracking_number);

        $response = $this->call(fn (): Response => $this->client($carrier)->delete($this->url($carrier, '/api/shipments/'.self::VERSION.'/void/cancel/'.rawurlencode($reference))));

        if (! $response->successful() || $response->json('VoidShipmentResponse.Response.ResponseStatus.Code') !== '1') {
            throw new CarrierException('UPS refused to cancel the shipment: '.$this->reasonOf($response, ['response.errors.0.message', 'VoidShipmentResponse.Response.ResponseStatus.Description']));
        }
    }

    /**
     * @param  array<string, string>  $sender
     * @return array<string, mixed>
     */
    private function shipmentBody(ShippingCarrier $carrier, Shipment $shipment, array $sender, string $packagingKey): array
    {
        $receiver = $this->receiver($shipment);
        $weight = number_format($this->parcelWeightKg($shipment), 1, '.', '');

        return [
            'Shipper' => $this->party($sender) + ['ShipperNumber' => (string) $carrier->contract_number],
            'ShipTo' => $this->party($receiver),
            'ShipFrom' => $this->party($sender),
            'Package' => array_fill(0, $this->parcels($shipment), [
                $packagingKey => ['Code' => '02'],
                'PackageWeight' => ['UnitOfMeasurement' => ['Code' => 'KGS'], 'Weight' => $weight],
            ]),
        ];
    }

    /**
     * @param  array<string, string>  $address
     * @return array<string, mixed>
     */
    private function party(array $address): array
    {
        return array_filter([
            'Name' => $this->cut($address['name'] ?? ''),
            'Phone' => isset($address['phone']) ? ['Number' => $address['phone']] : null,
            'Address' => [
                'AddressLine' => [$this->cut($address['street'] ?? '')],
                'City' => $this->cut($address['city'] ?? ''),
                'PostalCode' => $address['zip_code'] ?? '',
                'CountryCode' => $address['country_code'] ?? '',
            ],
        ]);
    }
}
