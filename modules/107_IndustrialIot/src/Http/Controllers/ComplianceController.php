<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IndustrialIot\Application\Queries\LookupQueries;
use Modules\IndustrialIot\Application\Services\ComplianceReportService;
use Modules\IndustrialIot\Http\Controllers\Concerns\InteractsWithIot;
use Modules\IndustrialIot\Http\Requests\PeriodRequest;
use Modules\IndustrialIot\Models\IoTGateway;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Compliance dossier (Italian Industria 4.0 / Transizione 5.0 appraisal log or Swiss EnAW / IEC 62443 report) and the codes and lookups of the module.
 */
final class ComplianceController extends Controller
{
    use ApiResponse;
    use InteractsWithIot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/iot/compliance/report', operationId: 'iotComplianceReport', summary: 'Evidentiary report of the country of the company (json, csv or pdf)', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Report')])]
    public function report(PeriodRequest $request, ComplianceReportService $service): JsonResponse|Response
    {
        Gate::authorize('viewAny', IoTGateway::class);
        $report = $service->report($request->from(), $request->to());
        $format = (string) ($request->validated('format') ?? 'json');
        $name = 'iot-compliance-report-'.strtolower($report['profile']).'-'.now()->format('Ymd');

        return match ($format) {
            'csv' => response($service->csv($report), 200, ['Content-Type' => 'text/csv; charset=UTF-8', 'Content-Disposition' => 'attachment; filename="'.$name.'.csv"']),
            'pdf' => response($service->pdf($report), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'attachment; filename="'.$name.'.pdf"']),
            default => $this->successResponse($report, $this->message('loaded')),
        };
    }

    #[OA\Get(path: '/api/v1/iot/dictionary', operationId: 'iotDictionary', summary: 'Codes of the module and the compliance profile of the company', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Dictionary')])]
    public function dictionary(LookupQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', IoTGateway::class);

        return $this->successResponse($queries->dictionary(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/iot/lookups', operationId: 'iotLookups', summary: 'Work centres, open work orders with their phases and shifts for the forms', security: self::SECURITY, tags: ['Industrial IoT'], responses: [new OA\Response(response: 200, description: 'Lookups')])]
    public function lookups(LookupQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', IoTGateway::class);

        return $this->successResponse($queries->lookups(), $this->message('loaded'));
    }
}
