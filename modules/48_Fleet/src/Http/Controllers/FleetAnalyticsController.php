<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\Fleet\Application\Handlers\GetFleetCostPerKmAnalyticsHandler;
use Modules\Fleet\Application\Handlers\GetUpcomingVehicleDeadlinesAndLeaseCapsHandler;
use Modules\Fleet\Application\Queries\GetFleetCostPerKmAnalyticsQuery;
use Modules\Fleet\Application\Queries\GetUpcomingVehicleDeadlinesAndLeaseCapsQuery;
use Modules\Fleet\Http\Controllers\Concerns\InteractsWithFleet;
use Modules\Fleet\Models\FleetVehicle;
use OpenApi\Attributes as OA;

/**
 * Read models of the fleet: cost per km and total cost of ownership, upcoming deadlines and lease mileage caps.
 */
final class FleetAnalyticsController extends Controller
{
    use InteractsWithFleet;

    #[OA\Get(path: '/api/v1/fleet/analytics/cost-per-km', operationId: 'showFleetCostPerKm', description: 'Total cost of ownership, cost per km, fuel efficiency (l or kWh per 100 km) and the lease mileage projection of each vehicle for a period (the last twelve months by default). Filters: from, to, vehicle_id.', summary: 'Fleet cost per km analytics', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Analytics', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function costPerKm(Request $request, GetFleetCostPerKmAnalyticsHandler $handler): JsonResponse
    {
        $this->authorize('viewAny', FleetVehicle::class);
        $filters = $request->validate(['from' => ['nullable', 'date_format:Y-m-d'], 'to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:from'], 'vehicle_id' => ['nullable', 'uuid']]);

        return response()->json(['data' => $handler->handle(new GetFleetCostPerKmAnalyticsQuery($this->tenantId(), $filters['from'] ?? null, $filters['to'] ?? null, $filters['vehicle_id'] ?? null))]);
    }

    #[OA\Get(path: '/api/v1/fleet/compliance/upcoming', operationId: 'showFleetUpcomingCompliance', description: 'The open deadlines that expire within 60, 30 and 7 days or are overdue, with the counts of each bucket, and the vehicles that approach or exceed their lease mileage cap. Filter: vehicle_id.', summary: 'Upcoming deadlines and lease caps', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Deadlines and lease caps', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
    ])]
    public function upcoming(Request $request, GetUpcomingVehicleDeadlinesAndLeaseCapsHandler $handler): JsonResponse
    {
        $this->authorize('viewAny', FleetVehicle::class);
        $filters = $request->validate(['vehicle_id' => ['nullable', 'uuid']]);

        return response()->json(['data' => $handler->handle(new GetUpcomingVehicleDeadlinesAndLeaseCapsQuery($this->tenantId(), $filters['vehicle_id'] ?? null))]);
    }
}
