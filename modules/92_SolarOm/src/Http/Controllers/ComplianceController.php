<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SolarOm\Application\Handlers\ComplianceHandler;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use Modules\SolarOm\Http\Requests\ActionRequest;
use Modules\SolarOm\Http\Requests\CompleteComplianceRequest;
use Modules\SolarOm\Http\Requests\SubmitComplianceRequest;
use Modules\SolarOm\Http\Resources\ComplianceResource;
use Modules\SolarOm\Models\ComplianceSchedule;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The regulatory cockpit: SPI CEI 0-16 / 0-21, ADM officina elettrica, GSE, Swiss OIBT / ESTI and Pronovo.
 */
final class ComplianceController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    public function __construct(private readonly ComplianceHandler $compliance) {}

    #[OA\Get(path: '/api/v1/solar-om/compliance', operationId: 'solarOmCompliance', summary: 'Regulatory obligations', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], responses: [new OA\Response(response: 200, description: 'Obligations')])]
    public function index(Request $request): JsonResponse
    {
        $this->authorizeRead();
        $this->compliance->refresh($request->query('plant_id') !== null ? (string) $request->query('plant_id') : null);
        $query = ComplianceSchedule::query()->with('plant')->orderBy('due_date');

        foreach (['plant_id', 'status', 'compliance_type'] as $filter) {
            if ($request->query($filter) !== null) {
                $query->where($filter, (string) $request->query($filter));
            }
        }

        if (! $request->boolean('include_completed')) {
            $query->whereNull('completed_on');
        }

        return $this->successResponse(ComplianceResource::collection($query->limit(1000)->get()));
    }

    #[OA\Post(path: '/api/v1/solar-om/plants/{id}/compliance/generate', operationId: 'solarOmComplianceGenerate', summary: 'Generate the regulatory calendar of a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Generated')])]
    public function generate(ActionRequest $request, string $id): JsonResponse
    {
        $created = $this->compliance->generate($id, null, $this->userId($request));

        return $this->successResponse(['created' => $created], $this->message('compliance_generated'));
    }

    #[OA\Post(path: '/api/v1/solar-om/compliance/{scheduleId}/complete', operationId: 'solarOmComplianceComplete', summary: 'Record the certificate of a fulfilled obligation', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'scheduleId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Completed')])]
    public function complete(CompleteComplianceRequest $request, string $scheduleId): JsonResponse
    {
        return $this->successResponse(new ComplianceResource($this->compliance->complete($scheduleId, $request->validated(), $this->userId($request))->refresh()), $this->message('compliance_completed'));
    }

    #[OA\Post(path: '/api/v1/solar-om/compliance/{scheduleId}/submit', operationId: 'solarOmComplianceSubmit', summary: 'Record the upload to the receiving portal', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'scheduleId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Submitted')])]
    public function submit(SubmitComplianceRequest $request, string $scheduleId): JsonResponse
    {
        return $this->successResponse(new ComplianceResource($this->compliance->submit($scheduleId, $request->validated('portal_reference'), $this->userId($request))->refresh()), $this->message('compliance_submitted'));
    }

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/compliance/adm-declaration', operationId: 'solarOmAdmDeclaration', summary: 'Pre-filled ADM annual declaration figures', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Declaration')])]
    public function admDeclaration(Request $request, string $id): JsonResponse
    {
        $this->authorizeRead();

        return $this->successResponse($this->compliance->admDeclaration($id, $this->year($request)));
    }

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/compliance/adm-declaration/csv', operationId: 'solarOmAdmDeclarationCsv', summary: 'Export the ADM declaration data as CSV', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'CSV')])]
    public function admDeclarationCsv(Request $request, string $id): Response
    {
        $this->authorizeRead();
        $data = $this->compliance->admDeclaration($id, $this->year($request));
        $lines = [
            'plant_code;year;produced_kwh;self_consumed_kwh;grid_injected_kwh;days_with_data;due_date',
            implode(';', [$data['plant_code'], $data['year'], $data['produced_kwh'], $data['self_consumed_kwh'], $data['grid_injected_kwh'], $data['days_with_data'], $data['due_date']]),
        ];

        return response(implode("\n", $lines)."\n", 200, ['Content-Type' => 'text/csv; charset=UTF-8', 'Content-Disposition' => 'attachment; filename="adm-declaration-'.$data['plant_code'].'-'.$data['year'].'.csv"']);
    }

    private function year(Request $request): int
    {
        return (int) ($request->query('year') ?? (int) now()->year - 1);
    }
}
