<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EyewearManufacturing\Application\Queries\EyewearQueries;
use Modules\EyewearManufacturing\Http\Controllers\Concerns\InteractsWithEyewear;
use Modules\EyewearManufacturing\Models\CollectionModel;
use OpenApi\Attributes as OA;

/**
 * Dashboard figures and the catalogue codes of the eyewear screens.
 */
final class OverviewController extends Controller
{
    use ApiResponse;
    use InteractsWithEyewear;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/eyewear/dashboard/stats', operationId: 'eyewearDashboardStats', summary: 'Figures of the eyewear dashboard', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Figures')])]
    public function stats(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', CollectionModel::class);

        return $this->successResponse($queries->stats(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eyewear/reference', operationId: 'eyewearReference', summary: 'Catalogue codes (classes, materials, lenses, stages, statuses, campaigns, filter categories)', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Reference data')])]
    public function reference(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', CollectionModel::class);

        return $this->successResponse($queries->reference(), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/eyewear/work-in-progress', operationId: 'eyewearWorkInProgress', summary: 'Pieces and open stages at every external workshop', security: self::SECURITY, tags: ['Eyewear'], responses: [new OA\Response(response: 200, description: 'Work in progress')])]
    public function workInProgress(EyewearQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', CollectionModel::class);

        return $this->successResponse($queries->workInProgress(), $this->message('loaded'));
    }
}
