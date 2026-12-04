<?php

declare(strict_types=1);

namespace Modules\Inventory\Services\Shipping\Carriers;

use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Modules\Inventory\DTOs\CarrierBooking;
use Modules\Inventory\DTOs\CarrierTrackingEvent;
use Modules\Inventory\Exceptions\CarrierException;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;

/**
 * Swiss Post parcels through the Digital Commerce API: OAuth2 client credentials, the Barcode API to generate the
 * address label (PDF or ZPL II) and the tracking API. The carrier contract number is the franking licence. The Barcode
 * API has no rating and no void call: a cancel is local only, unused labels are not invoiced.
 */
final class SwissPostDriver extends AbstractCarrierDriver
{
    private const string TOKEN_URL = 'https://api.post.ch';

    private const string PRODUCTION_URL = 'https://dcapi.apis.post.ch';

    private const string SCOPE = 'DCAPI_BARCODE_READ';

    private const array IMAGE_TYPES = ['pdf' => 'PDF', 'zpl' => 'ZPL2'];

    public static function definition(): array
    {
        return [
            'code' => 'swiss_post',
            'name' => 'Swiss Post',
            'fields' => [
                ['key' => 'client_id', 'type' => 'text', 'required' => true],
                ['key' => 'client_secret', 'type' => 'secret', 'required' => true],
                ['key' => 'domicile_post_office', 'type' => 'text', 'required' => false],
                ['key' => 'language', 'type' => 'select', 'required' => false, 'options' => ['DE', 'FR', 'IT', 'EN']],
                ...self::commonFields(),
            ],
            'capabilities' => ['rates' => false, 'cancel' => false, 'label_formats' => ['pdf', 'zpl']],
        ];
    }

    protected function brand(): string
    {
        return 'Swiss Post';
    }

    protected function defaultBaseUrl(): string
    {
        return self::PRODUCTION_URL;
    }

    protected function client(ShippingCarrier $carrier): PendingRequest
    {
        $credentials = $this->credentials($carrier);

        $token = $this->oauthToken($carrier, $this->url($carrier, '/OAuth/token', self::TOKEN_URL), [
            'grant_type' => 'client_credentials',
            'client_id' => (string) $credentials['client_id'],
            'client_secret' => (string) $credentials['client_secret'],
            'scope' => self::SCOPE,
        ], false);

        return $this->http()->withToken($token);
    }

    public function book(ShippingCarrier $carrier, Shipment $shipment): CarrierBooking
    {
        $credentials = $this->credentials($carrier);
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $format = $this->labelFormat($carrier, $shipment);
        $receiver = $this->receiver($shipment);

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/barcode/v1/generateAddressLabel'), [
            'language' => (string) ($credentials['language'] ?? 'DE'),
            'frankingLicense' => (string) $carrier->contract_number,
            'ppFranking' => false,
            'customer' => $this->address($sender) + array_filter(['domicilePostOffice' => $credentials['domicile_post_office'] ?? null]),
            'customerSystem' => 'FatturaFacile',
            'labelDefinition' => [
                'labelLayout' => 'A6',
                'printAddresses' => 'RECIPIENT_AND_CUSTOMER',
                'imageFileType' => self::IMAGE_TYPES[$format],
                'imageResolution' => 300,
                'printPreview' => false,
            ],
            'item' => [
                'itemID' => $shipment->shipment_number,
                'recipient' => $this->address($receiver) + array_filter(['phone' => $receiver['phone'] ?? null, 'email' => $receiver['email'] ?? null]),
                'attributes' => ['przl' => [$this->serviceCode($carrier, $shipment, 'PRI')]],
            ],
        ]));

        $item = $response->json('item');
        $identCode = $item['identCode'] ?? null;
        $label = $item['label'] ?? null;
        $label = is_array($label) ? ($label[0] ?? null) : $label;

        if (! $response->successful() || ! is_string($identCode) || ! is_string($label)) {
            throw new CarrierException('Swiss Post refused the shipment: '.$this->reasonOf($response, ['errors.0.message', 'detail', 'message']));
        }

        return $this->booking($identCode, $format, $label, isset($item['itemID']) ? (string) $item['itemID'] : null);
    }

    public function track(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->get($this->url($carrier, '/tracking/v1/shipments/'.rawurlencode((string) $shipment->tracking_number))));

        if ($response->status() === 404) {
            return [];
        }

        $this->ensureSuccessful($response, 'tracking', ['errors.0.message', 'detail', 'message']);

        $events = [];

        foreach ((array) $response->json('shipment.events') as $event) {
            $status = $this->statusFromText((string) ($event['description'] ?? ''));

            if ($status === null || empty($event['timestamp'])) {
                continue;
            }

            $events[] = new CarrierTrackingEvent(
                status: $status,
                occurredAt: $this->utc((string) $event['timestamp']),
                description: $this->cut((string) $event['description'], 255),
                location: empty($event['city']) ? null : $this->cut((string) $event['city'], 150),
            );
        }

        return $events;
    }

    /**
     * @param  array<string, string>  $address
     * @return array<string, string>
     */
    private function address(array $address): array
    {
        return [
            'name1' => $this->cut($address['name'] ?? '', 35),
            'street' => $this->cut($address['street'] ?? '', 35),
            'zip' => $address['zip_code'] ?? '',
            'city' => $this->cut($address['city'] ?? '', 35),
            'country' => $address['country_code'] ?? '',
        ];
    }
}
