<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\SolarOm\Application\Handlers\RegisterModulesHandler;
use Modules\SolarOm\Application\Queries\PlantQueries;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use Modules\SolarOm\Http\Requests\SaveElementRequest;
use Modules\SolarOm\Http\Requests\SaveModulesRequest;
use Modules\SolarOm\Http\Requests\SaveNodeRequest;
use Modules\SolarOm\Http\Requests\UpdateElementStatusRequest;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantNode;
use OpenApi\Attributes as OA;

/**
 * The digital twin of a plant: subfield -> MV/LV cabin -> inverter -> MPPT -> string -> module (serial number and flash test).
 */
final class TwinController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    public function __construct(private readonly PlantQueries $queries, private readonly RegisterModulesHandler $registry) {}

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}/twin', operationId: 'solarOmTwin', summary: 'Digital twin tree of a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Tree')])]
    public function show(string $id): JsonResponse
    {
        $this->authorizeRead();

        return $this->successResponse($this->queries->twin($this->plant($id)));
    }

    #[OA\Post(path: '/api/v1/solar-om/plants/{id}/nodes', operationId: 'solarOmNodesCreate', summary: 'Add a subfield or an MV/LV cabin', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Created')])]
    public function storeNode(SaveNodeRequest $request, string $id): JsonResponse
    {
        $plant = $this->plant($id);
        $node = new PlantNode($request->validated() + ['plant_id' => $plant->id, 'created_by' => $this->userId($request)]);
        $node->save();

        return $this->successResponse(['id' => (string) $node->id, 'code' => $node->code], $this->message('saved'), 201);
    }

    #[OA\Post(path: '/api/v1/solar-om/plants/{id}/elements', operationId: 'solarOmElementsCreate', summary: 'Add an inverter, MPPT or string', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Created')])]
    public function storeElement(SaveElementRequest $request, string $id): JsonResponse
    {
        $plant = $this->plant($id);
        $element = new PlantElement($request->validated() + ['plant_id' => $plant->id, 'created_by' => $this->userId($request)]);
        $element->save();

        return $this->successResponse(['id' => (string) $element->id, 'code' => $element->code], $this->message('saved'), 201);
    }

    #[OA\Post(path: '/api/v1/solar-om/elements/{elementId}/status', operationId: 'solarOmElementsStatus', summary: 'Set the operating status of an inverter or string', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'elementId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Updated')])]
    public function elementStatus(UpdateElementStatusRequest $request, string $elementId): JsonResponse
    {
        $element = PlantElement::query()->findOrFail($elementId);
        $element->update(['status' => $request->validated('status'), 'updated_by' => $this->userId($request)]);

        return $this->successResponse(['id' => (string) $element->id, 'status' => $element->status], $this->message('saved'));
    }

    #[OA\Get(path: '/api/v1/solar-om/strings/{stringId}/modules', operationId: 'solarOmModulesList', summary: 'Modules of a string with serial numbers and flash tests', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'stringId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Modules')])]
    public function modules(string $stringId): JsonResponse
    {
        $this->authorizeRead();
        $string = PlantElement::query()->where('element_kind', 'string')->findOrFail($stringId);

        return $this->successResponse(ModuleSerial::query()->where('string_id', $string->id)->orderBy('table_code')->orderBy('module_position_number')->get()->map(static fn (ModuleSerial $module): array => $module->only([
            'id', 'table_code', 'row_index', 'col_index', 'module_position_number', 'serial_number', 'manufacturer', 'model', 'flash_test_pmax_wp', 'flash_test_voc',
            'flash_test_isc', 'flash_test_vmpp', 'flash_test_impp', 'temperature_coeff_pmax', 'installation_date', 'warranty_years', 'rma_status',
        ]))->values());
    }

    #[OA\Post(path: '/api/v1/solar-om/strings/{stringId}/modules', operationId: 'solarOmModulesCreate', summary: 'Register the modules of a string', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'stringId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'Registered')])]
    public function storeModules(SaveModulesRequest $request, string $stringId): JsonResponse
    {
        $registered = $this->registry->handle($stringId, array_values((array) $request->validated('modules')), $this->userId($request));

        return $this->successResponse(['registered' => $registered], $this->message('saved'), 201);
    }
}
