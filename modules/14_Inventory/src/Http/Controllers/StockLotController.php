<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Carbon\CarbonImmutable;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Storage;
use Modules\Inventory\Http\Requests\AddLotComponentRequest;
use Modules\Inventory\Http\Requests\PrecautionaryBlockRequest;
use Modules\Inventory\Http\Requests\StoreStockLotRequest;
use Modules\Inventory\Http\Requests\UploadLotCoaRequest;
use Modules\Inventory\Http\Requests\WmsQueryRequest;
use Modules\Inventory\Http\Resources\StockLotResource;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Services\ExpiredLotQuarantineService;
use Modules\Inventory\Services\InventoryPermissionChecker;
use Modules\Inventory\Services\LotRecallService;
use Modules\Inventory\Services\LotTraceabilityService;
use Modules\Inventory\Services\StockAllocationPlanner;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

#[OA\Tag(name: 'Inventory Lots', description: 'Batches with expiry, quarantine, two-level genealogy and certification references')]
final class StockLotController extends Controller
{
    #[OA\Get(
        path: '/api/v1/inventory/lots',
        summary: 'List lots',
        description: 'Lots with their expiry and certification references.',
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'stock_item_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'lot_level', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['raw_material', 'packaged'])),
            new OA\Parameter(name: 'is_quarantined', in: 'query', required: false, schema: new OA\Schema(type: 'boolean')),
            new OA\Parameter(name: 'compliance_status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['released', 'quarantine', 'blocked', 'expired'])),
            new OA\Parameter(name: 'expiring_within_days', in: 'query', required: false, schema: new OA\Schema(type: 'integer')),
            new OA\Parameter(name: 'search', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 25)),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Paginated lots', content: new OA\JsonContent(ref: '#/components/schemas/InventoryLotList')),
            new OA\Response(response: 401, description: 'Unauthenticated'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'List lots', tags: ['Inventory'])]
    public function index(Request $request): JsonResponse
    {
        $query = StockLot::query()
            ->with(['item', 'supplier', 'quants'])
            ->orderByRaw('expiration_date IS NULL')
            ->orderBy('expiration_date')
            ->orderBy('id');

        if ($request->filled('stock_item_id')) {
            $query->where('stock_item_id', $request->query('stock_item_id'));
        }

        if ($request->filled('supplier_id')) {
            $query->where('supplier_id', $request->query('supplier_id'));
        }

        if ($request->filled('lot_level')) {
            $query->where('lot_level', $request->query('lot_level'));
        }

        if ($request->has('is_quarantined')) {
            $query->where('is_quarantined', $request->boolean('is_quarantined'));
        }

        if ($request->filled('compliance_status')) {
            $status = (string) $request->query('compliance_status');
            if ($status === 'expired') {
                $query->where(static function ($q): void {
                    $q->where('compliance_status', 'expired')
                        ->orWhere(static function ($exp): void {
                            $exp->where('compliance_status', 'released')
                                ->whereNotNull('expiration_date')
                                ->whereDate('expiration_date', '<', today()->toDateString());
                        });
                });
            } else {
                $query->where('compliance_status', $status);
            }
        }

        if ($request->filled('expiring_within_days')) {
            $query->whereNotNull('expiration_date')->whereDate('expiration_date', '<=', CarbonImmutable::today()->addDays((int) $request->query('expiring_within_days')));
        }

        if ($request->filled('search')) {
            $term = '%'.strtolower(trim((string) $request->query('search'))).'%';
            $query->where(static function ($q) use ($term): void {
                $q->whereRaw('LOWER(lot_number) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(COALESCE(supplier_lot_number, \'\')) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(COALESCE(coa_reference, \'\')) LIKE ?', [$term])
                    ->orWhereHas('item', static function ($item) use ($term): void {
                        $item->whereRaw('LOWER(sku) LIKE ?', [$term])
                            ->orWhereRaw('LOWER(name) LIKE ?', [$term]);
                    });
            });
        }

        return response()->json(StockLotResource::collection($query->gridPaginate((int) $request->query('per_page', 25)))->response()->getData(true));
    }

    #[OA\Post(
        path: '/api/v1/inventory/lots',
        summary: 'Create a lot',
        description: 'Creates a raw material or packaged lot. Without an expiry date, the shelf life of the item counts from the manufacturing date, or from the receipt date.',
        tags: ['Inventory Lots'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/InventoryLotRequest')),
        responses: [
            new OA\Response(response: 201, description: 'Lot created', content: new OA\JsonContent(ref: '#/components/schemas/InventoryLot')),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Create a lot', tags: ['Inventory'])]
    public function store(StoreStockLotRequest $request): JsonResponse
    {
        $item = StockItem::findOrFail($request->string('stock_item_id')->value());
        $attributes = $request->validated();
        $attributes['company_id'] = $item->company_id;
        $attributes['product_id'] ??= $item->product_id;
        $attributes['lot_level'] ??= 'raw_material';
        $attributes['received_at'] ??= CarbonImmutable::today()->toDateString();

        if (empty($attributes['expiration_date']) && $item->shelf_life_days !== null) {
            $attributes['expiration_date'] = CarbonImmutable::parse($attributes['manufacturing_date'] ?? $attributes['production_date'] ?? $attributes['received_at'])->addDays($item->shelf_life_days)->toDateString();
        }

        // Mod 054: the removal alert date defaults to the governing date minus the item's alert lead days.
        if (empty($attributes['removal_alert_date']) && $item->alert_lead_days !== null) {
            $governing = (string) ($item->expiry_basis === 'best_before_date'
                ? ($attributes['best_before_date'] ?? $attributes['expiration_date'] ?? '')
                : ($attributes['expiration_date'] ?? $attributes['best_before_date'] ?? ''));

            if ($governing !== '') {
                $attributes['removal_alert_date'] = CarbonImmutable::parse($governing)->subDays((int) $item->alert_lead_days)->toDateString();
            }
        }

        $lot = StockLot::create($attributes);
        $lot->load(['item', 'supplier', 'quants']);

        return response()->json(new StockLotResource($lot), 201);
    }

    #[OA\Get(
        path: '/api/v1/inventory/lots/stock',
        summary: 'Stock by batch',
        description: 'On-hand and reserved quantities per lot and warehouse, with certification references.',
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'stock_item_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'warehouse_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'certification_reference', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Stock by batch', content: new OA\JsonContent(properties: [new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/InventoryLotStock'))])),
            new OA\Response(response: 401, description: 'Unauthenticated'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Stock by batch', tags: ['Inventory'])]
    public function stock(Request $request): JsonResponse
    {
        $query = StockQuant::query()
            ->with(['lot', 'bin.rack.aisle.zone'])
            ->whereNotNull('lot_id')
            ->where('quantity_on_hand', '>', 0);

        if ($request->filled('stock_item_id')) {
            $query->where('stock_item_id', $request->query('stock_item_id'));
        }

        if ($request->filled('warehouse_id')) {
            $query->whereHas('bin.rack.aisle.zone', static fn ($zone) => $zone->where('warehouse_id', $request->query('warehouse_id')));
        }

        if ($request->filled('certification_reference')) {
            $query->whereHas('lot', static fn ($lot) => $lot->where('certification_reference', $request->query('certification_reference')));
        }

        $rows = $query->get()
            ->groupBy(static fn (StockQuant $quant): string => $quant->lot_id.'|'.$quant->bin?->rack?->aisle?->zone?->warehouse_id)
            ->map(static function ($quants): array {
                $first = $quants->first();

                return [
                    'lot_id' => $first->lot_id,
                    'lot_number' => $first->lot?->lot_number,
                    'stock_item_id' => $first->stock_item_id,
                    'warehouse_id' => $first->bin?->rack?->aisle?->zone?->warehouse_id,
                    'expiration_date' => $first->lot?->expiration_date?->toDateString(),
                    'compliance_status' => $first->lot?->effectiveComplianceStatus() ?? 'released',
                    'is_quarantined' => (bool) $first->lot?->is_quarantined,
                    'certification_scheme' => $first->lot?->certification_scheme,
                    'certification_reference' => $first->lot?->certification_reference,
                    'certification_date' => $first->lot?->certification_date?->toDateString(),
                    'quantity_on_hand' => $quants->reduce(static fn (string $sum, StockQuant $quant): string => bcadd($sum, (string) $quant->quantity_on_hand, 4), '0'),
                    'quantity_reserved' => $quants->reduce(static fn (string $sum, StockQuant $quant): string => bcadd($sum, (string) $quant->quantity_reserved, 4), '0'),
                ];
            })
            ->values();

        return response()->json(['data' => $rows]);
    }

    #[OA\Get(
        path: '/api/v1/inventory/lots/{id}',
        summary: 'Get a lot',
        tags: ['Inventory Lots'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Lot', content: new OA\JsonContent(ref: '#/components/schemas/InventoryLot')),
            new OA\Response(response: 404, description: 'Lot not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Get a lot', tags: ['Inventory'])]
    public function show(string $id): JsonResponse
    {
        $lot = StockLot::with(['item', 'supplier', 'quants.bin.rack.aisle.zone.warehouse', 'serialNumbers'])
            ->findOrFail($id);

        return response()->json(new StockLotResource($lot));
    }

    #[OA\Patch(
        path: '/api/v1/inventory/lots/{id}',
        summary: 'Update a lot',
        description: 'Corrects expiry, supplier or certification data of a lot.',
        tags: ['Inventory Lots'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/InventoryLotRequest')),
        responses: [
            new OA\Response(response: 200, description: 'Lot updated', content: new OA\JsonContent(ref: '#/components/schemas/InventoryLot')),
            new OA\Response(response: 404, description: 'Lot not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Update a lot', tags: ['Inventory'])]
    public function update(string $id, StoreStockLotRequest $request): JsonResponse
    {
        $lot = StockLot::findOrFail($id);
        $lot->update($request->safe()->except(['stock_item_id']));
        $lot->load(['item', 'supplier', 'quants']);

        return response()->json(new StockLotResource($lot));
    }

    #[OA\Post(
        path: '/api/v1/inventory/lots/{id}/coa',
        operationId: 'inventoryLotUploadCoa',
        summary: 'Upload the certificate of analysis of a lot',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 200, description: 'Lot updated'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Upload Certificate of Analysis (CoA) for a lot', tags: ['Inventory'])]
    public function uploadCoa(string $id, UploadLotCoaRequest $request): JsonResponse
    {
        $lot = StockLot::findOrFail($id);
        $file = $request->file('file');
        $disk = 'local';
        $directory = "tenants/{$lot->tenant_id}/inventory/lots/{$lot->id}/coa";
        $path = $file->store($directory, $disk);

        $lot->update([
            'coa_document_path' => $path,
            'coa_disk' => $disk,
            'coa_original_name' => $file->getClientOriginalName(),
            'coa_mime_type' => $file->getClientMimeType(),
            'coa_size' => $file->getSize(),
            'coa_reference' => $request->input('coa_reference', $lot->coa_reference),
            'certification_scheme' => $request->input('certification_scheme', $lot->certification_scheme),
            'certification_date' => $request->input('certification_date', $lot->certification_date),
        ]);

        $lot->load(['item', 'supplier', 'quants']);

        return response()->json(new StockLotResource($lot));
    }

    #[OA\Get(
        path: '/api/v1/inventory/lots/{id}/coa',
        operationId: 'inventoryLotDownloadCoa',
        summary: 'Download the certificate of analysis of a lot',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'OK'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Download Certificate of Analysis (CoA) for a lot', tags: ['Inventory'])]
    public function downloadCoa(string $id): StreamedResponse|JsonResponse
    {
        $lot = StockLot::findOrFail($id);
        $disk = $lot->coa_disk ?: 'local';

        if (! $lot->coa_document_path || ! Storage::disk($disk)->exists($lot->coa_document_path)) {
            return response()->json(['message' => 'Certificate of Analysis not found for this lot.'], 404);
        }

        return Storage::disk($disk)->download(
            $lot->coa_document_path,
            $lot->coa_original_name ?: "coa-{$lot->lot_number}.pdf"
        );
    }

    #[OA\Post(
        path: '/api/v1/inventory/lots/{id}/components',
        summary: 'Record a component lot',
        description: 'States that this lot was made or packaged from another one, optionally on a production order.',
        tags: ['Inventory Lots'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(
            required: true,
            content: new OA\JsonContent(
                required: ['component_lot_id'],
                properties: [
                    new OA\Property(property: 'component_lot_id', type: 'string', format: 'uuid'),
                    new OA\Property(property: 'quantity_consumed', type: 'number'),
                    new OA\Property(property: 'production_order_id', type: 'string', format: 'uuid'),
                    new OA\Property(property: 'notes', type: 'string'),
                ]
            )
        ),
        responses: [
            new OA\Response(response: 201, description: 'Component recorded', content: new OA\JsonContent(properties: [new OA\Property(property: 'id', type: 'string', format: 'uuid'), new OA\Property(property: 'lot_id', type: 'string', format: 'uuid'), new OA\Property(property: 'component_lot_id', type: 'string', format: 'uuid')])),
            new OA\Response(response: 404, description: 'Lot not found'),
            new OA\Response(response: 422, description: 'Validation failed, or the link would create a loop'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Record a component lot', tags: ['Inventory'])]
    public function addComponent(string $id, AddLotComponentRequest $request, LotTraceabilityService $traceability): JsonResponse
    {
        $lot = StockLot::findOrFail($id);
        $component = StockLot::findOrFail($request->string('component_lot_id')->value());
        $link = $traceability->link($lot, $component, $request->safe()->except(['component_lot_id']));

        return response()->json(['id' => $link->id, 'lot_id' => $link->lot_id, 'component_lot_id' => $link->component_lot_id], 201);
    }

    #[OA\Get(
        path: '/api/v1/inventory/lots/{id}/traceability',
        summary: 'Trace a lot',
        description: 'The traceability list: backward from a finished lot to raw materials and suppliers, or forward from a raw lot to derived lots and their deliveries.',
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'direction', in: 'query', required: false, schema: new OA\Schema(type: 'string', default: 'backward', enum: ['backward', 'forward'])),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Traceability tree', content: new OA\JsonContent(ref: '#/components/schemas/InventoryLotTrace')),
            new OA\Response(response: 404, description: 'Lot not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Trace a lot', tags: ['Inventory'])]
    public function traceability(string $id, Request $request, LotTraceabilityService $traceability): JsonResponse
    {
        $lot = StockLot::with('item')->findOrFail($id);

        return response()->json($request->query('direction') === 'forward' ? $traceability->forward($lot) : $traceability->backward($lot));
    }

    #[OA\Get(
        path: '/api/v1/inventory/lots/{id}/graph',
        operationId: 'inventoryLotGraph',
        summary: 'Genealogy graph of a lot',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'direction', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'OK'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Bidirectional genealogy DAG for a lot', tags: ['Inventory'])]
    public function graph(string $id, Request $request, LotTraceabilityService $traceability): JsonResponse
    {
        $lot = StockLot::with('item')->findOrFail($id);
        $direction = (string) $request->query('direction', 'both');

        return response()->json($traceability->bidirectionalGraph($lot, $direction));
    }

    #[OA\Get(
        path: '/api/v1/inventory/traceability/ddt/{deliveryNoteId}/graph',
        operationId: 'inventoryTraceabilityDdtGraph',
        summary: 'Genealogy graph starting from a delivery note',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'deliveryNoteId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'direction', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'OK'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Bidirectional genealogy DAG starting from a Sales DDT', tags: ['Inventory'])]
    public function ddtGraph(string $deliveryNoteId, Request $request, LotTraceabilityService $traceability): JsonResponse
    {
        $user = $request->user();
        $tenantId = $user !== null ? (string) $user->current_tenant_id : '';

        return response()->json($traceability->graphFromDeliveryNote($tenantId, $deliveryNoteId, (string) $request->query('direction', 'backward')));
    }

    #[OA\Post(
        path: '/api/v1/inventory/lots/{id}/quarantine',
        summary: 'Quarantine a lot',
        description: 'Takes the lot out of reservations and picking. Units already reserved stay reserved, unless `move_stock` is true: then the unpicked holds are released and the lot\'s stock moves to the quarantine area of its warehouse.',
        tags: ['Inventory Lots'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [
            new OA\Property(property: 'reason', type: 'string'),
            new OA\Property(property: 'compliance_status', type: 'string', enum: ['quarantine', 'blocked']),
            new OA\Property(property: 'move_stock', type: 'boolean', example: false),
        ])),
        responses: [
            new OA\Response(response: 200, description: 'Lot quarantined', content: new OA\JsonContent(ref: '#/components/schemas/InventoryLot')),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Lot not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Quarantine a lot', tags: ['Inventory'])]
    public function quarantine(string $id, Request $request, LotRecallService $recall, InventoryPermissionChecker $permissions, ExpiredLotQuarantineService $shelfLife): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_BLOCK)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $lot = StockLot::findOrFail($id);
        $updated = $recall->quarantine(
            lot: $lot,
            reason: $request->input('reason'),
            status: (string) $request->input('compliance_status', 'quarantine'),
            cascadeDownstream: $request->boolean('cascade_downstream', false),
            actorId: $user?->id ? (string) $user->id : null,
        );

        // Mod 054: `move_stock` also moves the lot's stock to the quarantine area of its warehouse.
        if ($request->boolean('move_stock')) {
            $shelfLife->moveToQuarantine($updated->refresh(), (string) ($request->input('reason') ?: 'Manual quarantine'));
        }

        $updated->load(['item', 'supplier', 'quants']);

        return response()->json(new StockLotResource($updated));
    }

    #[OA\Post(
        path: '/api/v1/inventory/lots/{id}/block',
        operationId: 'inventoryLotBlock',
        summary: 'Precautionary block or quarantine of a lot',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 200, description: 'Lot blocked'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: '1-Click global precautionary block or quarantine for a lot', tags: ['Inventory'])]
    public function block(string $id, PrecautionaryBlockRequest $request, LotRecallService $recall, InventoryPermissionChecker $permissions): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_BLOCK)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $lot = StockLot::findOrFail($id);
        $updated = $recall->quarantine(
            lot: $lot,
            reason: $request->string('reason')->value(),
            status: $request->string('compliance_status', 'blocked')->value(),
            cascadeDownstream: $request->boolean('cascade_downstream', false),
            actorId: $user?->id ? (string) $user->id : null,
        );
        $updated->load(['item', 'supplier', 'quants']);

        return response()->json(new StockLotResource($updated));
    }

    #[OA\Post(
        path: '/api/v1/inventory/lots/{id}/release',
        summary: 'Release a lot from quarantine',
        tags: ['Inventory Lots'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'Lot released', content: new OA\JsonContent(ref: '#/components/schemas/InventoryLot')),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Lot not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Release a lot from quarantine', tags: ['Inventory'])]
    public function release(string $id, Request $request, LotRecallService $recall, InventoryPermissionChecker $permissions): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_BLOCK)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $lot = StockLot::findOrFail($id);
        $updated = $recall->release(
            lot: $lot,
            reason: $request->input('reason'),
            cascadeDownstream: $request->boolean('cascade_downstream', false),
            actorId: $user?->id ? (string) $user->id : null,
        );
        $updated->load(['item', 'supplier', 'quants']);

        return response()->json(new StockLotResource($updated));
    }

    #[OA\Get(
        path: '/api/v1/inventory/availability',
        summary: 'Stock available to reserve',
        description: 'The quants that can serve an item in a warehouse, in the order they will be taken, and the strategy in force.',
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'stock_item_id', in: 'query', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'warehouse_id', in: 'query', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Available stock in picking order', content: new OA\JsonContent(ref: '#/components/schemas/InventoryAvailability')),
            new OA\Response(response: 404, description: 'Item or warehouse not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Stock available to reserve', tags: ['Inventory'])]
    public function availability(Request $request, StockAllocationPlanner $planner): JsonResponse
    {
        $validated = $request->validate(['stock_item_id' => ['required', 'uuid'], 'warehouse_id' => ['required', 'uuid']]);
        $item = StockItem::findOrFail($validated['stock_item_id']);
        $warehouse = Warehouse::findOrFail($validated['warehouse_id']);

        return response()->json(['strategy' => $planner->strategyFor($item, $warehouse)->value, 'quants' => $planner->availability($item, $warehouse)]);
    }

    #[OA\Get(
        path: '/api/v1/inventory/lots/{id}/recall',
        operationId: 'wmsLotRecallReport',
        summary: 'Recall report of a lot',
        description: 'Forward trace of the lot through its genealogy: every affected lot with the stock still on hand (per bin and warehouse), the delivery notes and customers that received it (by batch number on the DDT lines and by the lot of the stock issued for a DDT) and the other documents that took stock of it. Read-only.',
        tags: ['Inventory Lots'],
        parameters: [new OA\Parameter(ref: '#/components/parameters/WmsRecordId')],
        responses: [
            new OA\Response(response: 200, description: 'Recall report', content: new OA\JsonContent(ref: '#/components/schemas/WmsLotRecall')),
            new OA\Response(ref: '#/components/responses/WmsUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/WmsNotFound', response: 404),
        ]
    )]
    public function recallReport(string $id, Request $request, LotRecallService $recall, InventoryPermissionChecker $permissions): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_RECALL)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        return response()->json($recall->report(StockLot::query()->findOrFail($id)));
    }

    #[OA\Post(
        path: '/api/v1/inventory/lots/{id}/recall',
        operationId: 'wmsLotRecall',
        summary: 'Recall a lot',
        description: 'Same report as the GET, and with quarantine=true (default) every affected lot is quarantined at once: its stock can no longer be reserved, picked, shipped or sold until released.',
        tags: ['Inventory Lots'],
        parameters: [new OA\Parameter(ref: '#/components/parameters/WmsRecordId')],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [
            new OA\Property(property: 'quarantine', type: 'boolean', example: true),
            new OA\Property(property: 'reason', type: 'string'),
            new OA\Property(property: 'compliance_status', type: 'string', enum: ['quarantine', 'blocked']),
            new OA\Property(property: 'cascade_downstream', type: 'boolean'),
        ])),
        responses: [
            new OA\Response(response: 200, description: 'Recall report, lots quarantined', content: new OA\JsonContent(ref: '#/components/schemas/WmsLotRecall')),
            new OA\Response(ref: '#/components/responses/WmsUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/WmsForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/WmsNotFound', response: 404),
            new OA\Response(ref: '#/components/responses/WmsUnprocessable', response: 422),
        ]
    )]
    public function recall(string $id, WmsQueryRequest $request, LotRecallService $recall, InventoryPermissionChecker $permissions): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_RECALL)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        return response()->json($recall->report(
            lot: StockLot::query()->findOrFail($id),
            quarantine: $request->boolean('quarantine', true),
            reason: $request->input('reason'),
            targetStatus: (string) $request->input('compliance_status', 'quarantine'),
            cascadeDownstream: $request->boolean('cascade_downstream', true),
            actorId: $user?->id ? (string) $user->id : null,
        ));
    }

    #[OA\Get(
        path: '/api/v1/inventory/lots/{id}/recall/export',
        operationId: 'inventoryLotRecallExport',
        summary: 'Export the recall dossier of a lot',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Lots'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'format', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'OK'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Export regulatory recall dossier as PDF or CSV', tags: ['Inventory'])]
    public function exportRecall(string $id, Request $request, LotRecallService $recall, InventoryPermissionChecker $permissions): Response|JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_RECALL)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $lot = StockLot::query()->findOrFail($id);
        $dossier = $recall->report($lot);
        $format = strtolower((string) $request->query('format', 'csv'));

        if ($format === 'pdf') {
            $pdf = $recall->exportPdf($dossier);

            return response($pdf, 200, [
                'Content-Type' => 'application/pdf',
                'Content-Disposition' => "attachment; filename=\"recall-dossier-{$lot->lot_number}.pdf\"",
            ]);
        }

        $csv = $recall->exportCsv($dossier);

        return response($csv, 200, [
            'Content-Type' => 'text/csv; charset=UTF-8',
            'Content-Disposition' => "attachment; filename=\"recall-dossier-{$lot->lot_number}.csv\"",
        ]);
    }
}
