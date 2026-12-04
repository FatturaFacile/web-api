<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\WorkshopTireShop\Application\Services\StorageTariffService;
use Modules\WorkshopTireShop\Http\Controllers\Concerns\InteractsWithWorkshopTireShop;
use Modules\WorkshopTireShop\Http\Requests\SaveStorageTariffRequest;
use Modules\WorkshopTireShop\Http\Resources\TariffResource;
use Modules\WorkshopTireShop\Models\ChDisposalTariffRow;
use Modules\WorkshopTireShop\Models\PfuBracketRow;
use Modules\WorkshopTireShop\Models\StorageTariff;
use OpenApi\Attributes as OA;

/**
 * Storage tariffs of the tire hotel and the read only regulatory tariffs (PFU, vRG).
 */
final class TariffController extends Controller
{
    use ApiResponse;
    use InteractsWithWorkshopTireShop;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/workshop-tire-shop/storage-tariffs', operationId: 'workshopTireShopStorageTariffsIndex', summary: 'Storage tariffs (global reference rows and the ones of the company)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Tariffs')])]
    public function index(StorageTariffService $service): JsonResponse
    {
        Gate::authorize('viewAny', StorageTariff::class);

        return $this->successResponse(TariffResource::collection($service->storageTariffs(filter_var(request()->query('active', false), FILTER_VALIDATE_BOOLEAN))), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/workshop-tire-shop/storage-tariffs', operationId: 'workshopTireShopStorageTariffsStore', summary: 'Create a storage tariff', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 201, description: 'Tariff')])]
    public function store(SaveStorageTariffRequest $request, StorageTariffService $service): JsonResponse
    {
        Gate::authorize('create', StorageTariff::class);

        return $this->createdResponse(new TariffResource($service->create($request->validated())), $this->message('tariff_saved'));
    }

    #[OA\Put(path: '/api/v1/workshop-tire-shop/storage-tariffs/{id}', operationId: 'workshopTireShopStorageTariffsUpdate', summary: 'Change a storage tariff of the company (global rows are read only)', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Tariff')])]
    public function update(SaveStorageTariffRequest $request, string $id, StorageTariffService $service): JsonResponse
    {
        Gate::authorize('create', StorageTariff::class);

        return $this->successResponse(new TariffResource($service->update($id, $request->validated())), $this->message('tariff_saved'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/tariffs/pfu', operationId: 'workshopTireShopPfuTariffs', summary: 'PFU contribution brackets (Italy, D.M. 82/2011), reference values flagged as indicative', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Brackets')])]
    public function pfu(StorageTariffService $service): JsonResponse
    {
        Gate::authorize('viewAny', PfuBracketRow::class);

        return $this->successResponse(TariffResource::collection($service->pfuBrackets()), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/workshop-tire-shop/tariffs/ch-disposal', operationId: 'workshopTireShopChDisposalTariffs', summary: 'Swiss advance disposal fee (vRG) by tire category, reference values flagged as indicative', security: self::SECURITY, tags: ['WorkshopTireShop'], responses: [new OA\Response(response: 200, description: 'Tariffs')])]
    public function chDisposal(StorageTariffService $service): JsonResponse
    {
        Gate::authorize('viewAny', ChDisposalTariffRow::class);

        return $this->successResponse(TariffResource::collection($service->chDisposalTariffs()), $this->message('listed'));
    }
}
