<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\ActionRequest;
use Modules\QualityMaintenance\Http\Requests\CompleteInspectionRequest;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Requests\RecordInspectionResultsRequest;
use Modules\QualityMaintenance\Http\Requests\StartInspectionRequest;
use Modules\QualityMaintenance\Http\Resources\InspectionResource;
use Modules\QualityMaintenance\Http\Resources\NcrResource;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Services\InspectionService;
use Modules\QualityMaintenance\Services\NcrService;
use OpenApi\Attributes as OA;

/**
 * Inspections executed from the inspection plans.
 */
final class InspectionController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/inspections', operationId: 'qmcInspectionsIndex', summary: 'Inspections', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated inspections')])]
    public function index(FilterRequest $request, InspectionService $service): JsonResponse
    {
        Gate::authorize('viewAny', Inspection::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), InspectionResource::class);
    }

    #[OA\Get(path: '/api/v1/qmc/inspections/{id}', operationId: 'qmcInspectionsShow', summary: 'An inspection with its results', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Inspection')])]
    public function show(string $id, InspectionService $service): JsonResponse
    {
        $inspection = $service->find($id);
        Gate::authorize('view', $inspection);

        return $this->successResponse(new InspectionResource($inspection), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/qmc/inspections', operationId: 'qmcInspectionsStore', summary: 'Start an inspection from an active plan', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Inspection with one pending result per characteristic')])]
    public function store(StartInspectionRequest $request, InspectionService $service): JsonResponse
    {
        Gate::authorize('create', Inspection::class);

        return $this->createdResponse(new InspectionResource($service->start($request->validated(), $this->userId())), $this->message('inspection_started'));
    }

    #[OA\Put(path: '/api/v1/qmc/inspections/{id}/results', operationId: 'qmcInspectionsRecordResults', summary: 'Record and evaluate results (idempotent upsert by characteristic)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Inspection')])]
    public function recordResults(RecordInspectionResultsRequest $request, string $id, InspectionService $service): JsonResponse
    {
        $inspection = $service->find($id);
        Gate::authorize('update', $inspection);
        $data = $request->validated();

        return $this->successResponse(new InspectionResource($service->recordResults($inspection, $data['results'], $data['instrument_id'] ?? null, $this->userId())), $this->message('results_recorded'));
    }

    #[OA\Post(path: '/api/v1/qmc/inspections/{id}/complete', operationId: 'qmcInspectionsComplete', summary: 'Complete an inspection (disposition computed; NCR opened when rejected)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Inspection')])]
    public function complete(CompleteInspectionRequest $request, string $id, InspectionService $service): JsonResponse
    {
        $inspection = $service->find($id);
        Gate::authorize('update', $inspection);

        return $this->successResponse(new InspectionResource($service->complete($inspection, $request->validated(), $this->userId(), Gate::allows('approve', $inspection))), $this->message('inspection_completed'));
    }

    #[OA\Post(path: '/api/v1/qmc/inspections/{id}/ncr', operationId: 'qmcInspectionsRaiseNcr', summary: 'Open (or return) the non-conformity of a completed inspection', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Non-conformity')])]
    public function raiseNcr(ActionRequest $request, string $id, InspectionService $service, NcrService $ncrs): JsonResponse
    {
        $inspection = $service->find($id);
        Gate::authorize('update', $inspection);
        $ncr = $service->createNcr($inspection, $this->userId());

        return $this->successResponse(new NcrResource($ncrs->show((string) $ncr->id)), $this->message('ncr_raised'));
    }
}
