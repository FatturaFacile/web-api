<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\Cmms\Application\Services\CmmsDictionary;
use Modules\Cmms\Application\Services\MeterService;
use Modules\Cmms\Http\Controllers\Concerns\InteractsWithCmms;
use Modules\Cmms\Http\Requests\TelemetryBatchRequest;
use Modules\Cmms\Http\Requests\TelemetryReadingRequest;
use Modules\Cmms\Http\Resources\MeterReadingResource;
use Modules\Cmms\Models\CmmsMeterReading;
use OpenApi\Attributes as OA;

/**
 * Ingestion of the meter readings sent by IoT gateways and MES systems (authenticated with an API token of a user that may write in the module).
 */
final class TelemetryController extends Controller
{
    use ApiResponse;
    use InteractsWithCmms;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/cmms/telemetry/readings', operationId: 'cmmsTelemetryIngest', summary: 'Receive one meter reading from an IoT gateway or a MES', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 201, description: 'Reading')])]
    public function ingest(TelemetryReadingRequest $request, MeterService $meters): JsonResponse
    {
        Gate::authorize('create', CmmsMeterReading::class);

        return $this->createdResponse(new MeterReadingResource($meters->ingest($request->validated(), $this->userId())), $this->message('reading_saved'));
    }

    #[OA\Post(path: '/api/v1/cmms/telemetry/readings/batch', operationId: 'cmmsTelemetryBatch', summary: 'Receive a batch of meter readings; every message is accepted or rejected on its own', security: self::SECURITY, tags: ['CMMS'], responses: [new OA\Response(response: 200, description: 'Result per message')])]
    public function batch(TelemetryBatchRequest $request, MeterService $meters, CmmsDictionary $dictionary): JsonResponse
    {
        Gate::authorize('create', CmmsMeterReading::class);
        $result = $meters->ingestBatch($request->validated('readings'), $this->userId(), $dictionary, $request->user()->locale ?? app()->getLocale());

        return $this->successResponse($result, $this->message('batch_processed'));
    }
}
