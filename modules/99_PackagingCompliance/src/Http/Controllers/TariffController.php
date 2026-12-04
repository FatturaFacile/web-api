<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\PackagingCompliance\Application\Services\TariffService;
use Modules\PackagingCompliance\Http\Controllers\Concerns\InteractsWithPackaging;
use Modules\PackagingCompliance\Http\Requests\SaveTariffRequest;
use Modules\PackagingCompliance\Http\Resources\TariffResource;
use Modules\PackagingCompliance\Models\PackagingTariff;
use OpenApi\Attributes as OA;

/**
 * Historically versioned tariff tables (CONAI, SWICO, SENS, INOBAT, VetroSwiss).
 */
final class TariffController extends Controller
{
    use ApiResponse;
    use InteractsWithPackaging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/packaging/tariffs', operationId: 'packagingTariffsIndex', summary: 'Search the tariff versions (global reference rows and the ones of the company)', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Tariffs')])]
    public function index(Request $request, TariffService $service): JsonResponse
    {
        Gate::authorize('viewAny', PackagingTariff::class);

        return $this->paged($service->paginate($request->only(['country_iso', 'scheme', 'active_on', 'q']), $this->perPage()), TariffResource::class);
    }

    #[OA\Post(path: '/api/v1/packaging/tariffs', operationId: 'packagingTariffsStore', summary: 'Add a tariff version of the company', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 201, description: 'Tariff')])]
    public function store(SaveTariffRequest $request, TariffService $service): JsonResponse
    {
        Gate::authorize('create', PackagingTariff::class);

        return $this->createdResponse(new TariffResource($service->create($request->validated(), $this->userId())), $this->message('tariff_saved'));
    }

    #[OA\Put(path: '/api/v1/packaging/tariffs/{id}', operationId: 'packagingTariffsUpdate', summary: 'Change a tariff version of the company', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Tariff')])]
    public function update(SaveTariffRequest $request, string $id, TariffService $service): JsonResponse
    {
        Gate::authorize('create', PackagingTariff::class);

        return $this->successResponse(new TariffResource($service->update($id, $request->validated())), $this->message('tariff_saved'));
    }

    #[OA\Delete(path: '/api/v1/packaging/tariffs/{id}', operationId: 'packagingTariffsDestroy', summary: 'Delete a tariff version of the company', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, TariffService $service): JsonResponse
    {
        Gate::authorize('create', PackagingTariff::class);
        $service->delete($id);

        return $this->successResponse(null, $this->message('tariff_deleted'));
    }
}
