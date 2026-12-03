<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GroupConsolidation\Application\Services\InputMaintenanceService;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Http\Controllers\Concerns\InteractsWithGroupConsolidation;
use Modules\GroupConsolidation\Http\Requests\ReplaceMappingsRequest;
use Modules\GroupConsolidation\Http\Requests\ReplaceRatesRequest;
use Modules\GroupConsolidation\Http\Resources\MappingResource;
use Modules\GroupConsolidation\Http\Resources\RateResource;
use OpenApi\Attributes as OA;

/**
 * Exchange rates (closing, average, historical, opening) and account mappings of a perimeter.
 */
final class InputController extends Controller
{
    use ApiResponse;
    use InteractsWithGroupConsolidation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/fx-rates', operationId: 'groupConsolidationRatesIndex', summary: 'Exchange rates of the perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Rates')])]
    public function rates(string $id, PerimeterGuard $guard, InputMaintenanceService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('view', $perimeter);

        return $this->successResponse(RateResource::collection($service->rates($perimeter)), $this->message('listed'));
    }

    #[OA\Put(path: '/api/v1/group-consolidation/perimeters/{id}/fx-rates', operationId: 'groupConsolidationRatesReplace', summary: 'Replace the exchange rates of the perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Rates')])]
    public function replaceRates(ReplaceRatesRequest $request, string $id, PerimeterGuard $guard, InputMaintenanceService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('update', $perimeter);

        return $this->successResponse(RateResource::collection($service->replaceRates($perimeter, $request->validated('rates'), $this->userId())), $this->message('rates_saved'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/account-mappings', operationId: 'groupConsolidationMappingsIndex', summary: 'Account mappings of the perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Mappings')])]
    public function mappings(string $id, PerimeterGuard $guard, InputMaintenanceService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('view', $perimeter);

        return $this->successResponse(MappingResource::collection($service->mappings($perimeter)), $this->message('listed'));
    }

    #[OA\Put(path: '/api/v1/group-consolidation/perimeters/{id}/account-mappings', operationId: 'groupConsolidationMappingsReplace', summary: 'Replace the account mappings of the perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Mappings')])]
    public function replaceMappings(ReplaceMappingsRequest $request, string $id, PerimeterGuard $guard, InputMaintenanceService $service): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('update', $perimeter);

        return $this->successResponse(MappingResource::collection($service->replaceMappings($perimeter, $request->validated('mappings'), $this->userId())), $this->message('mappings_saved'));
    }
}
