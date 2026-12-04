<?php

declare(strict_types=1);

namespace Modules\Inventory\Services\Shipping\Carriers;

use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Modules\Inventory\Contracts\CancelsCarrierShipments;
use Modules\Inventory\DTOs\CarrierBooking;
use Modules\Inventory\DTOs\CarrierTrackingEvent;
use Modules\Inventory\Exceptions\CarrierException;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * GLS through the ShipIT web service (REST, basic authentication, `glsVersion1` JSON). The carrier contract number is
 * the GLS contact ID of the shipper. Rating is not offered by the API.
 */
final class GlsDriver extends AbstractCarrierDriver implements CancelsCarrierShipments
{
    private const string PRODUCTION_URL = 'https://shipit-wa.gls-group.eu/backend/rs';

    private const string MEDIA_TYPE = 'application/glsVersion1+json';

    private const array LABEL_TYPES = ['pdf' => 'PDF', 'zpl' => 'ZEBRA'];

    public static function definition(): array
    {
        return [
            'code' => 'gls',
            'name' => 'GLS',
            'fields' => [
                ['key' => 'username', 'type' => 'text', 'required' => true],
                ['key' => 'password', 'type' => 'secret', 'required' => true],
                ...self::commonFields(),
            ],
            'capabilities' => ['rates' => false, 'cancel' => true, 'label_formats' => ['pdf', 'zpl']],
        ];
    }

    protected function brand(): string
    {
        return 'GLS';
    }

    protected function defaultBaseUrl(): string
    {
        return self::PRODUCTION_URL;
    }

    protected function client(ShippingCarrier $carrier): PendingRequest
    {
        $credentials = $this->credentials($carrier);

        return $this->http()
            ->withBasicAuth((string) $credentials['username'], (string) $credentials['password'])
            ->withHeaders(['Accept' => self::MEDIA_TYPE])
            ->contentType(self::MEDIA_TYPE);
    }

    public function testConnection(ShippingCarrier $carrier): void
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->get($this->url($carrier, '/shipments/endofday'), ['date' => now()->format('Y-m-d')]));

        if (in_array($response->status(), [401, 403], true)) {
            throw new CarrierException('GLS refused the login of carrier ['.$carrier->code.'].');
        }

        if ($response->serverError()) {
            throw new CarrierException('GLS connection test failed: '.$this->reasonOf($response, ['message']));
        }
    }

    public function book(ShippingCarrier $carrier, Shipment $shipment): CarrierBooking
    {
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $receiver = $this->receiver($shipment);
        $format = $this->labelFormat($carrier, $shipment);

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/shipments'), [
            'Shipment' => [
                'Product' => $this->serviceCode($carrier, $shipment, 'PARCEL'),
                'ShipmentReference' => [$shipment->shipment_number],
                'Shipper' => ['ContactID' => (string) $carrier->contract_number],
                'Consignee' => [
                    'Address' => array_filter([
                        'Name1' => $this->cut($receiver['name'] ?? ''),
                        'CountryCode' => $receiver['country_code'] ?? '',
                        'ZIPCode' => $receiver['zip_code'] ?? '',
                        'City' => $this->cut($receiver['city'] ?? ''),
                        'Street' => $this->cut($receiver['street'] ?? ''),
                        'eMail' => $receiver['email'] ?? null,
                        'MobilePhoneNumber' => $receiver['phone'] ?? null,
                    ], static fn (?string $value): bool => $value !== null && $value !== ''),
                ],
                'ShipmentUnit' => array_fill(0, $this->parcels($shipment), ['Weight' => $this->parcelWeightKg($shipment)]),
            ],
            'PrintingOptions' => ['ReturnLabels' => ['TemplateSet' => 'NONE', 'LabelFormat' => self::LABEL_TYPES[$format]]],
        ]));

        $created = $response->json('CreatedShipment');
        $parcel = $created['ParcelData'][0] ?? null;
        $tracking = $parcel['TrackID'] ?? null;
        $label = $created['PrintData'][0]['Data'] ?? null;

        if (! $response->successful() || ! is_string($tracking) || ! is_string($label)) {
            throw new CarrierException('GLS refused the shipment: '.$this->reasonOf($response, ['message', 'errors.0.description', 'title']));
        }

        return $this->booking($tracking, $format, $label, isset($parcel['ParcelNumber']) ? (string) $parcel['ParcelNumber'] : $tracking);
    }

    public function track(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->get($this->url($carrier, '/tracking/parcel/'.rawurlencode((string) $shipment->tracking_number))));

        if ($response->status() === 404) {
            return [];
        }

        $this->ensureSuccessful($response, 'tracking', ['message', 'title']);

        $events = [];

        foreach ((array) $response->json('parcels.0.events') as $event) {
            $status = $this->statusFromText((string) ($event['description'] ?? ''));

            if ($status === null || empty($event['timestamp'])) {
                continue;
            }

            $location = trim(($event['city'] ?? '').' '.($event['country'] ?? ''));

            $events[] = new CarrierTrackingEvent(
                status: $status,
                occurredAt: $this->utc((string) $event['timestamp']),
                description: $this->cut((string) $event['description'], 255),
                location: $location === '' ? null : $this->cut($location, 150),
            );
        }

        return $events;
    }

    public function cancel(ShippingCarrier $carrier, Shipment $shipment): void
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/shipments/cancel/'.rawurlencode((string) $shipment->tracking_number)), []));

        if (! $response->successful() || ! in_array($response->json('result'), ['CANCELLED', 'CANCELLATION_PENDING'], true)) {
            throw new CarrierException('GLS refused to cancel the shipment: '.$this->reasonOf($response, ['message', 'result', 'title']));
        }
    }
}
