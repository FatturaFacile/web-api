<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Validation\Rule;
use Modules\Inventory\DTOs\CarrierTrackingEvent;
use Modules\Inventory\Http\Requests\BookShipmentRequest;
use Modules\Inventory\Http\Requests\StoreShippingCarrierRequest;
use Modules\Inventory\Http\Resources\ShipmentResource;
use Modules\Inventory\Http\Resources\ShippingCarrierResource;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;
use Modules\Inventory\Services\Shipping\ShippingManager;
use OpenApi\Attributes as OA;

#[OA\Tag(name: 'Inventory Shipping', description: 'Carriers, shipments, labels and tracking')]
final class ShippingController extends Controller
{
    #[OA\Get(
        path: '/api/v1/inventory/carriers',
        summary: 'List carriers',
        tags: ['Inventory Shipping'],
        responses: [
            new OA\Response(response: 200, description: 'Carriers', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/InventoryCarrier'))])),
            new OA\Response(response: 401, description: 'Unauthenticated'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'List carriers', tags: ['Inventory'])]
    public function carriers(): JsonResponse
    {
        return response()->json(['data' => ShippingCarrierResource::collection(ShippingCarrier::query()->orderBy('code')->get())->resolve()]);
    }

    #[OA\Post(
        path: '/api/v1/inventory/carriers',
        summary: 'Create a carrier',
        description: 'A carrier and the driver that talks to it. The `local` driver needs no API: it makes its own tracking numbers and labels. The `dpd_ch` driver uses the DPD Switzerland API and needs `credentials` with username, password and sender, and the invoicing number as `contract_number`.',
        tags: ['Inventory Shipping'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(
            required: ['code', 'name', 'driver'],
            properties: [
                new OA\Property(property: 'code', type: 'string', example: 'OWN'),
                new OA\Property(property: 'name', type: 'string', example: 'Own vans'),
                new OA\Property(property: 'driver', type: 'string', enum: ['local', 'dpd_ch', 'swiss_post', 'dhl', 'ups', 'fedex', 'brt', 'gls', 'sda']),
                new OA\Property(property: 'contract_number', type: 'string'),
                new OA\Property(property: 'credentials', type: 'object', description: 'Stored encrypted and never returned'),
                new OA\Property(property: 'tracking_url_template', type: 'string', example: 'https://carrier.example/track/{tracking_number}'),
            ]
        )),
        responses: [
            new OA\Response(response: 201, description: 'Carrier created', content: new OA\JsonContent(ref: '#/components/schemas/InventoryCarrier')),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Create a carrier', tags: ['Inventory'])]
    public function storeCarrier(StoreShippingCarrierRequest $request): JsonResponse
    {
        $carrier = ShippingCarrier::create($request->carrierData());

        return response()->json((new ShippingCarrierResource($carrier))->resolve(), 201);
    }

    #[OA\Post(
        path: '/api/v1/inventory/shipments',
        summary: 'Book a shipment',
        description: 'Books the shipment with the driver of the carrier and stores its tracking number and label. Packages and weight come from the packing list when one is given.',
        tags: ['Inventory Shipping'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(
            required: ['shipping_carrier_id', 'recipient'],
            properties: [
                new OA\Property(property: 'shipping_carrier_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'stock_packing_list_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'delivery_note_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'packages_count', type: 'integer'),
                new OA\Property(property: 'gross_weight_kg', type: 'number'),
                new OA\Property(property: 'recipient', ref: '#/components/schemas/InventoryShipmentRecipient'),
            ]
        )),
        responses: [
            new OA\Response(response: 201, description: 'Shipment booked', content: new OA\JsonContent(ref: '#/components/schemas/InventoryShipment')),
            new OA\Response(response: 422, description: 'Validation failed'),
            new OA\Response(response: 502, description: 'The carrier refused the booking'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Book a shipment', tags: ['Inventory'])]
    public function storeShipment(BookShipmentRequest $request, ShippingManager $shipping): JsonResponse
    {
        $carrier = ShippingCarrier::findOrFail($request->string('shipping_carrier_id')->value());
        $shipment = $shipping->book($carrier, $request->validated(), (string) auth()->id());

        return response()->json($this->present($shipment->load(['carrier', 'trackingEvents'])), 201);
    }

    #[OA\Get(
        path: '/api/v1/inventory/shipments/{id}',
        summary: 'Get a shipment',
        tags: ['Inventory Shipping'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Shipment with its tracking history', content: new OA\JsonContent(ref: '#/components/schemas/InventoryShipment')),
            new OA\Response(response: 404, description: 'Shipment not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Get a shipment', tags: ['Inventory'])]
    public function showShipment(string $id): JsonResponse
    {
        return response()->json($this->present(Shipment::with(['carrier', 'trackingEvents'])->findOrFail($id)));
    }

    #[OA\Get(
        path: '/api/v1/inventory/shipments/{id}/label',
        summary: 'Download a shipment label',
        tags: ['Inventory Shipping'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'The label in the format of the carrier: HTML for `local`, PDF or PNG or ZPL text for the others', content: [new OA\MediaType(mediaType: 'text/html', schema: new OA\Schema(type: 'string', description: 'HTML page of the label (carrier driver local)')), new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string', format: 'binary', description: 'PDF of the label (carrier driver dpd_ch)'))]),
            new OA\Response(response: 404, description: 'Shipment not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Download a shipment label', tags: ['Inventory'])]
    public function label(string $id): Response
    {
        $shipment = Shipment::findOrFail($id);

        $binary = ['pdf' => 'application/pdf', 'png' => 'image/png'];

        if (isset($binary[(string) $shipment->label_format])) {
            return response((string) base64_decode((string) $shipment->label_content, true), 200, ['Content-Type' => $binary[$shipment->label_format]]);
        }

        if ($shipment->label_format === 'zpl') {
            return response((string) $shipment->label_content, 200, ['Content-Type' => 'text/plain; charset=UTF-8', 'Content-Disposition' => 'inline; filename="label-'.$shipment->shipment_number.'.zpl"']);
        }

        return response((string) $shipment->label_content, 200, ['Content-Type' => 'text/html; charset=UTF-8']);
    }

    #[OA\Post(
        path: '/api/v1/inventory/shipments/{id}/tracking',
        summary: 'Add a tracking event',
        description: 'Records a status by hand, for carriers that have no API.',
        tags: ['Inventory Shipping'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(
            required: ['status'],
            properties: [
                new OA\Property(property: 'status', type: 'string', enum: ShippingManager::STATUSES),
                new OA\Property(property: 'occurred_at', type: 'string', format: 'date-time'),
                new OA\Property(property: 'description', type: 'string'),
                new OA\Property(property: 'location', type: 'string'),
            ]
        )),
        responses: [
            new OA\Response(response: 201, description: 'Event recorded', content: new OA\JsonContent(ref: '#/components/schemas/InventoryShipment')),
            new OA\Response(response: 404, description: 'Shipment not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Add a tracking event', tags: ['Inventory'])]
    public function addTrackingEvent(string $id, Request $request, ShippingManager $shipping): JsonResponse
    {
        $validated = $request->validate([
            'status' => ['required', 'string', Rule::in(ShippingManager::STATUSES)],
            'occurred_at' => ['nullable', 'date'],
            'description' => ['nullable', 'string', 'max:255'],
            'location' => ['nullable', 'string', 'max:150'],
        ]);

        $shipment = Shipment::findOrFail($id);
        $shipping->record($shipment, new CarrierTrackingEvent($validated['status'], $validated['occurred_at'] ?? now()->toIso8601String(), $validated['description'] ?? null, $validated['location'] ?? null), 'manual');

        return response()->json($this->present($shipment->load(['carrier', 'trackingEvents'])), 201);
    }

    #[OA\Post(
        path: '/api/v1/inventory/shipments/{id}/refresh',
        summary: 'Refresh tracking from the carrier',
        description: 'Asks the driver of the carrier for news. The `local` driver has none to give.',
        tags: ['Inventory Shipping'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Shipment with its tracking history', content: new OA\JsonContent(ref: '#/components/schemas/InventoryShipment')),
            new OA\Response(response: 404, description: 'Shipment not found'),
            new OA\Response(response: 502, description: 'The carrier could not answer'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Refresh tracking from the carrier', tags: ['Inventory'])]
    public function refresh(string $id, ShippingManager $shipping): JsonResponse
    {
        $shipment = Shipment::with('carrier')->findOrFail($id);

        return response()->json($this->present($shipping->refresh($shipment)->load(['carrier', 'trackingEvents'])));
    }

    /**
     * @return array<string, mixed>
     */
    private function present(Shipment $shipment): array
    {
        return (new ShipmentResource($shipment))->resolve();
    }
}
