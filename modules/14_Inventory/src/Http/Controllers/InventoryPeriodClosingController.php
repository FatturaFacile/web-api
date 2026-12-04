<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Modules\Inventory\Http\Requests\ClosePeriodRequest;
use Modules\Inventory\Http\Requests\ListPeriodClosingsRequest;
use Modules\Inventory\Http\Requests\ReopenPeriodRequest;
use Modules\Inventory\Http\Resources\InventoryPeriodClosingResource;
use Modules\Inventory\Models\InventoryPeriodClosing;
use Modules\Inventory\Services\InventoryPeriodClosingService;
use OpenApi\Attributes as OA;

#[OA\Tag(name: 'Inventory Period Closing', description: 'Monthly inventory closing per warehouse: valuation freeze, ledger reconciliation journal, backdating block, audited reopening')]
final class InventoryPeriodClosingController extends Controller
{
    #[OA\Get(
        path: '/api/v1/inventory/period-closings',
        operationId: 'listInventoryPeriodClosings',
        summary: 'List inventory period closings',
        tags: ['Inventory Period Closing'],
        parameters: [
            new OA\Parameter(name: 'period', in: 'query', required: false, schema: new OA\Schema(type: 'string', example: '2026-11')),
            new OA\Parameter(name: 'warehouse_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['closed', 'reopened'])),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 25)),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Paginated closings, newest period first'),
            new OA\Response(response: 403, description: 'Not a member of the tenant'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'List inventory period closings', tags: ['Inventory'])]
    public function index(ListPeriodClosingsRequest $request): JsonResponse
    {
        $query = InventoryPeriodClosing::query()->with('warehouse')->orderByDesc('period')->orderBy('warehouse_id');

        foreach (['period', 'warehouse_id', 'status'] as $filter) {
            if ($request->filled($filter)) {
                $query->where($filter, $request->query($filter));
            }
        }

        return response()->json(InventoryPeriodClosingResource::collection($query->paginate((int) $request->query('per_page', 25)))->response()->getData(true));
    }

    #[OA\Get(
        path: '/api/v1/inventory/period-closings/{id}',
        operationId: 'showInventoryPeriodClosing',
        summary: 'Show an inventory period closing with its valuation lines',
        tags: ['Inventory Period Closing'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'The closing with one valuation line per item'),
            new OA\Response(response: 404, description: 'Not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Show an inventory period closing', tags: ['Inventory'])]
    public function show(string $id): JsonResponse
    {
        $closing = InventoryPeriodClosing::query()->with(['warehouse', 'lines.item'])->findOrFail($id);
        $this->authorize('view', $closing);

        return response()->json(['data' => new InventoryPeriodClosingResource($closing)]);
    }

    #[OA\Post(
        path: '/api/v1/inventory/period-closings',
        operationId: 'closeInventoryPeriod',
        summary: 'Close an inventory period',
        description: 'Freezes the valuation per item of one warehouse (or of every active warehouse) for a month that has ended. When the last active warehouse of the tenant is closed, the difference between the valuation and the ledger balance of the inventory accounts is posted as a closing journal dated at the period end, on the accounts of the tenant standard (Swiss KMU, Italian OIC or the count policy accounts). Afterwards movements and valuation changes dated inside the period are refused with 422.',
        tags: ['Inventory Period Closing'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['period'], properties: [
            new OA\Property(property: 'period', type: 'string', example: '2026-11'),
            new OA\Property(property: 'warehouse_id', type: 'string', format: 'uuid', nullable: true),
        ])),
        responses: [
            new OA\Response(response: 201, description: 'Closings made'),
            new OA\Response(response: 403, description: 'Missing inventory.period.close'),
            new OA\Response(response: 422, description: 'Period not ended, already closed, or the ledger period is closed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Close an inventory period', tags: ['Inventory'])]
    public function store(ClosePeriodRequest $request, InventoryPeriodClosingService $closings): JsonResponse
    {
        $userId = auth()->id() !== null ? (string) auth()->id() : null;
        $period = (string) $request->input('period');

        $made = $request->filled('warehouse_id')
            ? [$closings->close((string) $request->input('warehouse_id'), $period, $userId)]
            : $closings->closeAll($period, $userId);

        $resources = array_map(static fn (InventoryPeriodClosing $closing) => new InventoryPeriodClosingResource($closing->load('warehouse')), $made);

        return response()->json(['data' => $resources], $made === [] ? 200 : 201);
    }

    #[OA\Post(
        path: '/api/v1/inventory/period-closings/{id}/reopen',
        operationId: 'reopenInventoryPeriod',
        summary: 'Reopen a closed inventory period',
        description: 'Lifts the backdating block of the period. Needs inventory.period.reopen and a reason; only the latest closed period of the warehouse can be reopened. The reopening is recorded in the audit ledger; the ledger journal of the closing stays (the next closing posts only the difference).',
        tags: ['Inventory Period Closing'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(required: ['reason'], properties: [
            new OA\Property(property: 'reason', type: 'string', minLength: 5),
        ])),
        responses: [
            new OA\Response(response: 200, description: 'The reopened closing'),
            new OA\Response(response: 403, description: 'Missing inventory.period.reopen'),
            new OA\Response(response: 404, description: 'Not found'),
            new OA\Response(response: 422, description: 'Not closed, or a later period is still closed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Reopen an inventory period', tags: ['Inventory'])]
    public function reopen(string $id, ReopenPeriodRequest $request, InventoryPeriodClosingService $closings): JsonResponse
    {
        $closing = InventoryPeriodClosing::query()->findOrFail($id);
        $userId = auth()->id() !== null ? (string) auth()->id() : null;

        $reopened = $closings->reopen($closing, (string) $request->input('reason'), $userId);

        return response()->json(['data' => new InventoryPeriodClosingResource($reopened->load('warehouse'))]);
    }
}
