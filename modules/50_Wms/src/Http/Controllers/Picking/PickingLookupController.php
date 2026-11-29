<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Picking;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\Inventory\Models\ShippingCarrier;
use Modules\Inventory\Models\StockItemCategory;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Models\PickingWave;
use OpenApi\Attributes as OA;

/**
 * The carriers and product lines (stock item categories) the wave filters choose from, in one small call.
 */
final class PickingLookupController extends Controller
{
    use InteractsWithWms;

    #[OA\Get(path: '/api/v1/wms/picking/lookups', operationId: 'pickingLookups', description: 'Active shipping carriers and stock item categories (product lines) of the company, for the filters of the wave planner and the wave rules.', summary: 'Picking filter lookups', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Picking'], responses: [
        new OA\Response(response: 200, description: 'Carriers and categories'),
        new OA\Response(ref: '#/components/responses/WmsHubUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/WmsHubForbidden', response: 403),
    ])]
    public function index(): JsonResponse
    {
        $this->authorize('viewAny', PickingWave::class);
        $tenantId = $this->tenantId();

        return response()->json(['data' => [
            'carriers' => ShippingCarrier::query()->where('tenant_id', $tenantId)->where('is_active', true)->orderBy('name')->get(['id', 'code', 'name'])->map(static fn (ShippingCarrier $carrier): array => ['id' => (string) $carrier->id, 'code' => (string) $carrier->code, 'name' => (string) $carrier->name])->all(),
            'categories' => StockItemCategory::query()->where('tenant_id', $tenantId)->orderBy('name')->get(['id', 'code', 'name'])->map(static fn (StockItemCategory $category): array => ['id' => (string) $category->id, 'code' => (string) $category->code, 'name' => (string) $category->name])->all(),
        ]]);
    }
}
