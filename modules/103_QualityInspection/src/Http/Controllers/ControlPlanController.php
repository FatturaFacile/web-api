<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityInspection\Domain\Enums\ActionKind;
use Modules\QualityInspection\Domain\Enums\ActionStatus;
use Modules\QualityInspection\Domain\Enums\CheckType;
use Modules\QualityInspection\Domain\Enums\EightDDiscipline;
use Modules\QualityInspection\Domain\Enums\EightDStatus;
use Modules\QualityInspection\Domain\Enums\FishboneCategory;
use Modules\QualityInspection\Domain\Enums\InspectionResult;
use Modules\QualityInspection\Domain\Enums\InspectionStatus;
use Modules\QualityInspection\Domain\Enums\NcrDisposition;
use Modules\QualityInspection\Domain\Enums\NcrSeverity;
use Modules\QualityInspection\Domain\Enums\NcrSource;
use Modules\QualityInspection\Domain\Enums\NcrStatus;
use Modules\QualityInspection\Domain\Enums\SamplingMethod;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Domain\Enums\VerificationOutcome;
use Modules\QualityInspection\Domain\Services\AqlSamplingPlan;
use Modules\QualityInspection\Http\Controllers\Concerns\InteractsWithQualityInspection;
use Modules\QualityInspection\Http\Requests\AqlPreviewRequest;
use Modules\QualityInspection\Http\Requests\SaveControlPlanRequest;
use Modules\QualityInspection\Http\Resources\ControlPlanResource;
use Modules\QualityInspection\Models\QiControlPlan;
use Modules\QualityInspection\Services\ControlPlanService;
use OpenApi\Attributes as OA;

/**
 * Quality control plans (stage, sampling method, parameters with tolerances) and the lookups of the module.
 */
final class ControlPlanController extends Controller
{
    use ApiResponse;
    use InteractsWithQualityInspection;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/quality/control-plans', operationId: 'qiControlPlansIndex', summary: 'Control plans (filter by stage, product_id, product_category_id, active, q)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Control plans')])]
    public function index(ControlPlanService $service): JsonResponse
    {
        Gate::authorize('viewAny', QiControlPlan::class);

        return $this->paged($service->paginate($this->filters(), $this->perPage()), ControlPlanResource::class);
    }

    #[OA\Post(path: '/api/v1/quality/control-plans', operationId: 'qiControlPlansStore', summary: 'Create a control plan with its parameters', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 201, description: 'Control plan')])]
    public function store(SaveControlPlanRequest $request, ControlPlanService $service): JsonResponse
    {
        Gate::authorize('create', QiControlPlan::class);

        return $this->createdResponse(new ControlPlanResource($service->create($request->validated())), 'qi.saved');
    }

    #[OA\Get(path: '/api/v1/quality/control-plans/{id}', operationId: 'qiControlPlansShow', summary: 'A control plan with its parameters', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Control plan')])]
    public function show(string $id, ControlPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('view', $plan);

        return $this->successResponse(new ControlPlanResource($plan), 'qi.loaded');
    }

    #[OA\Put(path: '/api/v1/quality/control-plans/{id}', operationId: 'qiControlPlansUpdate', summary: 'Change a control plan (parameters only while no inspection used it)', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Control plan')])]
    public function update(SaveControlPlanRequest $request, string $id, ControlPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('update', $plan);

        return $this->successResponse(new ControlPlanResource($service->update($plan, $request->validated())), 'qi.saved');
    }

    #[OA\Post(path: '/api/v1/quality/control-plans/{id}/new-version', operationId: 'qiControlPlansNewVersion', summary: 'Copy the plan into its next version and deactivate the previous one', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 201, description: 'New version')])]
    public function newVersion(string $id, ControlPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('update', $plan);

        return $this->createdResponse(new ControlPlanResource($service->newVersion($plan)), 'qi.saved');
    }

    #[OA\Delete(path: '/api/v1/quality/control-plans/{id}', operationId: 'qiControlPlansDestroy', summary: 'Delete a control plan that no inspection used', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, ControlPlanService $service): JsonResponse
    {
        $plan = $service->find($id);
        Gate::authorize('delete', $plan);
        $service->delete($plan);

        return $this->successResponse(null, 'qi.deleted');
    }

    #[OA\Get(path: '/api/v1/quality/control-plans-aql', operationId: 'qiAqlPreview', summary: 'ISO 2859-1 single sampling plan for a lot size, AQL and inspection level', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Sampling plan')])]
    public function aql(AqlPreviewRequest $request): JsonResponse
    {
        Gate::authorize('viewAny', QiControlPlan::class);
        $validated = $request->validated();

        return $this->successResponse(AqlSamplingPlan::plan((int) $validated['lot_size'], (float) $validated['aql'], (string) ($validated['level'] ?? 'II')), 'qi.loaded');
    }

    #[OA\Get(path: '/api/v1/quality/inspection-lookups', operationId: 'qiLookups', summary: 'Enumerations of the quality inspection module', security: self::SECURITY, tags: ['Quality inspection'], responses: [new OA\Response(response: 200, description: 'Lookups')])]
    public function lookups(): JsonResponse
    {
        Gate::authorize('viewAny', QiControlPlan::class);

        return $this->successResponse([
            'trigger_stages' => TriggerStage::values(),
            'sampling_methods' => SamplingMethod::values(),
            'check_types' => CheckType::values(),
            'aql_levels' => AqlSamplingPlan::AqlSeries,
            'inspection_levels' => ['I', 'II', 'III'],
            'inspection_statuses' => InspectionStatus::values(),
            'inspection_results' => InspectionResult::values(),
            'ncr_sources' => NcrSource::values(),
            'ncr_severities' => NcrSeverity::values(),
            'ncr_dispositions' => NcrDisposition::values(),
            'ncr_statuses' => NcrStatus::values(),
            'eight_d_statuses' => EightDStatus::values(),
            'eight_d_disciplines' => EightDDiscipline::values(),
            'action_kinds' => ActionKind::values(),
            'action_statuses' => ActionStatus::values(),
            'fishbone_categories' => FishboneCategory::values(),
            'verification_outcomes' => VerificationOutcome::values(),
            'certificate_types' => ['2.1', '3.1'],
        ], 'qi.loaded');
    }
}
