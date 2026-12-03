<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\IndustrialCostAccounting\Application\Services\MasterDataService;
use Modules\IndustrialCostAccounting\Http\Controllers\Concerns\InteractsWithIndustrialCosting;
use Modules\IndustrialCostAccounting\Http\Requests\SaveDriverMatrixRequest;
use Modules\IndustrialCostAccounting\Http\Requests\SaveDriverRequest;
use Modules\IndustrialCostAccounting\Http\Requests\SyncDriversRequest;
use Modules\IndustrialCostAccounting\Http\Resources\DriverMatrixResource;
use Modules\IndustrialCostAccounting\Http\Resources\DriverResource;
use OpenApi\Attributes as OA;

/**
 * Allocation drivers and the driver matrix of a period (manual overrides and the sync from MES / WMS / payroll).
 */
final class DriverController extends Controller
{
    use ApiResponse;
    use InteractsWithIndustrialCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/industrial-accounting/drivers', operationId: 'industrialDriversIndex', summary: 'Allocation drivers (global defaults and own)', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Drivers')])]
    public function index(MasterDataService $service): JsonResponse
    {
        return $this->successResponse(DriverResource::collection($service->drivers()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/industrial-accounting/drivers', operationId: 'industrialDriversStore', summary: 'Create an allocation driver', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 201, description: 'Driver')])]
    public function store(SaveDriverRequest $request, MasterDataService $service): JsonResponse
    {
        return $this->createdResponse(new DriverResource($service->saveDriver(null, $request->validated(), $this->userId())), $this->message('saved'));
    }

    #[OA\Put(path: '/api/v1/industrial-accounting/drivers/{id}', operationId: 'industrialDriversUpdate', summary: 'Change an own allocation driver', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Driver')])]
    public function update(SaveDriverRequest $request, string $id, MasterDataService $service): JsonResponse
    {
        return $this->successResponse(new DriverResource($service->saveDriver($id, $request->validated(), $this->userId())), $this->message('saved'));
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/driver-matrix', operationId: 'industrialDriverMatrixShow', summary: 'Driver matrix cells of a period', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Cells')])]
    public function matrix(MasterDataService $service): JsonResponse
    {
        $year = $this->intQuery('period_year') ?? (int) now()->year;
        $month = $this->intQuery('period_month') ?? (int) now()->month;

        return $this->successResponse(DriverMatrixResource::collection($service->matrix($year, $month)), $this->message('listed'));
    }

    #[OA\Put(path: '/api/v1/industrial-accounting/driver-matrix', operationId: 'industrialDriverMatrixSave', summary: 'Upsert the driver matrix cells of a period', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Cells')])]
    public function saveMatrix(SaveDriverMatrixRequest $request, MasterDataService $service): JsonResponse
    {
        $data = $request->validated();

        return $this->successResponse(
            DriverMatrixResource::collection($service->saveMatrix((int) $data['period_year'], (int) $data['period_month'], $data['cells'], $this->userId())),
            $this->message('saved'),
        );
    }

    #[OA\Post(path: '/api/v1/industrial-accounting/driver-matrix/sync', operationId: 'industrialDriverMatrixSync', summary: 'Pull the driver volumes from MES, WMS and payroll', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Synced')])]
    public function sync(SyncDriversRequest $request, MasterDataService $service): JsonResponse
    {
        $data = $request->validated();

        return $this->successResponse($service->syncDrivers((int) $data['period_year'], (int) $data['period_month']), $this->message('synced'));
    }
}
