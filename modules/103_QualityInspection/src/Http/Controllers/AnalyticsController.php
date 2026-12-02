<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityInspection\Application\Queries\GetCopqAnalyticsQuery;
use Modules\QualityInspection\Application\Queries\GetSpcControlChartQuery;
use Modules\QualityInspection\Http\Requests\CopqAnalyticsRequest;
use Modules\QualityInspection\Http\Requests\SpcChartRequest;
use Modules\QualityInspection\Models\QiNcr;
use Modules\QualityInspection\Services\CopqService;
use Modules\QualityInspection\Services\SpcService;
use OpenApi\Attributes as OA;

/**
 * Statistical process control (X-bar / R, Cp, Cpk) and cost of poor quality analytics.
 */
final class AnalyticsController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/quality/spc-charts', operationId: 'qiSpcChart', summary: 'X-bar / R control chart, specification limits, Cp and Cpk of a quantitative parameter', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Control chart')])]
    public function spc(SpcChartRequest $request, SpcService $service): JsonResponse
    {
        Gate::authorize('viewAny', QiNcr::class);
        $data = $request->validated();

        return $this->successResponse($service->chart(new GetSpcControlChartQuery(
            parameterId: (string) $data['parameter_id'],
            productId: $data['product_id'] ?? null,
            from: $data['from'] ?? null,
            to: $data['to'] ?? null,
            limit: (int) ($data['limit'] ?? 100),
        )), 'qi.loaded');
    }

    #[OA\Get(path: '/api/v1/quality/copq-analytics', operationId: 'qiCopqAnalytics', summary: 'Cost of poor quality by period, severity, source, disposition, product and supplier, with the quality KPIs', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'COPQ analytics')])]
    public function copq(CopqAnalyticsRequest $request, CopqService $service): JsonResponse
    {
        Gate::authorize('viewAny', QiNcr::class);
        $data = $request->validated();

        return $this->successResponse($service->analytics(new GetCopqAnalyticsQuery(
            from: $data['from'] ?? null,
            to: $data['to'] ?? null,
            productId: $data['product_id'] ?? null,
            supplierId: $data['supplier_id'] ?? null,
        )), 'qi.loaded');
    }
}
