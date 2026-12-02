<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\PeriodRequest;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Services\ReliabilityKpiService;
use OpenApi\Attributes as OA;

/**
 * Quality and reliability indicators.
 */
final class KpiController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/kpis/qms', operationId: 'qmcKpisQms', summary: 'Quality KPIs: FPY, pass and fail rates, open NCR by severity, overdue CAPA and 8D, COPQ, instruments', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'QMS KPIs')])]
    public function qms(PeriodRequest $request, ReliabilityKpiService $service): JsonResponse
    {
        Gate::authorize('viewAny', Inspection::class);
        $period = $request->validated();

        return $this->successResponse($service->qms($period['from'] ?? null, $period['to'] ?? null), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/qmc/kpis/cmms', operationId: 'qmcKpisCmms', summary: 'Maintenance KPIs: MTBF, MTTR, availability, PM compliance, breakdowns, downtime, cost', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'CMMS KPIs')])]
    public function cmms(PeriodRequest $request, ReliabilityKpiService $service): JsonResponse
    {
        Gate::authorize('viewAny', Inspection::class);
        $period = $request->validated();

        return $this->successResponse($service->cmms($period['from'] ?? null, $period['to'] ?? null), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/qmc/kpis/overview', operationId: 'qmcKpisOverview', summary: 'QMS and CMMS KPIs with the alerts that need attention', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Overview')])]
    public function overview(PeriodRequest $request, ReliabilityKpiService $service): JsonResponse
    {
        Gate::authorize('viewAny', Inspection::class);
        $period = $request->validated();

        return $this->successResponse($service->overview($period['from'] ?? null, $period['to'] ?? null), $this->message('loaded'));
    }
}
