<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SolarOm\Http\Controllers\Concerns\ResolvesSolarOmContext;
use Modules\SolarOm\Http\Requests\SavePlantRequest;
use Modules\SolarOm\Http\Resources\PlantResource;
use Modules\SolarOm\Models\PlantTwin;
use OpenApi\Attributes as OA;

final class PlantController extends Controller
{
    use ApiResponse;
    use ResolvesSolarOmContext;

    #[OA\Get(path: '/api/v1/solar-om/plants', operationId: 'solarOmPlantsList', summary: 'List the plants', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], responses: [new OA\Response(response: 200, description: 'Plants')])]
    public function index(): JsonResponse
    {
        $this->authorizeRead();

        return $this->successResponse(PlantResource::collection(PlantTwin::query()->orderBy('code')->get()));
    }

    #[OA\Post(path: '/api/v1/solar-om/plants', operationId: 'solarOmPlantsCreate', summary: 'Register a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], responses: [new OA\Response(response: 201, description: 'Created')])]
    public function store(SavePlantRequest $request): JsonResponse
    {
        $plant = new PlantTwin($request->validated() + ['created_by' => $this->userId($request)]);
        $plant->save();

        return $this->successResponse(new PlantResource($plant->refresh()), $this->message('saved'), 201);
    }

    #[OA\Get(path: '/api/v1/solar-om/plants/{id}', operationId: 'solarOmPlantsShow', summary: 'Show a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Plant')])]
    public function show(string $id): JsonResponse
    {
        $this->authorizeRead();

        return $this->successResponse(new PlantResource($this->plant($id)));
    }

    #[OA\Put(path: '/api/v1/solar-om/plants/{id}', operationId: 'solarOmPlantsUpdate', summary: 'Update a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Updated')])]
    public function update(SavePlantRequest $request, string $id): JsonResponse
    {
        $plant = $this->plant($id);
        $plant->update($request->validated() + ['updated_by' => $this->userId($request)]);

        return $this->successResponse(new PlantResource($plant->refresh()), $this->message('saved'));
    }

    #[OA\Delete(path: '/api/v1/solar-om/plants/{id}', operationId: 'solarOmPlantsDelete', summary: 'Delete a plant', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['SolarOm'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(Request $request, string $id): JsonResponse
    {
        $this->authorizeWrite();
        $this->plant($id)->delete();

        return $this->successResponse(null, $this->message('deleted'));
    }
}
