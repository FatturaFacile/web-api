<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SolarOm\Application\Commands\ImportDroneThermographyAndCreateModuleReplacementOrdersCommand;
use Modules\SolarOm\Application\Handlers\ImportDroneThermographyAndCreateModuleReplacementOrdersHandler;
use Modules\SolarOm\Application\Queries\PlantQueries;
use Modules\SolarOm\Application\Services\DefectFollowUpService;
use Modules\SolarOm\Application\Services\ThermographyReportParser;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use Modules\SolarOm\Http\Requests\ActionRequest;
use Modules\SolarOm\Http\Requests\DefectWorkOrderRequest;
use Modules\SolarOm\Http\Requests\ImportThermographyRequest;
use Modules\SolarOm\Http\Resources\WorkOrderResource;
use Modules\SolarOm\Models\Defect;
use Modules\SolarOm\Models\Inspection;
use OpenApi\Attributes as OA;

/**
 * CEI EN 62446-3 drone thermography: the import, the module map, the anomaly detail, its field work order and the manufacturer
 * warranty (RMA) dossier.
 */
final class ThermographyController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    public function __construct(
        private readonly PlantQueries $queries,
        private readonly ImportDroneThermographyAndCreateModuleReplacementOrdersHandler $import,
        private readonly ThermographyReportParser $parser,
        private readonly DefectFollowUpService $followUp,
    ) {}

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/inspections', operationId: 'solarOmInspections', summary: 'Drone inspections of a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Inspections')])]
    public function inspections(string $id): JsonResponse
    {
        $this->authorizeRead();
        $plant = $this->plant($id);

        return $this->successResponse(Inspection::query()->where('plant_id', $plant->id)->orderByDesc('inspected_on')->get()->map(static fn (Inspection $inspection): array => [
            'id' => (string) $inspection->id,
            'code' => $inspection->code,
            'inspected_on' => $inspection->inspected_on->toDateString(),
            'standard' => $inspection->standard,
            'operator' => $inspection->operator,
            'drone_model' => $inspection->drone_model,
            'defects_count' => $inspection->defects_count,
            'mapped_count' => $inspection->mapped_count,
            'work_orders_count' => $inspection->work_orders_count,
            'summary' => $inspection->summary,
        ])->values());
    }

    #[OA\Post(path: '/api/v1/solar-om/plants/{id}/inspections/import', operationId: 'solarOmInspectionsImport', summary: 'Import a drone thermography report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Imported')])]
    public function import(ImportThermographyRequest $request, string $id): JsonResponse
    {
        $data = $request->validated();
        $rows = $this->parser->parse(isset($data['defects']) ? array_values((array) $data['defects']) : null, isset($data['csv']) ? (string) $data['csv'] : null);
        $meta = array_intersect_key($data, array_flip(['inspected_on', 'code', 'operator', 'drone_model', 'report_reference']));

        return $this->successResponse($this->import->handle(new ImportDroneThermographyAndCreateModuleReplacementOrdersCommand($id, $meta, $rows, $this->userId($request))), $this->message('thermography_imported'), 201);
    }

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/thermography-map', operationId: 'solarOmThermographyMap', summary: 'Module matrix coloured by thermal state', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Map')])]
    public function map(Request $request, string $id): JsonResponse
    {
        $this->authorizeRead();

        return $this->successResponse($this->queries->thermographyMap(
            $this->plant($id),
            $request->query('inspection_id') !== null ? (string) $request->query('inspection_id') : null,
            $request->query('inverter_id') !== null ? (string) $request->query('inverter_id') : null,
            $request->query('string_id') !== null ? (string) $request->query('string_id') : null,
        ));
    }

    #[OA\Get(path: '/api/v1/solar-om/defects/{defectId}', operationId: 'solarOmDefectShow', summary: 'Detail of a thermal anomaly', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'defectId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Defect')])]
    public function defect(string $defectId): JsonResponse
    {
        $this->authorizeRead();

        return $this->successResponse($this->queries->defect(Defect::query()->findOrFail($defectId)));
    }

    #[OA\Post(path: '/api/v1/solar-om/defects/{defectId}/work-order', operationId: 'solarOmDefectWorkOrder', summary: 'Create the field work order of an anomaly', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'defectId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Created')])]
    public function workOrder(DefectWorkOrderRequest $request, string $defectId): JsonResponse
    {
        $defect = Defect::query()->findOrFail($defectId);

        if ($defect->work_order_id !== null) {
            throw SolarOmException::because('defect_work_order_exists', [], 409);
        }

        $workOrder = $this->followUp->openWorkOrder($defect, $this->plant((string) $defect->plant_id), $this->userId($request));
        $changes = array_filter(['assigned_to' => $request->validated('assigned_to'), 'due_date' => $request->validated('due_date'), 'priority' => $request->validated('priority')], static fn (mixed $value): bool => $value !== null);

        if ($changes !== []) {
            $workOrder->update($changes);
        }

        return $this->successResponse(new WorkOrderResource($workOrder->refresh()), $this->message('work_order_created'), 201);
    }

    #[OA\Post(path: '/api/v1/solar-om/defects/{defectId}/rma-dossier', operationId: 'solarOmDefectRma', summary: 'Generate the manufacturer warranty (RMA) dossier', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'defectId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Dossier')])]
    public function rma(ActionRequest $request, string $defectId): JsonResponse
    {
        $defect = Defect::query()->findOrFail($defectId);

        return $this->successResponse($this->followUp->prepareRma($defect, $this->plant((string) $defect->plant_id)), $this->message('rma_generated'));
    }
}
