<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\ContainmentRequest;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Requests\SaveEightDRequest;
use Modules\QualityMaintenance\Http\Requests\SaveNcrRequest;
use Modules\QualityMaintenance\Http\Resources\EightDResource;
use Modules\QualityMaintenance\Http\Resources\NcrResource;
use Modules\QualityMaintenance\Models\NcrDetail;
use Modules\QualityMaintenance\Services\NcrService;
use OpenApi\Attributes as OA;

/**
 * Non-conformities merged with their quality-maintenance details (the master records stay under /api/v1/quality).
 */
final class NcrController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/ncrs', operationId: 'qmcNcrsIndex', summary: 'Non-conformities with details and effective status', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated non-conformities')])]
    public function index(FilterRequest $request, NcrService $service): JsonResponse
    {
        Gate::authorize('viewAny', NcrDetail::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), NcrResource::class);
    }

    #[OA\Get(path: '/api/v1/qmc/ncrs/{id}', operationId: 'qmcNcrsShow', summary: 'A non-conformity with details, CAPA actions and 8D reports', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Non-conformity')])]
    public function show(string $id, NcrService $service): JsonResponse
    {
        Gate::authorize('viewAny', NcrDetail::class);

        return $this->successResponse(new NcrResource($service->show($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/qmc/ncrs', operationId: 'qmcNcrsStore', summary: 'Raise a non-conformity with its details', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Non-conformity')])]
    public function store(SaveNcrRequest $request, NcrService $service): JsonResponse
    {
        Gate::authorize('create', NcrDetail::class);

        return $this->createdResponse(new NcrResource($service->create($request->validated(), $this->userId())), $this->message('ncr_saved'));
    }

    #[OA\Put(path: '/api/v1/qmc/ncrs/{id}/details', operationId: 'qmcNcrsUpdateDetails', summary: 'Change the details of an open non-conformity', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Non-conformity')])]
    public function updateDetails(SaveNcrRequest $request, string $id, NcrService $service): JsonResponse
    {
        Gate::authorize('create', NcrDetail::class);

        return $this->successResponse(new NcrResource($service->updateDetails($id, $request->validated())), $this->message('ncr_saved'));
    }

    #[OA\Post(path: '/api/v1/qmc/ncrs/{id}/containment', operationId: 'qmcNcrsContainment', summary: 'Apply the containment (quarantine, rework, scrap, use as is, return to supplier)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Non-conformity')])]
    public function containment(ContainmentRequest $request, string $id, NcrService $service): JsonResponse
    {
        Gate::authorize('create', NcrDetail::class);

        return $this->successResponse(new NcrResource($service->containment($id, $request->validated())), $this->message('ncr_contained'));
    }

    #[OA\Post(path: '/api/v1/qmc/ncrs/{id}/escalate-to-8d', operationId: 'qmcNcrsEscalate', summary: 'Open the 8D report of a non-conformity (the active one is returned when it exists)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: '8D report')])]
    public function escalate(SaveEightDRequest $request, string $id, NcrService $service): JsonResponse
    {
        Gate::authorize('create', NcrDetail::class);

        return $this->createdResponse(new EightDResource($service->escalateToEightD($id, $request->validated(), $this->userId())), $this->message('eight_d_opened'));
    }
}
