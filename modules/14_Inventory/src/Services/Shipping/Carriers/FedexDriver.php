<?php

declare(strict_types=1);

namespace Modules\Inventory\Services\Shipping\Carriers;

use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Modules\Inventory\Contracts\CancelsCarrierShipments;
use Modules\Inventory\Contracts\QuotesCarrierRates;
use Modules\Inventory\DTOs\CarrierBooking;
use Modules\Inventory\DTOs\CarrierRate;
use Modules\Inventory\DTOs\CarrierTrackingEvent;
use Modules\Inventory\Exceptions\CarrierException;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * FedEx through its OAuth REST APIs (rates, ship, cancel, track). The carrier contract number is the FedEx account number.
 */
final class FedexDriver extends AbstractCarrierDriver implements CancelsCarrierShipments, QuotesCarrierRates
{
    private const string PRODUCTION_URL = 'https://apis.fedex.com';

    /** FedEx derived status codes as the steps of this application. */
    private const array STATUS_MAP = [
        'PU' => 'picked_up',
        'IT' => 'in_transit',
        'AR' => 'in_transit',
        'DP' => 'in_transit',
        'OD' => 'out_for_delivery',
        'DL' => 'delivered',
        'DE' => 'failed',
        'RS' => 'returned',
        'CA' => 'cancelled',
    ];

    private const array IMAGE_TYPES = ['pdf' => 'PDF', 'zpl' => 'ZPLII', 'png' => 'PNG'];

    public static function definition(): array
    {
        return [
            'code' => 'fedex',
            'name' => 'FedEx',
            'fields' => [
                ['key' => 'client_id', 'type' => 'text', 'required' => true],
                ['key' => 'client_secret', 'type' => 'secret', 'required' => true],
                ...self::commonFields(),
            ],
            'capabilities' => ['rates' => true, 'cancel' => true, 'label_formats' => ['pdf', 'zpl', 'png']],
        ];
    }

    protected function brand(): string
    {
        return 'FedEx';
    }

    protected function defaultBaseUrl(): string
    {
        return self::PRODUCTION_URL;
    }

    protected function client(ShippingCarrier $carrier): PendingRequest
    {
        $credentials = $this->credentials($carrier);

        $token = $this->oauthToken($carrier, $this->url($carrier, '/oauth/token'), [
            'grant_type' => 'client_credentials',
            'client_id' => (string) $credentials['client_id'],
            'client_secret' => (string) $credentials['client_secret'],
        ], false);

        return $this->http()->withToken($token)->withHeaders(['X-locale' => 'en_US']);
    }

