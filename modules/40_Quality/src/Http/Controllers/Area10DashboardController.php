<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\Quality\Http\Controllers\Concerns\InteractsWithQuality;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Services\Area10DashboardService;
use OpenApi\Attributes as OA;

/**
 * Area 10 executive dashboard: quality and maintenance indicators with the alert lists.
 */
final class Area10DashboardController extends Controller
{
    use InteractsWithQuality;

    public function __construct(private readonly Area10DashboardService $dashboard) {}

    #[OA\Get(path: '/api/v1/quality/area10/dashboard', operationId: 'showQmsArea10Dashboard', description: 'First pass yield, open non-conformities by severity, cost of poor quality per currency, on-time CAPA closure and overdue calibrations, with preventive maintenance compliance, MTTR, MTBF, open breakdown work orders, maintenance cost and the overdue and upcoming lists.', summary: 'Quality and maintenance dashboard', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Quality'], responses: [
        new OA\Response(response: 200, description: 'Dashboard'),
        new OA\Response(ref: '#/components/responses/QualityUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/QualityForbidden', response: 403),
    ])]
    public function show(): JsonResponse
    {
        $this->authorize('viewAny', QmsNonconformity::class);

        return response()->json(['data' => $this->dashboard->summary($this->tenantId())]);
    }
}
