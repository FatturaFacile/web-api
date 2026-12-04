<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Modules\Inventory\Http\Requests\ListPeriodClosingsRequest;
use Modules\Inventory\Http\Resources\SalesOrderAutoReservationResource;
use Modules\Inventory\Models\SalesOrderAutoReservation;
use OpenApi\Attributes as OA;

final class SalesOrderAutoReservationController extends Controller
{
    #[OA\Get(
        path: '/api/v1/inventory/sales-order-auto-reservations',
        operationId: 'listSalesOrderAutoReservations',
        summary: 'List the automatic reservations of approved sales orders',
        description: 'What the reservation made when a sales order was approved did: the status (reserved, partial, none, not_required, no_warehouse, skipped, failed) and, per order line and component, what was open, reserved and short. Use status=partial or none to find the orders waiting for stock.',
        tags: ['Inventory Outbound'],
        parameters: [
            new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'warehouse_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 25)),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Paginated automatic reservations, latest first'),
            new OA\Response(response: 403, description: 'Not a member of the tenant'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'List automatic sales order reservations', tags: ['Inventory'])]
    public function index(ListPeriodClosingsRequest $request): JsonResponse
    {
        $query = SalesOrderAutoReservation::query()->orderByDesc('processed_at')->orderByDesc('created_at');

        foreach (['status', 'warehouse_id'] as $filter) {
            if ($request->filled($filter)) {
                $query->where($filter, $request->query($filter));
            }
        }

        return response()->json(SalesOrderAutoReservationResource::collection($query->paginate((int) $request->query('per_page', 25)))->response()->getData(true));
    }
}
