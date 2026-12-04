<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Modules\Inventory\DTOs\CarrierRate;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Http\Requests\QuoteShipmentRatesRequest;
use Modules\Inventory\Http\Requests\UpdateShippingCarrierRequest;
use Modules\Inventory\Http\Resources\ShipmentResource;
use Modules\Inventory\Http\Resources\ShippingCarrierResource;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;
use Modules\Inventory\Services\Shipping\ShippingManager;
use OpenApi\Attributes as OA;

#[OA\Tag(name: 'Inventory Shipping', description: 'Carriers, shipments, labels and tracking')]
final class CarrierIntegrationController extends Controller
{
    #[OA\Get(
        path: '/api/v1/inventory/carrier-drivers',
        summary: 'List the carrier drivers',
        description: 'Every driver with the credential keys it reads (never values), the label formats it prints and whether it can quote rates or cancel a shipment with the carrier.',
        tags: ['Inventory Shipping'],
        responses: [
            new OA\Response(response: 200, description: 'Drivers', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
            new OA\Response(response: 401, description: 'Unauthenticated'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'List the carrier drivers', tags: ['Inventory'])]
    public function drivers(): JsonResponse
    {
        return response()->json(['data' => ShippingManager::definitions()]);
    }

    #[OA\Put(
        path: '/api/v1/inventory/carriers/{id}',
        summary: 'Update the connection settings of a carrier',
        description: 'The driver and the code never change. A credential left out or sent empty keeps its stored value.',
        tags: ['Inventory Shipping'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(properties: [
            new OA\Property(property: 'name', type: 'string'),
            new OA\Property(property: 'contract_number', type: 'string'),
            new OA\Property(property: 'is_active', type: 'boolean'),
            new OA\Property(property: 'credentials', type: 'object', description: 'Stored encrypted and never returned'),
            new OA\Property(property: 'tracking_url_template', type: 'string'),
        ])),
        responses: [
            new OA\Response(response: 200, description: 'Carrier updated', content: new OA\JsonContent(ref: '#/components/schemas/InventoryCarrier')),
            new OA\Response(response: 404, description: 'Carrier not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Update a carrier', tags: ['Inventory'])]
    public function update(string $id, UpdateShippingCarrierRequest $request): JsonResponse
    {
        $carrier = $this->ownCarrier($id);
        $data = $request->carrierData();

        if (array_key_exists('credentials', $data)) {
            $data['credentials'] = $this->mergeCredentials((array) $carrier->credentials, (array) $data['credentials']);
        }

        $carrier->update($data);

        return response()->json((new ShippingCarrierResource($carrier->refresh()))->resolve());
    }

    #[OA\Post(
        path: '/api/v1/inventory/carriers/{id}/test-connection',
        summary: 'Test the connection with a carrier',
        description: 'Logs in with the stored credentials. A carrier that refuses them or cannot be reached answers 502.',
        tags: ['Inventory Shipping'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'The credentials are accepted'),
            new OA\Response(response: 404, description: 'Carrier not found'),
            new OA\Response(response: 422, description: 'Credentials incomplete'),
            new OA\Response(response: 502, description: 'The carrier refused the credentials or could not be reached'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Test the connection with a carrier', tags: ['Inventory'])]
    public function testConnection(string $id, ShippingManager $shipping): JsonResponse
    {
        $carrier = ShippingCarrier::query()->findOrFail($id);
        $shipping->testConnection($carrier);

        return response()->json(['ok' => true, 'driver' => $carrier->driver]);
    }

    #[OA\Post(
        path: '/api/v1/inventory/carriers/{id}/rates',
        summary: 'Quote the rates of a carrier',
        description: 'Prices the parcel with the carrier: the services it offers with price, currency and transit time. Only drivers whose carrier has a rating API (DHL, UPS, FedEx) answer; the others answer 422.',
        tags: ['Inventory Shipping'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(
            required: ['recipient'],
            properties: [
                new OA\Property(property: 'stock_packing_list_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'packages_count', type: 'integer'),
                new OA\Property(property: 'gross_weight_kg', type: 'number'),
                new OA\Property(property: 'recipient', ref: '#/components/schemas/InventoryShipmentRecipient'),
            ]
        )),
        responses: [
            new OA\Response(response: 200, description: 'Rates', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object'))])),
            new OA\Response(response: 422, description: 'The carrier offers no rates or the parcel cannot be priced'),
            new OA\Response(response: 502, description: 'The carrier could not answer'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Quote the rates of a carrier', tags: ['Inventory'])]
    public function rates(string $id, QuoteShipmentRatesRequest $request, ShippingManager $shipping): JsonResponse
    {
        $carrier = ShippingCarrier::query()->findOrFail($id);
        $rates = $shipping->rates($carrier, $request->validated(), (string) auth()->id());

        return response()->json(['data' => array_map(static fn (CarrierRate $rate): array => $rate->toArray(), $rates)]);
    }

    #[OA\Post(
        path: '/api/v1/inventory/shipments/{id}/cancel',
        summary: 'Cancel a shipment',
        description: 'Voids the shipment with the carrier when its API allows it. Otherwise a shipment still in `booked` is voided in the application only (`carrier_notified` is false). Delivered, returned and already cancelled shipments are refused.',
        tags: ['Inventory Shipping'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Shipment cancelled', content: new OA\JsonContent(properties: [new OA\Property(property: 'carrier_notified', type: 'boolean'), new OA\Property(property: 'shipment', ref: '#/components/schemas/InventoryShipment')])),
            new OA\Response(response: 404, description: 'Shipment not found'),
            new OA\Response(response: 422, description: 'The shipment cannot be cancelled'),
            new OA\Response(response: 502, description: 'The carrier refused the cancellation'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Cancel a shipment', tags: ['Inventory'])]
    public function cancel(string $id, ShippingManager $shipping): JsonResponse
    {
        $shipment = Shipment::query()->with('carrier')->findOrFail($id);
        $notified = $shipping->cancel($shipment);

        return response()->json([
            'carrier_notified' => $notified,
            'shipment' => (new ShipmentResource($shipment->refresh()->load(['carrier', 'trackingEvents'])))->resolve(),
        ]);
    }

    /**
     * Carriers shared by every tenant (`tenant_id` null) are read-only.
     */
    private function ownCarrier(string $id): ShippingCarrier
    {
        $carrier = ShippingCarrier::query()->findOrFail($id);

        if ($carrier->tenant_id === null) {
            throw new StockRuleViolation('A shared carrier cannot be edited.');
        }

        return $carrier;
    }

    /**
     * A credential left out or sent empty keeps its stored value; a nested group (the sender) is merged key by key.
     *
     * @param  array<string, mixed>  $stored
     * @param  array<string, mixed>  $incoming
     * @return array<string, mixed>
     */
    private function mergeCredentials(array $stored, array $incoming): array
    {
        $merged = $stored;

        foreach ($incoming as $key => $value) {
            if (is_array($value)) {
                $merged[$key] = $this->mergeCredentials((array) ($stored[$key] ?? []), $value);
            } elseif ($value !== null && $value !== '') {
                $merged[$key] = $value;
            }
        }

        return $merged;
    }
}
