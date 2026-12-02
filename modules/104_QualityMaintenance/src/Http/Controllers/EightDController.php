<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\QualityMaintenance\Http\Controllers\Concerns\InteractsWithQmc;
use Modules\QualityMaintenance\Http\Requests\ActionRequest;
use Modules\QualityMaintenance\Http\Requests\CloseEightDRequest;
use Modules\QualityMaintenance\Http\Requests\CompleteEightDActionRequest;
use Modules\QualityMaintenance\Http\Requests\FilterRequest;
use Modules\QualityMaintenance\Http\Requests\ReasonRequest;
use Modules\QualityMaintenance\Http\Requests\SaveEightDActionRequest;
use Modules\QualityMaintenance\Http\Requests\SaveEightDDisciplineRequest;
use Modules\QualityMaintenance\Http\Requests\SaveEightDRequest;
use Modules\QualityMaintenance\Http\Requests\VerifyEightDEffectivenessRequest;
use Modules\QualityMaintenance\Http\Resources\EightDActionResource;
use Modules\QualityMaintenance\Http\Resources\EightDResource;
use Modules\QualityMaintenance\Models\EightDAction;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Services\EightDService;
use OpenApi\Attributes as OA;

/**
 * 8D problem solving reports.
 */
final class EightDController extends Controller
{
    use ApiResponse;
    use InteractsWithQmc;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/qmc/eight-d', operationId: 'qmcEightDIndex', summary: '8D reports', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: 'Paginated 8D reports')])]
    public function index(FilterRequest $request, EightDService $service): JsonResponse
    {
        Gate::authorize('viewAny', EightDReport::class);

        return $this->paged($service->paginate($request->validated(), $this->perPage()), EightDResource::class);
    }

    #[OA\Get(path: '/api/v1/qmc/eight-d/{id}', operationId: 'qmcEightDShow', summary: 'An 8D report with its actions and non-conformities', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D report')])]
    public function show(string $id, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('view', $report);

        return $this->successResponse(new EightDResource($report), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/qmc/eight-d', operationId: 'qmcEightDStore', summary: 'Open an 8D report from non-conformities or standalone', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: '8D report')])]
    public function store(SaveEightDRequest $request, EightDService $service): JsonResponse
    {
        Gate::authorize('create', EightDReport::class);

        return $this->createdResponse(new EightDResource($service->create($request->validated(), $this->userId())), $this->message('eight_d_opened'));
    }

    #[OA\Put(path: '/api/v1/qmc/eight-d/{id}', operationId: 'qmcEightDUpdate', summary: 'Change the header of an active 8D report', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D report')])]
    public function update(SaveEightDRequest $request, string $id, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);

        return $this->successResponse(new EightDResource($service->update($report, $request->validated())), $this->message('eight_d_saved'));
    }

    #[OA\Put(path: '/api/v1/qmc/eight-d/{id}/disciplines/{n}', operationId: 'qmcEightDSaveDiscipline', summary: 'Save the data of discipline D1..D8', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D report')])]
    public function saveDiscipline(SaveEightDDisciplineRequest $request, string $id, int $n, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);

        return $this->successResponse(new EightDResource($service->saveDiscipline($report, $n, $request->validated())), $this->message('eight_d_saved'));
    }

    #[OA\Post(path: '/api/v1/qmc/eight-d/{id}/advance', operationId: 'qmcEightDAdvance', summary: 'Advance to the next discipline when the current one is complete', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D report')])]
    public function advance(ActionRequest $request, string $id, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);

        return $this->successResponse(new EightDResource($service->advance($report, Gate::allows('approve', $report))), $this->message('eight_d_advanced'));
    }

    #[OA\Post(path: '/api/v1/qmc/eight-d/{id}/actions', operationId: 'qmcEightDAddAction', summary: 'Add a containment, corrective or preventive action', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 201, description: '8D action')])]
    public function addAction(SaveEightDActionRequest $request, string $id, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);

        return $this->createdResponse(new EightDActionResource($service->addAction($report, $request->validated(), $this->userId())), $this->message('eight_d_action_saved'));
    }

    #[OA\Put(path: '/api/v1/qmc/eight-d/{id}/actions/{aid}', operationId: 'qmcEightDUpdateAction', summary: 'Change an open 8D action', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D action')])]
    public function updateAction(SaveEightDActionRequest $request, string $id, string $aid, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);
        $action = EightDAction::query()->where('eight_d_id', $report->id)->findOrFail($aid);

        return $this->successResponse(new EightDActionResource($service->updateAction($report, $action, $request->validated())), $this->message('eight_d_action_saved'));
    }

    #[OA\Post(path: '/api/v1/qmc/eight-d/{id}/actions/{aid}/complete', operationId: 'qmcEightDCompleteAction', summary: 'Complete an 8D action with its evidence', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D action')])]
    public function completeAction(CompleteEightDActionRequest $request, string $id, string $aid, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);
        $action = EightDAction::query()->where('eight_d_id', $report->id)->findOrFail($aid);

        return $this->successResponse(new EightDActionResource($service->completeAction($report, $action, $request->validated(), $this->userId())), $this->message('eight_d_action_completed'));
    }

    #[OA\Post(path: '/api/v1/qmc/eight-d/{id}/verify-effectiveness', operationId: 'qmcEightDVerifyEffectiveness', summary: 'Record the effectiveness check', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D report')])]
    public function verifyEffectiveness(VerifyEightDEffectivenessRequest $request, string $id, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);

        return $this->successResponse(new EightDResource($service->verifyEffectiveness($report, $request->validated(), $this->userId())), $this->message('eight_d_effectiveness_checked'));
    }

    #[OA\Post(path: '/api/v1/qmc/eight-d/{id}/close', operationId: 'qmcEightDClose', summary: 'Sign off and close the 8D report (approvers) and its non-conformities', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D report')])]
    public function close(CloseEightDRequest $request, string $id, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('approve', $report);

        return $this->successResponse(new EightDResource($service->close($report, $request->validated(), $this->userId(), true)), $this->message('eight_d_closed'));
    }

    #[OA\Post(path: '/api/v1/qmc/eight-d/{id}/cancel', operationId: 'qmcEightDCancel', summary: 'Cancel an active 8D report', security: self::SECURITY, tags: ['Quality maintenance'], responses: [new OA\Response(response: 200, description: '8D report')])]
    public function cancel(ReasonRequest $request, string $id, EightDService $service): JsonResponse
    {
        $report = $service->find($id);
        Gate::authorize('update', $report);

        return $this->successResponse(new EightDResource($service->cancel($report, $request->validated()['reason'] ?? null)), $this->message('eight_d_cancelled'));
    }
}
