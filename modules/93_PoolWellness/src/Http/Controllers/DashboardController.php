<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Queries\BillingQueries;
use Modules\PoolWellness\Application\Queries\DashboardQueries;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\ServiceVisitConsumable;
use OpenApi\Attributes as OA;

/**
 * KPIs of the dashboard and the billable lines staged by the visits.
 */
final class DashboardController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/dashboard', operationId: 'poolWellnessDashboard', summary: 'Active contracts, pending openings and winterizations, non-compliant pools and weekly route progress', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(DashboardQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', Installation::class);

        return $this->successResponse($queries->summary(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/billing/pending-lines', operationId: 'poolWellnessBillingPendingLines', summary: 'Consumables outside the contracts waiting for the periodic invoice (FatturaPA or QR-Bill)', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Pending lines')])]
    public function pendingLines(BillingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', ServiceVisitConsumable::class);

        return $this->successResponse($queries->pendingLines(), $this->message('loaded'));
    }
}
