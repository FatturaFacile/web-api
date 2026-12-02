<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\ActionRequest;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Requests\SaveInspectionPlanRequest;
use Modules\QualityMaintenance\Http\Resources\InspectionPlanResource;
use Modules\QualityMaintenance\Models\InspectionPlan;
use Modules\QualityMaintenance\Services\InspectionPlanService;
use OpenApi\Attributes as OA;

/**
 * Versioned inspection plans (control plans).
 */
final class InspectionPlanController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/inspection-plans', operationId: 'qmcInspectionPlansIndex', summary: 'Inspection plans', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated inspection plans')])]
    public function index(FilterRequest $request, InspectionPlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', InspectionPlan::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), InspectionPlanResource::class);
    }

    #[OA\Get(path: '/api/v1/qmc/inspection-plans/{id}', operationId: 'qmcInspectionPlansShow', summary: 'An inspection plan with its characteristics', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Inspection plan')])]
    public function show(string $id, InspectionPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('view', $plan);

        return $this->successResponse(new InspectionPlanResource($plan), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/qmc/inspection-plans', operationId: 'qmcInspectionPlansStore', summary: 'Create a draft inspection plan', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'Inspection plan')])]
    public function store(SaveInspectionPlanRequest $request, InspectionPlanService $service): JsonResponse
    {
        Gate::authorize('create', InspectionPlan::class);

        return $this->createdResponse(new InspectionPlanResource($service->create($request->validated(), $this->userId())), $this->message('plan_saved'));
    }

    #[OA\Put(path: '/api/v1/qmc/inspection-plans/{id}', operationId: 'qmcInspectionPlansUpdate', summary: 'Change a draft (or never used) inspection plan', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Inspection plan')])]
    public function update(SaveInspectionPlanRequest $request, string $id, InspectionPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('update', $plan);

        return $this->successResponse(new InspectionPlanResource($service->update($plan, $request->validated())), $this->message('plan_saved'));
    }

    #[OA\Delete(path: '/api/v1/qmc/inspection-plans/{id}', operationId: 'qmcInspectionPlansDestroy', summary: 'Delete an inspection plan that was never used', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, InspectionPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('delete', $plan);
        $service->delete($plan);

        return $this->successResponse(null, $this->message('plan_deleted'));
    }

    #[OA\Post(path: '/api/v1/qmc/inspection-plans/{id}/activate', operationId: 'qmcInspectionPlansActivate', summary: 'Activate a draft plan (obsoletes the active revision of the same code)', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Inspection plan')])]
    public function activate(ActionRequest $request, string $id, InspectionPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('update', $plan);

        return $this->successResponse(new InspectionPlanResource($service->activate($plan)), $this->message('plan_activated'));
    }

    #[OA\Post(path: '/api/v1/qmc/inspection-plans/{id}/revisions', operationId: 'qmcInspectionPlansRevise', summary: 'Issue the next revision (active) and obsolete the current one', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: 'New revision')])]
    public function revise(SaveInspectionPlanRequest $request, string $id, InspectionPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('update', $plan);

        return $this->createdResponse(new InspectionPlanResource($service->newRevision($plan, $request->validated(), $this->userId())), $this->message('plan_revised'));
    }
}
