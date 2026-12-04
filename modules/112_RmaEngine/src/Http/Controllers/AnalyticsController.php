<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\RmaEngine\Application\Queries\GetReturnRateAnalyticsByProductAndVendorQuery;
use Modules\RmaEngine\Http\Controllers\Concerns\InteractsWithRma;
use Modules\RmaEngine\Models\RmaAuthorization;
use OpenApi\Attributes as OA;

/**
 * Return rate analytics by product, category, vendor and return reason.
 */
final class AnalyticsController extends Controller
{
    use InteractsWithRma;

    #[OA\Get(path: '/api/v1/rma-engine/analytics/return-rates', operationId: 'rmaEngineReturnRates', summary: 'Return rates by product, category, vendor and reason (filters: from, to, legal_entity_id, channel, supplier_id, product_id)', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['RmaEngine'], responses: [new OA\Response(response: 200, description: 'Analytics')])]
    public function returnRates(Request $request, GetReturnRateAnalyticsByProductAndVendorQuery $query): JsonResponse
    {
        $this->authorize('viewAny', RmaAuthorization::class);

        return $this->successResponse($query->handle($this->tenantId(), $request->query()));
    }
}
