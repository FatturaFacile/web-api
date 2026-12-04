<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\WorkshopTireShop\Application\Handlers\LookupVehicleByPlateOrTypenscheinHandler;
use Modules\WorkshopTireShop\Application\Handlers\VehicleOverviewHandler;
use Modules\WorkshopTireShop\Application\Queries\LookupVehicleByPlateOrTypenscheinQuery;
use Modules\WorkshopTireShop\Application\Queries\VehicleOverviewQuery;
use Modules\WorkshopTireShop\Application\Services\ServiceHistoryService;
use Modules\WorkshopTireShop\Application\Services\VehicleService;
use Modules\WorkshopTireShop\Http\Controllers\Concerns\InteractsWithWorkshopTireShop;
use Modules\WorkshopTireShop\Http\Requests\ActionRequest;
use Modules\WorkshopTireShop\Http\Requests\LookupVehicleRequest;
use Modules\WorkshopTireShop\Http\Requests\SaveServiceHistoryRequest;
use Modules\WorkshopTireShop\Http\Requests\SaveVehicleRequest;
use Modules\WorkshopTireShop\Http\Resources\ServiceHistoryResource;
use Modules\WorkshopTireShop\Http\Resources\VehicleOverviewResource;
use Modules\WorkshopTireShop\Http\Resources\VehicleResource;
use Modules\WorkshopTireShop\Models\ServiceHistoryEntry;
use Modules\WorkshopTireShop\Models\Vehicle;
use OpenApi\Attributes as OA;

/**
 * Vehicle registry, registry lookup, vehicle 360 and the digital service book.
 */
final class VehicleController extends Controller
{
    use ApiResponse;
    use InteractsWithWorkshopTireShop;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/workshop-tire-shop/vehicles', operationId: 'workshopTireShopVehiclesIndex', summary: 'Vehicles (filter by q, customer_id, country_code, vehicle_class, inspection_due_before, inspection_due_within_days)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Vehicles')])]
    public function index(VehicleService $service): JsonResponse
    {
        Gate::authorize('viewAny', Vehicle::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), VehicleResource::class);
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/vehicles', operationId: 'workshopTireShopVehiclesStore', summary: 'Register a vehicle', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 201, description: 'Vehicle')])]
    public function store(SaveVehicleRequest $request, VehicleService $service): JsonResponse
    {
        Gate::authorize('create', Vehicle::class);

        return $this->createdResponse(new VehicleResource($service->create($request->validated(), $this->userId())), $this->message('vehicle_saved'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/vehicles/lookup', operationId: 'workshopTireShopVehiclesLookup', summary: 'Look a vehicle up by plate, VIN or Typenschein (registry connectors with cache)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Lookup result')])]
    public function lookup(LookupVehicleRequest $request, LookupVehicleByPlateOrTypenscheinHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', Vehicle::class);

        $data = $request->validated();

        return $this->successResponse($handler->handle(new LookupVehicleByPlateOrTypenscheinQuery((string) $data['query'], $data['type'] ?? null, (bool) ($data['refresh'] ?? false))), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/vehicles/{id}', operationId: 'workshopTireShopVehiclesShow', summary: 'A vehicle', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Vehicle')])]
    public function show(string $id, VehicleService $service): JsonResponse
    {
        $vehicle = $service->find($id);
        Gate::authorize('view', $vehicle);

        return $this->successResponse(new VehicleResource($vehicle), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/workshop-tire-shop/vehicles/{id}', operationId: 'workshopTireShopVehiclesUpdate', summary: 'Change a vehicle', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Vehicle')])]
    public function update(SaveVehicleRequest $request, string $id, VehicleService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new VehicleResource($service->update($id, $request->validated())), $this->message('vehicle_saved'));
    }

    #[OA\Delete(path: '/api/v1/workshop-tire-shop/vehicles/{id}', operationId: 'workshopTireShopVehiclesDestroy', summary: 'Remove a vehicle from the registry', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(ActionRequest $request, string $id, VehicleService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('vehicle_deleted'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/vehicles/{id}/overview', operationId: 'workshopTireShopVehiclesOverview', summary: 'Vehicle 360: specs, inspection countdown with rule indicator, active deposits, open work orders, service book', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Overview')])]
    public function overview(string $id, VehicleOverviewHandler $handler): JsonResponse
    {
        $data = $handler->handle(new VehicleOverviewQuery($id));
        Gate::authorize('view', $data['vehicle']);

        return $this->successResponse(new VehicleOverviewResource($data), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/vehicles/{id}/service-history', operationId: 'workshopTireShopServiceHistoryIndex', summary: 'Digital service book of a vehicle', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Entries')])]
    public function history(string $id, ServiceHistoryService $service): JsonResponse
    {
        Gate::authorize('viewAny', ServiceHistoryEntry::class);

        return $this->paged($service->paginate($id, $this->perPage()), ServiceHistoryResource::class);
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/vehicles/{id}/service-history', operationId: 'workshopTireShopServiceHistoryStore', summary: 'Add an entry to the digital service book', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 201, description: 'Entry')])]
    public function addHistory(SaveServiceHistoryRequest $request, string $id, ServiceHistoryService $service): JsonResponse
    {
        Gate::authorize('create', ServiceHistoryEntry::class);

        return $this->createdResponse(new ServiceHistoryResource($service->add($id, $request->validated(), $this->userId())), $this->message('history_saved'));
    }
}
