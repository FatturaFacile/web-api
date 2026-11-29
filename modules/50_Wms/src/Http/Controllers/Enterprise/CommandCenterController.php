<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Enterprise;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\Inventory\Models\Warehouse;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Services\EnterpriseOverviewService;
use Modules\Wms\Enterprise\Services\WarehouseMapService;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest;
use OpenApi\Attributes as OA;

/**
 * The WMS command center: overview KPIs and the 2D/3D warehouse map with its heatmap lenses.
 */
final class CommandCenterController extends Controller
{
    use InteractsWithWms;

    public function __construct(
        private readonly EnterpriseOverviewService $overview,
        private readonly WarehouseMapService $map,
    ) {}

    #[OA\Get(path: '/api/v1/wms/enterprise/overview', operationId: 'overviewWmsEnterprise', description: 'Space utilisation, load units by state, open internal tasks, shipments by state, carrier cut-off countdowns and the dispatch trend. Filters: warehouse_id, days.', summary: 'WMS command center overview', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], responses: [
        new OA\Response(response: 200, description: 'Overview'),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function overview(EnterpriseFilterRequest $request): JsonResponse
    {
        $this->authorize('viewAny', WmsLoadUnit::class);
        $filters = $request->validated();

        return response()->json(['data' => $this->overview->summary($this->tenantId(), $filters['warehouse_id'] ?? null, (int) ($filters['days'] ?? 7))]);
    }

    #[OA\Get(path: '/api/v1/wms/warehouses/{id}/map', operationId: 'mapWmsWarehouse', description: 'Zones, aisles, racks, levels and bins with 3D coordinates and a colour bucket of the chosen lens (metric: occupancy, abc, temperature, blocked).', summary: 'Warehouse map and heatmap', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId'), new OA\Parameter(name: 'metric', in: 'query', schema: new OA\Schema(type: 'string', enum: ['occupancy', 'abc', 'temperature', 'blocked']))], responses: [
        new OA\Response(response: 200, description: 'Map'),
        new OA\Response(ref: '#/components/responses/WmsHubNotFound', response: 404),
    ])]
    public function map(EnterpriseFilterRequest $request, string $id): JsonResponse
    {
        $this->authorize('viewAny', WmsLoadUnit::class);
        $warehouse = Warehouse::query()->findOrFail($id);

        return response()->json(['data' => $this->map->map($warehouse, (string) ($request->validated('metric') ?? 'occupancy'))]);
    }
}
