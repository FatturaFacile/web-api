<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Carbon\CarbonImmutable;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Validation\ValidationException;
use Modules\Inventory\Http\Requests\PrecautionaryBlockRequest;
use Modules\Inventory\Http\Requests\StoreStockSerialRequest;
use Modules\Inventory\Http\Requests\UpdateStockSerialRequest;
use Modules\Inventory\Http\Resources\StockSerialResource;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Services\InventoryPermissionChecker;
use Modules\Inventory\Services\LotRecallService;
use Modules\Inventory\Services\LotTraceabilityService;
use OpenApi\Attributes as OA;

#[OA\Tag(name: 'Inventory Serials', description: 'Serial number registry, warranty tracking, compliance blocking and genealogy')]
final class StockSerialController extends Controller
{
    #[OA\Get(
        path: '/api/v1/inventory/serials',
        operationId: 'inventorySerialsIndex',
        summary: 'List serial numbers',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
        parameters: [
            new OA\Parameter(name: 'stock_item_id', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'lot_id', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'search', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'OK'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'List serial numbers', tags: ['Inventory'])]
    public function index(Request $request): JsonResponse
    {
        $query = StockSerialNumber::query()
            ->with(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice'])
            ->orderByDesc('created_at')
            ->orderBy('serial_number');

        if ($request->filled('stock_item_id')) {
            $query->where('stock_item_id', $request->query('stock_item_id'));
        }

        if ($request->filled('lot_id')) {
            $query->where('lot_id', $request->query('lot_id'));
        }

        if ($request->filled('status')) {
            $query->where('status', $request->query('status'));
        }

        if ($request->filled('compliance_status')) {
            $query->where('compliance_status', $request->query('compliance_status'));
        }

        if ($request->filled('warehouse_id')) {
            $query->where('current_warehouse_id', $request->query('warehouse_id'));
        }

        if ($request->filled('customer_id')) {
            $query->where('customer_id', $request->query('customer_id'));
        }

        if ($request->has('warranty_active')) {
            if ($request->boolean('warranty_active')) {
                $query->whereNotNull('warranty_end_date')->whereDate('warranty_end_date', '>=', today()->toDateString());
            } else {
                $query->where(static function ($q): void {
                    $q->whereNull('warranty_end_date')->orWhereDate('warranty_end_date', '<', today()->toDateString());
                });
            }
        }

        if ($request->filled('search')) {
            $term = '%'.strtolower(trim((string) $request->query('search'))).'%';
            $query->where(static function ($q) use ($term): void {
                $q->whereRaw('LOWER(serial_number) LIKE ?', [$term])
                    ->orWhereHas('item', static function ($item) use ($term): void {
                        $item->whereRaw('LOWER(sku) LIKE ?', [$term])
                            ->orWhereRaw('LOWER(name) LIKE ?', [$term]);
                    })
                    ->orWhereHas('lot', static function ($lot) use ($term): void {
                        $lot->whereRaw('LOWER(lot_number) LIKE ?', [$term]);
                    });
            });
        }

        return response()->json(
            StockSerialResource::collection($query->gridPaginate((int) $request->query('per_page', 25)))
                ->response()
                ->getData(true)
        );
    }

    #[OA\Post(
        path: '/api/v1/inventory/serials',
        operationId: 'inventorySerialsStore',
        summary: 'Register a serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 201, description: 'Serial number created'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Create a serial number', tags: ['Inventory'])]
    public function store(StoreStockSerialRequest $request): JsonResponse
    {
        $item = StockItem::findOrFail($request->string('stock_item_id')->value());
        $attributes = $request->validated();
        $serialNumber = (string) $attributes['serial_number'];

        $exists = StockSerialNumber::query()
            ->where('stock_item_id', $item->id)
            ->where('serial_number', $serialNumber)
            ->exists();

        if ($exists) {
            throw ValidationException::withMessages([
                'serial_number' => ["Serial number [{$serialNumber}] already exists for item [{$item->sku}]."],
            ]);
        }

        $attributes['company_id'] = $item->company_id;
        $attributes['product_id'] ??= $item->product_id;
        $attributes['status'] ??= 'in_stock';
        $attributes['compliance_status'] ??= 'released';

        if (! empty($attributes['warranty_start_date']) && empty($attributes['warranty_end_date'])) {
            $months = (int) ($attributes['warranty_months'] ?? 24);
            $attributes['warranty_end_date'] = CarbonImmutable::parse($attributes['warranty_start_date'])
                ->addMonths(max(1, $months))
                ->toDateString();
        }

        $serial = StockSerialNumber::create($attributes);
        $serial->load(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']);

        return response()->json(new StockSerialResource($serial), 201);
    }

    #[OA\Get(
        path: '/api/v1/inventory/serials/{id}',
        operationId: 'inventorySerialsShow',
        summary: 'Get a serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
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
    #[EnterpriseEndpoint(summary: 'Get a serial number', tags: ['Inventory'])]
    public function show(string $id): JsonResponse
    {
        $serial = StockSerialNumber::with(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice'])
            ->findOrFail($id);

        return response()->json(new StockSerialResource($serial));
    }

    #[OA\Patch(
        path: '/api/v1/inventory/serials/{id}',
        operationId: 'inventorySerialsUpdate',
        summary: 'Update a serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 200, description: 'Serial number updated'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Update a serial number', tags: ['Inventory'])]
    public function update(string $id, UpdateStockSerialRequest $request): JsonResponse
    {
        $serial = StockSerialNumber::findOrFail($id);
        $serial->update($request->validated());
        $serial->load(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']);

        return response()->json(new StockSerialResource($serial));
    }

    #[OA\Post(
        path: '/api/v1/inventory/serials/{id}/block',
        operationId: 'inventorySerialsBlock',
        summary: 'Precautionary block of a serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 200, description: 'Serial number blocked'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Block or quarantine a serial number', tags: ['Inventory'])]
    public function block(string $id, PrecautionaryBlockRequest $request, LotRecallService $recall, InventoryPermissionChecker $permissions): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::SERIALS_BLOCK)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $serial = StockSerialNumber::findOrFail($id);
        $updated = $recall->quarantineSerial(
            serial: $serial,
            reason: $request->string('reason')->value(),
            status: $request->string('compliance_status', 'blocked')->value(),
            actorId: $user?->id ? (string) $user->id : null,
        );
        $updated->load(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']);

        return response()->json(new StockSerialResource($updated));
    }

    #[OA\Post(
        path: '/api/v1/inventory/serials/{id}/quarantine',
        operationId: 'inventorySerialsQuarantine',
        summary: 'Quarantine a serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 200, description: 'Serial number quarantined'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Quarantine a serial number', tags: ['Inventory'])]
    public function quarantine(string $id, Request $request, LotRecallService $recall, InventoryPermissionChecker $permissions): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::SERIALS_BLOCK)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $serial = StockSerialNumber::findOrFail($id);
        $updated = $recall->quarantineSerial(
            serial: $serial,
            reason: $request->input('reason'),
            status: (string) $request->input('compliance_status', 'quarantine'),
            actorId: $user?->id ? (string) $user->id : null,
        );
        $updated->load(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']);

        return response()->json(new StockSerialResource($updated));
    }

    #[OA\Post(
        path: '/api/v1/inventory/serials/{id}/release',
        operationId: 'inventorySerialsRelease',
        summary: 'Release a serial number from quarantine',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 200, description: 'Serial number released'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Release a serial number from quarantine/block', tags: ['Inventory'])]
    public function release(string $id, Request $request, LotRecallService $recall, InventoryPermissionChecker $permissions): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::SERIALS_BLOCK)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        $serial = StockSerialNumber::findOrFail($id);
        $updated = $recall->releaseSerial($serial, $request->input('reason'));
        $updated->load(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']);

        return response()->json(new StockSerialResource($updated));
    }

    #[OA\Get(
        path: '/api/v1/inventory/serials/{id}/graph',
        operationId: 'inventorySerialsGraph',
        summary: 'Genealogy graph of a serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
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
    #[EnterpriseEndpoint(summary: 'Bidirectional genealogy DAG for a serial number', tags: ['Inventory'])]
    public function graph(string $id, Request $request, LotTraceabilityService $traceability): JsonResponse
    {
        $serial = StockSerialNumber::findOrFail($id);
        $direction = (string) $request->query('direction', 'both');

        return response()->json($traceability->bidirectionalGraph($serial, $direction));
    }

    #[OA\Get(
        path: '/api/v1/inventory/serials/{id}/recall',
        operationId: 'inventorySerialsRecallReport',
        summary: 'Recall report of a serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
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
    #[EnterpriseEndpoint(summary: 'Recall dossier for a serial number', tags: ['Inventory'])]
    public function recallReport(string $id, Request $request, LotRecallService $recall, InventoryPermissionChecker $permissions): JsonResponse
    {
        $user = $request->user();
        if ($user !== null && ! $permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_RECALL)) {
            return response()->json(['message' => 'Forbidden'], 403);
        }

        return response()->json($recall->serialRecallReport(StockSerialNumber::findOrFail($id)));
    }

    #[OA\Get(
        path: '/api/v1/inventory/serials/warranty-lookup',
        operationId: 'inventorySerialsWarrantyLookup',
        summary: 'Warranty lookup by serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
        parameters: [
            new OA\Parameter(name: 'serial_number', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'OK'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Lookup warranty status by serial number', tags: ['Inventory'])]
    public function warrantyLookup(Request $request): JsonResponse
    {
        $serialNumber = trim((string) $request->query('serial_number', ''));
        $serialId = trim((string) $request->query('id', ''));

        $query = StockSerialNumber::query()
            ->with(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']);

        if ($serialId !== '') {
            $serial = $query->findOrFail($serialId);
        } elseif ($serialNumber !== '') {
            $serial = $query->where('serial_number', $serialNumber)->firstOrFail();
        } else {
            return response()->json(['message' => 'serial_number or id is required.'], 422);
        }

        return response()->json(new StockSerialResource($serial));
    }

    #[OA\Patch(
        path: '/api/v1/inventory/serials/{id}/warranty',
        operationId: 'inventorySerialsUpdateWarranty',
        summary: 'Update the warranty of a serial number',
        security: [['bearerAuth' => []], ['tenantHeader' => []]],
        tags: ['Inventory Serials'],
        parameters: [
            new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 200, description: 'Warranty updated'),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Not found'),
            new OA\Response(response: 422, description: 'Validation failed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Override or extend serial warranty (RMA / manual)', tags: ['Inventory'])]
    public function updateWarranty(string $id, Request $request): JsonResponse
    {
        $validated = $request->validate([
            'warranty_months' => ['nullable', 'integer', 'min:1', 'max:240'],
            'warranty_start_date' => ['nullable', 'date'],
            'warranty_end_date' => ['nullable', 'date'],
            'warranty_terms' => ['nullable', 'string', 'max:2000'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ]);

        $serial = StockSerialNumber::findOrFail($id);

        if (! empty($validated['warranty_start_date']) && empty($validated['warranty_end_date'])) {
            $months = (int) ($validated['warranty_months'] ?? $serial->warranty_months ?? 24);
            $validated['warranty_end_date'] = CarbonImmutable::parse($validated['warranty_start_date'])
                ->addMonths(max(1, $months))
                ->toDateString();
        }

        $serial->update($validated);
        $serial->load(['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']);

        return response()->json(new StockSerialResource($serial));
    }
}
