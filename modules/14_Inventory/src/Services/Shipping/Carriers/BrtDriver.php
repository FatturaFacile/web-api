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
 * BRT (Bartolini) through its Italian shipment REST API: the account (`user_id`, `password`) travels in the body of
 * every call, the carrier contract number is the sender customer code and `departure_depot` the branch that collects.
 * The numeric sender reference (kept as the carrier reference) is derived from the shipment number and identifies the
 * shipment on delete. Rating is not offered by the API.
 */
final class BrtDriver extends AbstractCarrierDriver implements CancelsCarrierShipments
{
    private const string PRODUCTION_URL = 'https://api.brt.it/rest/v1';

    private const array OUTPUT_TYPES = ['pdf' => 'PDF', 'zpl' => 'ZPL'];

    public static function definition(): array
    {
        return [
            'code' => 'brt',
            'name' => 'BRT',
            'fields' => [
                ['key' => 'user_id', 'type' => 'text', 'required' => true],
                ['key' => 'password', 'type' => 'secret', 'required' => true],
                ['key' => 'departure_depot', 'type' => 'text', 'required' => true],
                ...self::commonFields(),
            ],
            'capabilities' => ['rates' => false, 'cancel' => true, 'label_formats' => ['pdf', 'zpl']],
        ];
    }

    protected function brand(): string
    {
        return 'BRT';
    }

    protected function defaultBaseUrl(): string
    {
        return self::PRODUCTION_URL;
    }

    protected function client(ShippingCarrier $carrier): PendingRequest
    {
        return $this->http();
    }

    /**
     * BRT has no login call: the account is proven by deleting a reference that cannot exist, which a valid account
     * answers with "not found" and a wrong one with an authentication error.
     */
    public function testConnection(ShippingCarrier $carrier): void
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/shipments/delete'), [
            'account' => $this->account($carrier),
            'deleteData' => ['senderCustomerCode' => (string) $carrier->contract_number, 'numericSenderReference' => 0],
        ]));

        // An unknown reference is the expected answer of a valid account; only an authentication error means refusal.
        if (in_array($response->status(), [401, 403], true) || $this->isAuthenticationError($response)) {
            throw new CarrierException('BRT refused the login of carrier ['.$carrier->code.'].');
        }

        if ($response->serverError()) {
            throw new CarrierException('BRT connection test failed: '.$this->reasonOf($response, ['deleteResponse.executionMessage.codeDesc']));
        }
    }

    public function book(ShippingCarrier $carrier, Shipment $shipment): CarrierBooking
    {
        $credentials = $this->credentials($carrier);
        $sender = $this->sender($carrier);
        $this->ensureNoCustoms($sender, $shipment);
        $receiver = $this->receiver($shipment);
        $format = $this->labelFormat($carrier, $shipment);
        $reference = $this->numericReference($shipment);

        $response = $this->call(fn (): Response => $this->client($carrier)->post($this->url($carrier, '/shipments/shipment'), [
            'account' => $this->account($carrier),
            'createData' => [
                'network' => ' ',
                'departureDepot' => (string) $credentials['departure_depot'],
                'senderCustomerCode' => (string) $carrier->contract_number,
                'deliveryFreightTypeCode' => $this->serviceCode($carrier, $shipment, 'DAP'),
                'consigneeCompanyName' => $this->cut($receiver['name'] ?? '', 35),
                'consigneeAddress' => $this->cut($receiver['street'] ?? '', 35),
                'consigneeZIPCode' => $receiver['zip_code'] ?? '',
                'consigneeCity' => $this->cut($receiver['city'] ?? '', 35),
                'consigneeCountryAbbreviationISOAlpha2' => $receiver['country_code'] ?? '',
                'consigneeTelephone' => $receiver['phone'] ?? '',
                'consigneeEMail' => $receiver['email'] ?? '',
                'numberOfParcels' => $this->parcels($shipment),
                'weightKG' => round($this->parcelWeightKg($shipment) * $this->parcels($shipment), 1),
                'numericSenderReference' => $reference,
                'alphanumericSenderReference' => $shipment->shipment_number,
                'isLabelRequired' => 1,
                'labelParameters' => ['outputType' => self::OUTPUT_TYPES[$format], 'offsetX' => 0, 'offsetY' => 0, 'isBorderRequired' => '0', 'isLogoRequired' => '0', 'model' => '1'],
            ],
        ]));

        $created = $response->json('createResponse');
        $parcel = $created['parcelNumberFrom'] ?? null;
        $label = $created['labels']['label'][0]['stream'] ?? null;

        if (! $response->successful() || $this->isAuthenticationError($response) || ! is_scalar($parcel) || ! is_string($label)) {
            throw new CarrierException('BRT refused the shipment: '.$this->reasonOf($response, ['createResponse.executionMessage.codeDesc', 'createResponse.executionMessage.message', 'message']));
        }

        return $this->booking((string) $parcel, $format, $label, (string) $reference);
    }

    public function track(ShippingCarrier $carrier, Shipment $shipment): array
    {
        $response = $this->call(fn (): Response => $this->client($carrier)->withHeaders($this->account($carrier))
            ->get($this->url($carrier, '/tracking/parcelID/'.rawurlencode((string) $shipment->tracking_number))));

        if ($response->status() === 404) {
            return [];
        }

        $this->ensureSuccessful($response, 'tracking', ['message']);

        $events = [];

        foreach ((array) $response->json('lista_eventi') as $row) {
            $event = $row['evento'] ?? [];
            $status = $this->statusFromText((string) ($event['descrizione'] ?? ''));

            if ($status === null || empty($event['data'])) {
                continue;
            }

            $events[] = new CarrierTrackingEvent(
                status: $status,
                occurredAt: $this->utc(trim($event['data'].' '.($event['ora'] ?? '00:00'))),
                description: $this->cut((string) $event['descrizione'], 255),
                location: empty($event['filiale']['nome']) ? null : $this->cut((string) $event['filiale']['nome'], 150),
            );
        }

        return $events;
    }

    public function cancel(ShippingCarrier $carrier, Shipment $shipment): void
    {
        $reference = (int) ($shipment->carrier_reference ?: $this->numericReference($shipment));

        $response = $this->call(fn (): Response => $this->client($carrier)->put($this->url($carrier, '/shipments/delete'), [
            'account' => $this->account($carrier),
            'deleteData' => ['senderCustomerCode' => (string) $carrier->contract_number, 'numericSenderReference' => $reference],
        ]));

        $severity = (string) $response->json('deleteResponse.executionMessage.severity', 'ERROR');

        if (! $response->successful() || $severity === 'ERROR') {
            throw new CarrierException('BRT refused to cancel the shipment: '.$this->reasonOf($response, ['deleteResponse.executionMessage.codeDesc', 'deleteResponse.executionMessage.message', 'message']));
        }
    }

    /**
     * @return array<string, string>
     */
    private function account(ShippingCarrier $carrier): array
    {
        $credentials = $this->credentials($carrier);

        return ['userID' => (string) $credentials['user_id'], 'password' => (string) $credentials['password']];
    }

    private function numericReference(Shipment $shipment): int
    {
        return (int) sprintf('%u', crc32($shipment->shipment_number)) % 999999999 + 1;
    }

    private function isAuthenticationError(Response $response): bool
    {
        $code = (int) $response->json('createResponse.executionMessage.code', $response->json('deleteResponse.executionMessage.code', 0));

        return in_array($code, [-1, -2, -3], true);
    }
}
