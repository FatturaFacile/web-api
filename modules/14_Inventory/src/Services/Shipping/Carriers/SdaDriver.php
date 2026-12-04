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
 * SDA Express Courier (Poste Italiane group) through its customer REST API (basic authentication). The carrier contract
 * number is the customer code. The API returns the waybill number and a PDF label; when a ZPL label is asked for, the
 * application prints it itself from the waybill. Rating is not offered by the API.
 */
final class SdaDriver extends AbstractCarrierDriver implements CancelsCarrierShipments
{
    private const string PRODUCTION_URL = 'https://api.sda.it/v1';

    public static function definition(): array
    {
        return [
            'code' => 'sda',
            'name' => 'SDA',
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
        return 'SDA';
    }

    protected function defaultBaseUrl(): string
    {
        return self::PRODUCTION_URL;
    }

    protected function client(ShippingCarrier $carrier): PendingRequest
    {
        $credentials = $this->credentials($carrier);

        return $this->http()->withBasicAuth((string) $credentials['username'], (string) $credentials['password']);
    }

    public function testConnection(ShippingCarrier $carrier): void
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->get($this->url($carrier, '/customers/'.rawurlencode((string) $carrier->contract_number))));

        if (in_array($response->status(), [401, 403], true)) {
            throw new CarrierException('SDA refused the login of carrier ['.$carrier->code.'].');
        }

        $this->ensureSuccessful($response, 'connection test', ['message']);
    }

    public function book(ShippingCarrier $carrier, Shipment $shipment): CarrierBooking
    {
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $receiver = $this->receiver($shipment);
        $format = $this->labelFormat($carrier, $shipment);

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/shipments'), [
            'customerCode' => (string) $carrier->contract_number,
            'service' => $this->serviceCode($carrier, $shipment, 'STANDARD'),
            'senderReference' => $shipment->shipment_number,
            'sender' => $this->address($sender),
            'receiver' => $this->address($receiver),
            'parcels' => array_fill(0, $this->parcels($shipment), ['weightKg' => $this->parcelWeightKg($shipment)]),
            'labelFormat' => 'PDF',
        ]));

        $waybill = $response->json('waybill');
        $label = $response->json('label');

        if (! $response->successful() || ! is_string($waybill) || $waybill === '') {
            throw new CarrierException('SDA refused the shipment: '.$this->reasonOf($response, ['message', 'error']));
        }

        $reference = (string) ($response->json('shipmentId') ?? $waybill);

        if ($format === 'zpl') {
            return $this->localZplBooking($carrier, $shipment, $waybill, $reference);
        }

        if (! is_string($label)) {
            throw new CarrierException('SDA answered without a label.');
        }

        return $this->booking($waybill, 'pdf', $label, $reference);
    }

    public function track(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->get($this->url($carrier, '/tracking/'.rawurlencode((string) $shipment->tracking_number))));

        if ($response->status() === 404) {
            return [];
        }

        $this->ensureSuccessful($response, 'tracking', ['message', 'error']);

        $events = [];

        foreach ((array) $response->json('events') as $event) {
            $status = $this->statusFromText((string) ($event['description'] ?? ''));

            if ($status === null || empty($event['dateTime'])) {
                continue;
            }

            $events[] = new CarrierTrackingEvent(
                status: $status,
                occurredAt: $this->utc((string) $event['dateTime']),
                description: $this->cut((string) $event['description'], 255),
                location: empty($event['location']) ? null : $this->cut((string) $event['location'], 150),
            );
        }

        return $events;
    }

    public function cancel(ShippingCarrier $carrier, Shipment $shipment): void
    {
        $reference = (string) ($shipment->carrier_reference ?: $shipment->tracking_number);

        $response = $this->call(fn (): Response => $this->client($carrier)->delete($this->url($carrier, '/shipments/'.rawurlencode($reference))));

        if (! $response->successful()) {
            throw new CarrierException('SDA refused to cancel the shipment: '.$this->reasonOf($response, ['message', 'error']));
        }
    }

    /**
     * @param  array<string, string>  $address
     * @return array<string, string>
     */
    private function address(array $address): array
    {
        return array_filter([
            'name' => $this->cut($address['name'] ?? ''),
            'address' => $this->cut($address['street'] ?? ''),
            'zipCode' => $address['zip_code'] ?? '',
            'city' => $this->cut($address['city'] ?? ''),
            'country' => $address['country_code'] ?? '',
            'phone' => $address['phone'] ?? null,
            'email' => $address['email'] ?? null,
        ], static fn (?string $value): bool => $value !== null && $value !== '');
    }
}
