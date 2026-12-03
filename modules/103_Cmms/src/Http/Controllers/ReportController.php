<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Cmms\Application\Queries\ReliabilityQuery;
use Modules\Cmms\Http\Controllers\Concerns\InteractsWithCmms;
use Modules\Cmms\Http\Requests\ReportRequest;
use Modules\Cmms\Models\CmmsWorkOrder;
use OpenApi\Attributes as OA;

/**
 * Reliability (MTBF, MTTR, availability), failure Pareto and maintenance cost reports.
 */
final class ReportController extends Controller
{
    use ApiResponse;
    use InteractsWithCmms;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/cmms/reports/dashboard', operationId: 'cmmsReportsDashboard', summary: 'Maintenance KPI dashboard', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'KPIs')])]
    public function dashboard(ReportRequest $request, ReliabilityQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', CmmsWorkOrder::class);
        [$from, $to] = $query->period($request->validated('from'), $request->validated('to'));

        return $this->successResponse($query->dashboard($from, $to, $request->validated('asset_id')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/cmms/reports/reliability', operationId: 'cmmsReportsReliability', summary: 'MTBF, MTTR and availability per asset, rolled up through the hierarchy', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Reliability per asset')])]
    public function reliability(ReportRequest $request, ReliabilityQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', CmmsWorkOrder::class);
        [$from, $to] = $query->period($request->validated('from'), $request->validated('to'));

        return $this->successResponse($query->byAsset($from, $to, $request->validated('asset_id'), $request->validated('asset_level')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/cmms/reports/pareto', operationId: 'cmmsReportsPareto', summary: 'Failure Pareto by asset or by cause', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Pareto')])]
    public function pareto(ReportRequest $request, ReliabilityQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', CmmsWorkOrder::class);
        [$from, $to] = $query->period($request->validated('from'), $request->validated('to'));

        return $this->successResponse($query->pareto($from, $to, (string) ($request->validated('by') ?? 'asset'), $request->validated('asset_id')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/cmms/reports/costs', operationId: 'cmmsReportsCosts', summary: 'Maintenance costs by asset and by month', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Costs')])]
    public function costs(ReportRequest $request, ReliabilityQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', CmmsWorkOrder::class);
        [$from, $to] = $query->period($request->validated('from'), $request->validated('to'));

        return $this->successResponse($query->costs($from, $to), $this->message('loaded'));
    }
}
