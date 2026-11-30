<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\SiemAccessLogs\Application\Queries\GetTechnicalErrorTrendsByTraceIdHandler;
use Modules\SiemAccessLogs\Application\Queries\GetTechnicalErrorTrendsByTraceIdQuery;
use Modules\SiemAccessLogs\Domain\Enums\ErrorSeverity;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;
use Modules\SiemAccessLogs\Http\Controllers\Concerns\InteractsWithSiem;
use Modules\SiemAccessLogs\Http\Requests\TechnicalErrorSearchRequest;
use Modules\SiemAccessLogs\Http\Resources\TechnicalErrorResource;
use OpenApi\Attributes as OA;

/**
 * Technical error log: search, correlation by W3C trace id and the trends of HTTP errors, slow queries and failed jobs.
 */
final class TechnicalLogController extends Controller
{
    use ApiResponse;
    use InteractsWithSiem;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/security/technical-errors', operationId: 'siemTechnicalErrorsIndex', summary: 'Technical errors (filter by trace id, component, severity, range) with the trend series', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Errors')])]
    public function index(TechnicalErrorSearchRequest $request, GetTechnicalErrorTrendsByTraceIdHandler $handler): JsonResponse
    {
        $result = $handler->handle($this->query($request, $request->validated('trace_id')));

        return $this->successResponse([
            'errors' => TechnicalErrorResource::collection($result['errors']->getCollection()),
            'series' => $result['series'],
        ], $this->message('listed'), 200, [
            'current_page' => $result['errors']->currentPage(), 'per_page' => $result['errors']->perPage(), 'total' => $result['errors']->total(), 'last_page' => $result['errors']->lastPage(),
        ]);
    }

    #[OA\Get(path: '/api/v1/security/technical-errors/trace/{traceId}', operationId: 'siemTechnicalErrorsTrace', summary: 'End-to-end correlated error timeline of one trace id', security: self::SECURITY, tags: ['Security'], responses: [new OA\Response(response: 200, description: 'Timeline')])]
    public function trace(string $traceId, TechnicalErrorSearchRequest $request, GetTechnicalErrorTrendsByTraceIdHandler $handler): JsonResponse
    {
        $result = $handler->handle($this->query($request, $traceId));

        return $this->successResponse([
            'trace_id' => strtolower($traceId),
            'components' => collect($result['timeline'])->map(fn ($log): string => $log->service_component->value)->unique()->values(),
            'timeline' => TechnicalErrorResource::collection($result['timeline']),
        ], $this->message('listed'));
    }

    private function query(TechnicalErrorSearchRequest $request, mixed $traceId): GetTechnicalErrorTrendsByTraceIdQuery
    {
        return new GetTechnicalErrorTrendsByTraceIdQuery(
            tenantId: $this->tenantId(),
            traceId: is_string($traceId) && $traceId !== '' ? $traceId : null,
            component: ServiceComponent::tryFrom((string) $request->validated('service_component')),
            severity: ErrorSeverity::tryFrom((string) $request->validated('severity')),
            from: $this->date($request->validated('from')),
            to: $this->date($request->validated('to'), true),
            bucket: (string) ($request->validated('bucket') ?? 'hour'),
            page: (int) ($request->validated('page') ?? 1),
            perPage: (int) ($request->validated('per_page') ?? 25),
        );
    }
}
