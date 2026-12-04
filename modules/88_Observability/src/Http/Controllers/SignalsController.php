<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\Observability\Application\Commands\UpdateSloObjectiveCommand;
use Modules\Observability\Application\Commands\UpdateSloObjectiveHandler;
use Modules\Observability\Application\Queries\GoldenSignalsHandler;
use Modules\Observability\Application\Queries\TraceExplorerHandler;
use Modules\Observability\Domain\Enums\StatusComponent;
use Modules\Observability\Http\Requests\GoldenSignalsRequest;
use Modules\Observability\Http\Requests\NoInputRequest;
use Modules\Observability\Http\Requests\TraceExplorerRequest;
use Modules\Observability\Http\Requests\UpdateSloObjectiveRequest;
use Modules\Observability\Http\Resources\PayloadResource;
use Modules\Observability\Slo\SloCalculator;
use OpenApi\Attributes as OA;

/**
 * Golden signals dashboard, trace and log explorer and the SLO report of the platform administrators.
 */
final class SignalsController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['bearerAuth' => []]];

    #[OA\Get(path: '/api/v1/admin/observability/golden-signals', operationId: 'observabilityGoldenSignals', summary: 'Latency, traffic, errors and saturation of a window with a time series', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Golden signals')])]
    public function goldenSignals(GoldenSignalsRequest $request, GoldenSignalsHandler $handler): JsonResponse
    {
        return $this->successResponse(new PayloadResource($handler->handle($request->windowMinutes(), $request->points())), __('observability.messages.loaded'));
    }

    #[OA\Get(path: '/api/v1/admin/observability/explorer', operationId: 'observabilityExplorer', summary: 'Searches sampled requests, slow queries and structured logs by correlation id, trace id, tenant, status and time frame', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Requests, queries and log lines')])]
    public function explorer(TraceExplorerRequest $request, TraceExplorerHandler $handler): JsonResponse
    {
        return $this->successResponse(new PayloadResource($handler->handle($request->toQuery())), __('observability.messages.loaded'));
    }

    #[OA\Get(path: '/api/v1/admin/observability/slo', operationId: 'observabilitySloReport', summary: 'SLI, SLO and the error budget of every core component', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'SLO report')])]
    public function slo(NoInputRequest $request, SloCalculator $calculator): JsonResponse
    {
        return $this->successResponse(PayloadResource::collection($calculator->report()), __('observability.messages.loaded'));
    }

    #[OA\Put(path: '/api/v1/admin/observability/slo/{component}', operationId: 'observabilitySloUpdate', summary: 'Sets the objectives of a component', security: self::SECURITY, tags: ['Observability'], responses: [new OA\Response(response: 200, description: 'Updated'), new OA\Response(response: 404, description: 'Unknown component')])]
    public function updateSlo(string $component, UpdateSloObjectiveRequest $request, UpdateSloObjectiveHandler $handler, SloCalculator $calculator): JsonResponse
    {
        $enum = StatusComponent::tryFrom($component);

        if ($enum === null) {
            return $this->problemDetailsResponse(__('observability.errors.not_found_title'), __('observability.errors.unknown_component'), 404);
        }

        $handler->handle(new UpdateSloObjectiveCommand($component, $request->validated()));

        return $this->successResponse(new PayloadResource($calculator->forComponent($enum)), __('observability.messages.saved'));
    }
}
