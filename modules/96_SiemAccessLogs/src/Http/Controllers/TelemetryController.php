<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\SiemAccessLogs\Application\Commands\IngestClientTelemetryErrorCommand;
use Modules\SiemAccessLogs\Application\Commands\IngestClientTelemetryErrorHandler;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;
use Modules\SiemAccessLogs\Http\Controllers\Concerns\InteractsWithSiem;
use Modules\SiemAccessLogs\Http\Requests\IngestTelemetryRequest;
use OpenApi\Attributes as OA;

/**
 * Ingestion of error spans from Angular, WPF, Flutter, the .NET microservices and the workers (OpenTelemetry compatible, W3C trace ids).
 */
final class TelemetryController extends Controller
{
    use ApiResponse;
    use InteractsWithSiem;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/telemetry/errors', operationId: 'siemTelemetryErrors', summary: 'Reports a batch of technical errors of the signed-in client or service', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 202, description: 'Accepted')])]
    public function store(IngestTelemetryRequest $request, IngestClientTelemetryErrorHandler $handler): JsonResponse
    {
        $stored = $handler->handle(new IngestClientTelemetryErrorCommand($request->validated('errors'), $this->tenantId()));

        return $this->successResponse(['accepted' => count($stored)], $this->message('telemetry_ingested'), 202);
    }

    #[OA\Post(path: '/api/v1/telemetry/errors/public', operationId: 'siemTelemetryErrorsPublic', summary: 'Reports client errors before sign-in (throttled, client components only)', tags: ['Security'], responses: [new OA\Response(response: 202, description: 'Accepted')])]
    public function storePublic(IngestTelemetryRequest $request, IngestClientTelemetryErrorHandler $handler): JsonResponse
    {
        $stored = $handler->handle(new IngestClientTelemetryErrorCommand(
            $request->validated('errors'),
            null,
            [ServiceComponent::AngularWeb, ServiceComponent::WpfClient, ServiceComponent::FlutterMobile],
        ));

        return $this->successResponse(['accepted' => count($stored)], $this->message('telemetry_ingested'), 202);
    }
}
