<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialIot\Application\Actions\IngestMachineTelemetryAndAutoDeclareProgressAction;
use Modules\IndustrialIot\Application\Data\TelemetrySampleData;
use Modules\IndustrialIot\Application\Services\GatewayService;
use Modules\IndustrialIot\Http\Controllers\Concerns\InteractsWithIot;
use Modules\IndustrialIot\Http\Requests\IngestTelemetryRequest;
use Modules\IndustrialIot\Models\IoTGateway;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Uplink: telemetry of the machines, single samples and high frequency batches from the edge collectors.
 */
final class TelemetryController extends Controller
{
    use ApiResponse;
    use InteractsWithIot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/iot/telemetry/ingest', operationId: 'iotTelemetryIngest', summary: 'Ingest one telemetry sample of a machine', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 202, description: 'Ingestion result')])]
    public function ingest(IngestTelemetryRequest $request, GatewayService $gateways, IngestMachineTelemetryAndAutoDeclareProgressAction $action): JsonResponse
    {
        return $this->run($request, $gateways, $action);
    }

    #[OA\Post(path: '/api/v1/iot/telemetry/ingest-batch', operationId: 'iotTelemetryIngestBatch', summary: 'Ingest a batch of telemetry samples (idempotent)', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 202, description: 'Ingestion result')])]
    public function ingestBatch(IngestTelemetryRequest $request, GatewayService $gateways, IngestMachineTelemetryAndAutoDeclareProgressAction $action): JsonResponse
    {
        return $this->run($request, $gateways, $action);
    }

    private function run(IngestTelemetryRequest $request, GatewayService $gateways, IngestMachineTelemetryAndAutoDeclareProgressAction $action): JsonResponse
    {
        Gate::authorize('create', IoTGateway::class);

        $gateway = $gateways->resolve($request->validated('gateway_id'), $request->validated('gateway_code'));
        $samples = array_map(static fn (array $row): TelemetrySampleData => TelemetrySampleData::fromArray($row), $request->sampleRows());
        $result = $action->execute($gateway, $samples);

        return $this->successResponse([
            'accepted' => $result['accepted'],
            'duplicates' => $result['duplicates'],
            'out_of_order' => $result['out_of_order'],
            'oee_total_pct' => $result['snapshot'] === null ? null : (float) $result['snapshot']->total_oee_pct,
        ], $this->message('telemetry_ingested'), Response::HTTP_ACCEPTED);
    }
}
