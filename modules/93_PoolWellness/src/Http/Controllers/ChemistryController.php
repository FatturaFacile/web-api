<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PoolWellness\Application\Actions\EvaluatePoolWaterChemistryAndCalculateDosingAction;
use Modules\PoolWellness\Application\Commands\EvaluateWaterChemistryCommand;
use Modules\PoolWellness\Application\Handlers\ChemistryHandler;
use Modules\PoolWellness\Application\Queries\ChemistryQueries;
use Modules\PoolWellness\Http\Controllers\Concerns\InteractsWithPool;
use Modules\PoolWellness\Http\Requests\EvaluateWaterRequest;
use Modules\PoolWellness\Http\Requests\IngestPhotometerRequest;
use Modules\PoolWellness\Http\Requests\LogWaterRequest;
use Modules\PoolWellness\Http\Resources\ChemistryLogResource;
use Modules\PoolWellness\Models\WaterChemistryLog;
use OpenApi\Attributes as OA;

/**
 * Water chemistry: the stateless Langelier / compliance / dosing calculator, the logs and the photometer and controller ingestion.
 */
final class ChemistryController extends Controller
{
    use ApiResponse;
    use InteractsWithPool;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/chemistry/evaluate', operationId: 'poolWellnessChemistryEvaluate', summary: 'Langelier index, normative evaluation, corrective actions and exact dosing on the pool volume', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Evaluation')])]
    public function evaluate(EvaluateWaterRequest $request, EvaluatePoolWaterChemistryAndCalculateDosingAction $action): JsonResponse
    {
        Gate::authorize('viewAny', WaterChemistryLog::class);
        $data = $request->validated();

        return $this->successResponse($action->execute(new EvaluateWaterChemistryCommand(
            $data['installation_id'] ?? null,
            isset($data['volume_cubic_meters']) ? (float) $data['volume_cubic_meters'] : null,
            $data['standard_profile'] ?? null,
            $data['disinfection_system'] ?? null,
            (array) $data['readings'],
            array_values((array) ($data['treatments'] ?? [])),
        )), $this->message('evaluated'));
    }

    #[OA\Get(path: '/api/v1/verticals/pool-wellness/chemistry/logs', operationId: 'poolWellnessChemistryLogsIndex', summary: 'Water chemistry logs', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 200, description: 'Logs')])]
    public function index(ChemistryQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', WaterChemistryLog::class);
        $page = $queries->search($this->filters(), $this->perPage());
        $operators = $queries->operators($page->items());
        $rows = array_map(static fn (WaterChemistryLog $log): array => (new ChemistryLogResource($log, false, $log->operator_id === null ? null : ($operators[$log->operator_id] ?? null)))->resolve(), $page->items());

        return $this->listed($rows, $this->pageMeta($page));
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/chemistry/logs', operationId: 'poolWellnessChemistryLogsStore', summary: 'Evaluate and log a water sample', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 201, description: 'Log')])]
    public function store(LogWaterRequest $request, ChemistryHandler $handler, ChemistryQueries $queries): JsonResponse
    {
        Gate::authorize('create', WaterChemistryLog::class);
        $log = $handler->log($request->validated(), $this->userId());

        return $this->createdResponse((new ChemistryLogResource($log, true, $queries->operatorName($log->operator_id)))->resolve(), $this->message('log_saved'));
    }

    #[OA\Post(path: '/api/v1/verticals/pool-wellness/chemistry/ingest', operationId: 'poolWellnessChemistryIngest', summary: 'Ingest a PoolLab, Lovibond or controller payload as a water log', security: self::SECURITY, tags: ['Pool Wellness'], responses: [new OA\Response(response: 201, description: 'Log')])]
    public function ingest(IngestPhotometerRequest $request, ChemistryHandler $handler, ChemistryQueries $queries): JsonResponse
    {
        Gate::authorize('create', WaterChemistryLog::class);
        $log = $handler->ingest($request->validated(), $this->userId());

        return $this->createdResponse((new ChemistryLogResource($log, true, $queries->operatorName($log->operator_id)))->resolve(), $this->message('payload_ingested'));
    }
}
