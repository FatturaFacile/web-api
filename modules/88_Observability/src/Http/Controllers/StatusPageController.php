<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Observability\Http\Requests\NoInputRequest;
use Modules\Observability\Http\Resources\PayloadResource;
use Modules\Observability\Status\StatusPageService;
use OpenApi\Attributes as OA;

/**
 * Public status page: no authentication, rate limited, cached for a minute. It never exposes tenant data or internal metric names.
 */
final class StatusPageController extends Controller
{
    use ApiResponse;

    #[OA\Get(path: '/api/v1/public/status', operationId: 'observabilityPublicStatus', summary: 'Public platform status: components, 90-day uptime, SLO standing, published incidents and scheduled maintenance', tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Status page')])]
    public function show(NoInputRequest $request, StatusPageService $status): JsonResponse
    {
        return $this->successResponse(new PayloadResource($status->summary()), __('observability.messages.loaded'))
            ->header('Cache-Control', 'public, max-age=30');
    }
}
