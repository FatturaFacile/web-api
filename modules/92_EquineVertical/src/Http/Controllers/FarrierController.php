<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Commands\LogFarrierShoeingSessionCommand;
use Modules\EquineVertical\Application\Handlers\FarrierHandler;
use Modules\EquineVertical\Application\Queries\ClinicalQueries;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Http\Requests\FarrierLogRequest;
use Modules\EquineVertical\Http\Resources\FarrierLogResource;
use Modules\EquineVertical\Models\FarrierLog;
use OpenApi\Attributes as OA;

/**
 * Farrier schedule (5 / 6 week cycle) and the logging of shoeing sessions.
 */
final class FarrierController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/equine/farrier/schedule', operationId: 'equineFarrierSchedule', summary: 'Next farrier date of every horse', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Schedule')])]
    public function schedule(ClinicalQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', FarrierLog::class);

        return $this->successResponse($queries->farrierSchedule(), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/equine/farrier-logs', operationId: 'equineFarrierLogsStore', summary: 'Log a farrier session: next cycle date and unbilled expense', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Farrier session')])]
    public function store(FarrierLogRequest $request, FarrierHandler $handler): JsonResponse
    {
        Gate::authorize('create', FarrierLog::class);
        $data = $request->validated();
        $log = $handler->log(new LogFarrierShoeingSessionCommand(
            $data['dossier_id'],
            $data['performed_on'],
            $data['service_type'],
            isset($data['interval_weeks']) ? (int) $data['interval_weeks'] : null,
            $data['farrier_name'] ?? null,
            $data['notes'] ?? null,
            (float) ($data['fee_net'] ?? 0),
            isset($data['vat_rate']) ? (float) $data['vat_rate'] : null,
        ));

        return $this->createdResponse(new FarrierLogResource($log), $this->message('farrier_logged'));
    }
}
