<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialIot\Application\Services\StopEventService;
use Modules\IndustrialIot\Http\Controllers\Concerns\InteractsWithIot;
use Modules\IndustrialIot\Http\Requests\StopReasonRequest;
use Modules\IndustrialIot\Http\Resources\StopEventResource;
use Modules\IndustrialIot\Models\MachineStopEvent;
use OpenApi\Attributes as OA;

/**
 * Stop events and the operator reason of a stop.
 */
final class StopEventController extends Controller
{
    use ApiResponse;
    use InteractsWithIot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/iot/stop-events', operationId: 'iotStopEventsIndex', summary: 'Machine stop events (open, awaiting a reason, by gateway and period)', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Stop events')])]
    public function index(Request $request, StopEventService $service): JsonResponse
    {
        Gate::authorize('viewAny', MachineStopEvent::class);

        return $this->paged($service->paginate($request->only(['open', 'requires_reason', 'gateway_id', 'from', 'to']), $this->perPage()), StopEventResource::class);
    }

    #[OA\Patch(path: '/api/v1/iot/stop-events/{stopEvent}/reason', operationId: 'iotStopEventsReason', summary: 'Assign the operator reason code to a stop', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Stop event')])]
    public function reason(string $stopEvent, StopReasonRequest $request, StopEventService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($stopEvent));
        $notes = $request->validated('operator_notes');

        return $this->successResponse(
            new StopEventResource($service->assignReason($stopEvent, (string) $request->validated('operator_reason_code'), is_string($notes) ? $notes : null)),
            $this->message('stop_reason_saved'),
        );
    }
}
