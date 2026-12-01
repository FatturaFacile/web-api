<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Carbon\CarbonImmutable;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Modules\Inventory\Http\Requests\OverrideLogIndexRequest;
use Modules\Inventory\Http\Requests\RunQuarantineCheckRequest;
use Modules\Inventory\Http\Requests\ShelfLifeDashboardRequest;
use Modules\Inventory\Http\Resources\AllocationOverrideLogResource;
use Modules\Inventory\Models\AllocationOverrideLog;
use Modules\Inventory\Services\ExpiredLotQuarantineService;
use Modules\Inventory\Services\ShelfLifeDashboardService;
use OpenApi\Attributes as OA;

#[OA\Tag(name: 'Inventory Shelf Life', description: 'Shelf-life dashboard, FEFO override audit trail and the expired-lot quarantine sweep (Mod 054)')]
final class ShelfLifeController extends Controller
{
    #[OA\Get(
        path: '/api/v1/inventory/shelf-life/dashboard',
        summary: 'Shelf-life dashboard',
        description: 'KPIs per traffic-light class (green above 90 days, yellow 30 to 90, red under 30, black expired) with lots, quantity and stock value, the value held in quarantine / scrap areas, and a paginated matrix of lots in bins.',
        tags: ['Inventory Shelf Life'],
        parameters: [
            new OA\Parameter(name: 'traffic_light', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['green', 'yellow', 'red', 'black'])),
            new OA\Parameter(name: 'warehouse_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'stock_item_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['released', 'quarantine', 'blocked', 'expired', 'recalled'])),
            new OA\Parameter(name: 'search', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 1)),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 25)),
        ],
        responses: [
            new OA\Response(response: 200, description: 'KPIs and the lot matrix', content: new OA\JsonContent(properties: [
                new OA\Property(property: 'kpis', type: 'object'),
                new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object')),
                new OA\Property(property: 'meta', type: 'object'),
            ])),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 422, description: 'Invalid filter'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Shelf-life dashboard', tags: ['Inventory'])]
    public function dashboard(ShelfLifeDashboardRequest $request, ShelfLifeDashboardService $dashboard): JsonResponse
    {
        $result = $dashboard->dashboard($request->safe()->except(['page', 'per_page']), (int) $request->query('per_page', 25));
        $page = $result['rows'];

        return response()->json([
            'kpis' => $result['kpis'],
            'data' => $page->items(),
            'meta' => [
                'current_page' => $page->currentPage(),
                'last_page' => $page->lastPage(),
                'per_page' => $page->perPage(),
                'total' => $page->total(),
            ],
        ]);
    }

    #[OA\Get(
        path: '/api/v1/inventory/shelf-life/override-logs',
        summary: 'FEFO / shelf-life override audit log',
        description: 'Immutable record of every manual exception to the FEFO sequence or to a customer\'s minimum residual shelf life: the lot picked against the lot recommended, the residual percentage against the required one, the reason, and who requested and authorized it.',
        tags: ['Inventory Shelf Life'],
        parameters: [
            new OA\Parameter(name: 'from', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'date')),
            new OA\Parameter(name: 'to', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'date')),
            new OA\Parameter(name: 'stock_item_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'override_reason_code', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['customer_agreement', 'damaged_packaging', 'accessibility', 'sample_request', 'manager_exception'])),
            new OA\Parameter(name: 'violation_type', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['shelf_life', 'fefo_sequence'])),
            new OA\Parameter(name: 'authorized_by_user_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'sales_order_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'pick_list_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 1)),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 25)),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Paginated override log', content: new OA\JsonContent(properties: [
                new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object')),
                new OA\Property(property: 'meta', type: 'object'),
            ])),
            new OA\Response(response: 401, description: 'Unauthenticated'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'FEFO override audit log', tags: ['Inventory'])]
    public function overrideLogs(OverrideLogIndexRequest $request): JsonResponse
    {
        $query = AllocationOverrideLog::query()
            ->with(['item', 'selectedLot', 'recommendedLot', 'pickList', 'requestedBy', 'authorizedBy'])
            ->orderByDesc('authorized_at')
            ->orderByDesc('id');

        foreach (['stock_item_id', 'override_reason_code', 'violation_type', 'authorized_by_user_id', 'sales_order_id', 'pick_list_id'] as $filter) {
            if ($request->filled($filter)) {
                $query->where($filter, $request->input($filter));
            }
        }

        if ($request->filled('from')) {
            $query->where('authorized_at', '>=', CarbonImmutable::parse((string) $request->input('from'))->startOfDay());
        }

        if ($request->filled('to')) {
            $query->where('authorized_at', '<=', CarbonImmutable::parse((string) $request->input('to'))->endOfDay());
        }

        $page = $query->paginate((int) $request->query('per_page', 25));

        return response()->json([
            'data' => AllocationOverrideLogResource::collection($page->getCollection())->resolve(),
            'meta' => [
                'current_page' => $page->currentPage(),
                'last_page' => $page->lastPage(),
                'per_page' => $page->perPage(),
                'total' => $page->total(),
            ],
        ]);
    }

    #[OA\Post(
        path: '/api/v1/inventory/shelf-life/run-quarantine-check',
        summary: 'Run the expired-lot quarantine sweep',
        description: 'Manual trigger of the nightly sweep for the active tenant: releases the unpicked holds on expired lots, moves their stock to the scrap area and marks the lots expired. Restricted to warehouse managers.',
        tags: ['Inventory Shelf Life'],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [
            new OA\Property(property: 'as_of_date', type: 'string', format: 'date', description: 'Treat this day as today; defaults to today'),
        ])),
        responses: [
            new OA\Response(response: 200, description: 'Sweep summary', content: new OA\JsonContent(properties: [
                new OA\Property(property: 'lots', type: 'integer'),
                new OA\Property(property: 'quantity_moved', type: 'string'),
                new OA\Property(property: 'reservations_released', type: 'integer'),
                new OA\Property(property: 'pick_lines_released', type: 'integer'),
            ])),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 403, description: 'Forbidden'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Run the expired-lot quarantine sweep', tags: ['Inventory'])]
    public function runQuarantineCheck(RunQuarantineCheckRequest $request, ExpiredLotQuarantineService $quarantine): JsonResponse
    {
        $asOf = $request->filled('as_of_date') ? CarbonImmutable::parse((string) $request->input('as_of_date')) : CarbonImmutable::today();

        return response()->json($quarantine->sweepCurrentTenant($asOf));
    }
}
