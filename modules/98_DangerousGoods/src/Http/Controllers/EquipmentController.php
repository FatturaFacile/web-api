<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\DangerousGoods\Application\Services\AdrEquipmentService;
use Modules\DangerousGoods\Http\Controllers\Concerns\InteractsWithDangerousGoods;
use Modules\DangerousGoods\Http\Requests\SaveDriverCertificateRequest;
use Modules\DangerousGoods\Http\Requests\SaveVehicleProfileRequest;
use Modules\DangerousGoods\Http\Resources\DriverCertificateResource;
use Modules\DangerousGoods\Http\Resources\VehicleProfileResource;
use Modules\DangerousGoods\Models\AdrDriverCertificate;
use Modules\DangerousGoods\Models\AdrVehicleProfile;
use OpenApi\Attributes as OA;

/**
 * ADR certificates of the drivers (CFP ADR) and ADR equipment of the vehicles.
 */
final class EquipmentController extends Controller
{
    use ApiResponse;
    use InteractsWithDangerousGoods;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/adr/drivers', operationId: 'adrDriversIndex', summary: 'ADR driver certificates', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Certificates')])]
    public function drivers(AdrEquipmentService $service): JsonResponse
    {
        Gate::authorize('viewAny', AdrDriverCertificate::class);

        return $this->successResponse(DriverCertificateResource::collection($service->drivers()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/adr/drivers', operationId: 'adrDriversStore', summary: 'Register the ADR certificate of a driver', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 201, description: 'Certificate')])]
    public function storeDriver(SaveDriverCertificateRequest $request, AdrEquipmentService $service): JsonResponse
    {
        Gate::authorize('create', AdrDriverCertificate::class);

        return $this->createdResponse(new DriverCertificateResource($service->saveDriver(null, $request->validated(), $this->userId())), $this->message('driver_saved'));
    }

    #[OA\Put(path: '/api/v1/adr/drivers/{id}', operationId: 'adrDriversUpdate', summary: 'Change the ADR certificate of a driver', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Certificate')])]
    public function updateDriver(SaveDriverCertificateRequest $request, string $id, AdrEquipmentService $service): JsonResponse
    {
        Gate::authorize('create', AdrDriverCertificate::class);

        return $this->successResponse(new DriverCertificateResource($service->saveDriver($id, $request->validated(), $this->userId())), $this->message('driver_saved'));
    }

    #[OA\Delete(path: '/api/v1/adr/drivers/{id}', operationId: 'adrDriversDestroy', summary: 'Remove the ADR certificate of a driver', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyDriver(string $id, AdrEquipmentService $service): JsonResponse
    {
        Gate::authorize('create', AdrDriverCertificate::class);
        $service->deleteDriver($id);

        return $this->successResponse(null, $this->message('driver_deleted'));
    }

    #[OA\Get(path: '/api/v1/adr/vehicles', operationId: 'adrVehiclesIndex', summary: 'ADR equipment of the vehicles', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Vehicles')])]
    public function vehicles(AdrEquipmentService $service): JsonResponse
    {
        Gate::authorize('viewAny', AdrVehicleProfile::class);

        return $this->successResponse(VehicleProfileResource::collection($service->vehicles()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/adr/vehicles', operationId: 'adrVehiclesStore', summary: 'Register the ADR equipment of a vehicle', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 201, description: 'Vehicle')])]
    public function storeVehicle(SaveVehicleProfileRequest $request, AdrEquipmentService $service): JsonResponse
    {
        Gate::authorize('create', AdrVehicleProfile::class);

        return $this->createdResponse(new VehicleProfileResource($service->saveVehicle(null, $request->validated(), $this->userId())), $this->message('vehicle_saved'));
    }

    #[OA\Put(path: '/api/v1/adr/vehicles/{id}', operationId: 'adrVehiclesUpdate', summary: 'Change the ADR equipment of a vehicle', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Vehicle')])]
    public function updateVehicle(SaveVehicleProfileRequest $request, string $id, AdrEquipmentService $service): JsonResponse
    {
        Gate::authorize('create', AdrVehicleProfile::class);

        return $this->successResponse(new VehicleProfileResource($service->saveVehicle($id, $request->validated(), $this->userId())), $this->message('vehicle_saved'));
    }

    #[OA\Delete(path: '/api/v1/adr/vehicles/{id}', operationId: 'adrVehiclesDestroy', summary: 'Remove the ADR equipment of a vehicle', security: self::SECURITY, tags: ['Dangerous goods'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyVehicle(string $id, AdrEquipmentService $service): JsonResponse
    {
        Gate::authorize('create', AdrVehicleProfile::class);
        $service->deleteVehicle($id);

        return $this->successResponse(null, $this->message('vehicle_deleted'));
    }
}
