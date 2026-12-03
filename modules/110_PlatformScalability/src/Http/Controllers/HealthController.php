<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\PlatformScalability\Services\HealthProbe;
use OpenApi\Attributes as OA;

/**
 * Liveness and readiness probes for the load balancer: `/api/health` only proves the process answers, `/api/readiness` also proves the database, the
 * cache, the queue connection and the shared storage disk. Both are unauthenticated and rate limited per address.
 */
final class HealthController extends Controller
{
    #[OA\Get(path: '/api/health', operationId: 'platformHealth', summary: 'Liveness probe', tags: ['System'], responses: [new OA\Response(response: 200, description: 'The process is alive')])]
    public function health(): JsonResponse
    {
        return response()->json(['status' => 'ok', 'time' => now()->toIso8601String()]);
    }

    #[OA\Get(path: '/api/readiness', operationId: 'platformReadiness', summary: 'Readiness probe: database, cache, queue and storage', tags: ['System'], responses: [new OA\Response(response: 200, description: 'Every check passed'), new OA\Response(response: 503, description: 'At least one check failed')])]
    public function readiness(HealthProbe $probe): JsonResponse
    {
        $report = $probe->readiness();

        return response()->json($report, $report['status'] === 'ok' ? 200 : 503, ['Cache-Control' => 'no-store']);
    }
}
