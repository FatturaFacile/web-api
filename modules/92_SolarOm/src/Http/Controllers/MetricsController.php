<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SolarOm\Application\Commands\ComputeIec61724PerformanceRatioAndSoilingAlertCommand;
use Modules\SolarOm\Application\Handlers\ComputeIec61724PerformanceRatioAndSoilingAlertHandler;
use Modules\SolarOm\Application\Handlers\IngestTelemetryHandler;
use Modules\SolarOm\Application\Queries\PlantQueries;
use Modules\SolarOm\Application\Services\LiveLossService;
use Modules\SolarOm\Application\Services\SlaSettlementService;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use Modules\SolarOm\Http\Requests\ComputeMetricsRequest;
use Modules\SolarOm\Http\Requests\IngestTelemetryRequest;
use OpenApi\Attributes as OA;

/**
 * IEC 61724-1 time series, telemetry ingestion, the recomputation of the performance figures, the real-time lost production
 * and the SLA simulation.
 */
final class MetricsController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    public function __construct(
        private readonly PlantQueries $queries,
        private readonly ComputeIec61724PerformanceRatioAndSoilingAlertHandler $compute,
        private readonly IngestTelemetryHandler $ingest,
        private readonly LiveLossService $liveLoss,
        private readonly SlaSettlementService $sla,
    ) {}

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/series', operationId: 'solarOmSeries', summary: 'Daily IEC 61724-1 series and SLA simulation', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Series')])]
    public function series(Request $request, string $id): JsonResponse
    {
        $this->authorizeRead();
        $to = $this->date($request, 'to', CarbonImmutable::today());

        return $this->successResponse($this->queries->series($this->plant($id), $this->date($request, 'from', $to->subDays(59)), $to));
    }

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/live-loss', operationId: 'solarOmLiveLoss', summary: 'Real-time string anomalies and lost production', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Live loss')])]
    public function liveLoss(string $id): JsonResponse
    {
        $this->authorizeRead();

        return $this->successResponse($this->liveLoss->forPlant($this->plant($id)));
    }

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/sla', operationId: 'solarOmSla', summary: 'SLA availability and bonus / penalty of a period', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Settlement')])]
    public function sla(Request $request, string $id): JsonResponse
    {
        $this->authorizeRead();
        $to = $this->date($request, 'to', CarbonImmutable::today());

        return $this->successResponse($this->sla->forPeriod($this->plant($id), $this->date($request, 'from', $to->startOfMonth()), $to));
    }

    #[OA\Post(path: '/api/v1/solar-om/plants/{id}/telemetry', operationId: 'solarOmTelemetry', summary: 'Ingest SCADA daily aggregates', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Ingested and computed')])]
    public function telemetry(IngestTelemetryRequest $request, string $id): JsonResponse
    {
        $data = $request->validated();

        return $this->successResponse($this->ingest->handle($id, (array) $data['days'], (array) ($data['strings'] ?? []), $this->userId($request)), $this->message('telemetry_ingested'));
    }

    #[OA\Post(path: '/api/v1/solar-om/plants/{id}/compute', operationId: 'solarOmCompute', summary: 'Recompute performance ratio, availability, soiling and SLA', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Computed')])]
    public function compute(ComputeMetricsRequest $request, string $id): JsonResponse
    {
        $from = $request->validated('from');
        $to = $request->validated('to');
        $command = new ComputeIec61724PerformanceRatioAndSoilingAlertCommand($id, $from === null ? null : CarbonImmutable::parse((string) $from), $to === null ? null : CarbonImmutable::parse((string) $to), $this->userId($request));

        return $this->successResponse($this->compute->handle($command), $this->message('computed'));
    }
}