    public function rates(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $receiver = $this->receiver($shipment);

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/rate/v1/rates/quotes'), [
            'accountNumber' => ['value' => (string) $carrier->contract_number],
            'requestedShipment' => [
                'shipper' => ['address' => $this->postal($sender)],
                'recipient' => ['address' => $this->postal($receiver)],
                'pickupType' => 'USE_SCHEDULED_PICKUP',
                'rateRequestType' => ['ACCOUNT'],
                'packagingType' => 'YOUR_PACKAGING',
                'requestedPackageLineItems' => $this->lineItems($shipment),
            ],
        ]));

        $this->ensureSuccessful($response, 'rate request', ['errors.0.message']);

        $rates = [];

        foreach ((array) $response->json('output.rateReplyDetails') as $detail) {
            $rated = $detail['ratedShipmentDetails'][0] ?? null;

            if (! is_array($rated) || ! isset($rated['totalNetCharge'])) {
                continue;
            }

            $rates[] = new CarrierRate(
                serviceCode: (string) ($detail['serviceType'] ?? ''),
                serviceName: (string) ($detail['serviceName'] ?? $detail['serviceType'] ?? ''),
                amount: number_format((float) $rated['totalNetCharge'], 2, '.', ''),
                currency: (string) ($rated['currency'] ?? 'CHF'),
                estimatedDelivery: isset($detail['commit']['dateDetail']['dayFormat']) ? $this->utc((string) $detail['commit']['dateDetail']['dayFormat']) : null,
            );
        }

        return $rates;
    }

    public function book(ShippingCarrier $carrier, Shipment $shipment): CarrierBooking
    {
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $receiver = $this->receiver($shipment);
        $format = $this->labelFormat($carrier, $shipment);

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/ship/v1/shipments'), [
            'labelResponseOptions' => 'LABEL',
            'accountNumber' => ['value' => (string) $carrier->contract_number],
            'requestedShipment' => [
                'shipDatestamp' => now('Europe/Zurich')->format('Y-m-d'),
                'serviceType' => $this->serviceCode($carrier, $shipment, 'FEDEX_EXPRESS_SAVER'),
                'packagingType' => 'YOUR_PACKAGING',
                'pickupType' => 'USE_SCHEDULED_PICKUP',
                'shippingChargesPayment' => ['paymentType' => 'SENDER'],
                'shipper' => $this->party($sender),
                'recipients' => [$this->party($receiver)],
                'labelSpecification' => [
                    'labelFormatType' => 'COMMON2D',
                    'imageType' => self::IMAGE_TYPES[$format],
                    'labelStockType' => $format === 'zpl' ? 'STOCK_4X6' : 'PAPER_85X11_TOP_HALF_LABEL',
                ],
                'packageCount' => $this->parcels($shipment),
                'requestedPackageLineItems' => $this->lineItems($shipment),
            ],
        ]));

        $result = $response->json('output.transactionShipments.0');
        $tracking = $result['masterTrackingNumber'] ?? $result['pieceResponses'][0]['trackingNumber'] ?? null;
        $label = $result['pieceResponses'][0]['packageDocuments'][0]['encodedLabel'] ?? null;

        if (! $response->successful() || ! is_string($tracking) || ! is_string($label)) {
            throw new CarrierException('FedEx refused the shipment: '.$this->reasonOf($response, ['errors.0.message']));
        }

        return $this->booking($tracking, $format, $label, $tracking);
    }

    public function track(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/track/v1/trackingnumbers'), [
            'includeDetailedScans' => true,
            'trackingInfo' => [['trackingNumberInfo' => ['trackingNumber' => (string) $shipment->tracking_number]]],
        ]));

        if ($response->status() === 404) {
            return [];
        }

        $this->ensureSuccessful($response, 'tracking', ['errors.0.message']);

        $events = [];

        foreach ((array) $response->json('output.completeTrackResults.0.trackResults.0.scanEvents') as $scan) {
            $status = self::STATUS_MAP[$scan['derivedStatusCode'] ?? ''] ?? $this->statusFromText((string) ($scan['eventDescription'] ?? ''));

            if ($status === null || empty($scan['date'])) {
                continue;
            }

            $location = trim(($scan['scanLocation']['city'] ?? '').' '.($scan['scanLocation']['countryCode'] ?? ''));

            $events[] = new CarrierTrackingEvent(
                status: $status,
                occurredAt: $this->utc((string) $scan['date']),
                description: isset($scan['eventDescription']) ? $this->cut((string) $scan['eventDescription'], 255) : null,
                location: $location === '' ? null : $this->cut($location, 150),
            );
        }

        return $events;
    }

    public function cancel(ShippingCarrier $carrier, Shipment $shipment): void
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->put($this->url($carrier, '/ship/v1/shipments/cancel'), [
            'accountNumber' => ['value' => (string) $carrier->contract_number],
            'trackingNumber' => (string) $shipment->tracking_number,
        ]));

        if (! $response->successful() || $response->json('output.cancelledShipment') !== true) {
            throw new CarrierException('FedEx refused to cancel the shipment: '.$this->reasonOf($response, ['errors.0.message', 'output.message']));
        }
    }

    /**
     * @param  array<string, string>  $address
     * @return array<string, mixed>
     */
    private function party(array $address): array
    {
        return [
            'contact' => array_filter([
                'personName' => $this->cut($address['name'] ?? ''),
                'companyName' => $this->cut($address['name'] ?? ''),
                'phoneNumber' => $address['phone'] ?? '0000000000',
                'emailAddress' => $address['email'] ?? null,
            ], static fn (?string $value): bool => $value !== null && $value !== ''),
            'address' => $this->postal($address) + ['streetLines' => [$this->cut($address['street'] ?? '')]],
        ];
    }

    /**
     * @param  array<string, string>  $address
     * @return array<string, string>
     */
    private function postal(array $address): array
    {
        return [
            'city' => $this->cut($address['city'] ?? ''),
            'postalCode' => $address['zip_code'] ?? '',
            'countryCode' => $address['country_code'] ?? '',
        ];
    }

    /**
     * @return list<array{weight: array{units: string, value: float}}>
     */
    private function lineItems(Shipment $shipment): array
    {
        return array_fill(0, $this->parcels($shipment), ['weight' => ['units' => 'KG', 'value' => $this->parcelWeightKg($shipment)]]);
    }
}
