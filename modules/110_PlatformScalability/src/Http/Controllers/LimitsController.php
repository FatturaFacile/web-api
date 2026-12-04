<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\RateLimiter;
use Modules\PlatformScalability\Services\CachedAggregates;
use Modules\PlatformScalability\Services\ScaleLimits;
use Modules\PlatformScalability\Services\TaskTracker;
use Modules\PlatformScalability\Support\TaskStatus;
use OpenApi\Attributes as OA;

/**
 * The limits of the plan of the tenant with the current usage, and the cached dashboard aggregations.
 */
final class LimitsController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/platform/limits', operationId: 'platformLimits', summary: 'Plan limits of the tenant (API rate, concurrent heavy jobs, batch and payload ceilings) and the current usage', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'Limits and usage')])]
    public function limits(TenantContext $tenants, ScaleLimits $limits, TaskTracker $tracker): JsonResponse
    {
        $tenantId = (string) $tenants->getTenantId();
        $plan = $limits->forTenant($tenantId);

        return $this->successResponse([
            'limits' => $plan,
            'usage' => [
                'running_tasks' => $tracker->countFor($tenantId, [TaskStatus::Processing->value]),
                'queued_tasks' => $tracker->countFor($tenantId, [TaskStatus::Pending->value]),
                'api_requests_remaining' => RateLimiter::remaining('scale:t:'.$tenantId, $plan['api_requests_per_minute']),
            ],
        ], (string) __('scalability.messages.limits_loaded'));
    }

    #[OA\Get(path: '/api/v1/platform/dashboard-kpis', operationId: 'platformDashboardKpis', summary: 'Tenant aggregations served from the tenant scoped cache', security: self::SECURITY, tags: ['Platform'], responses: [new OA\Response(response: 200, description: 'KPIs')])]
    public function kpis(TenantContext $tenants, CachedAggregates $aggregates): JsonResponse
    {
        return $this->successResponse($aggregates->dashboardKpis((string) $tenants->getTenantId()), (string) __('scalability.messages.kpis_loaded'));
    }
}
