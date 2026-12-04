<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\GroupConsolidation\Application\Commands\ExecuteMultiCurrencyGroupConsolidationCommand;
use Modules\GroupConsolidation\Application\Commands\FinalizeConsolidationPerimeterCommand;
use Modules\GroupConsolidation\Application\Commands\ReopenConsolidationPerimeterCommand;
use Modules\GroupConsolidation\Application\Handlers\ExecuteMultiCurrencyGroupConsolidationHandler;
use Modules\GroupConsolidation\Application\Handlers\FinalizeConsolidationPerimeterHandler;
use Modules\GroupConsolidation\Application\Queries\ConsolidationQueries;
use Modules\GroupConsolidation\Application\Services\PerimeterService;
use Modules\GroupConsolidation\Application\Services\ValidationService;
use Modules\GroupConsolidation\Http\Controllers\Concerns\InteractsWithGroupConsolidation;
use Modules\GroupConsolidation\Http\Requests\ExecuteConsolidationRequest;
use Modules\GroupConsolidation\Http\Requests\SavePerimeterRequest;
use Modules\GroupConsolidation\Http\Resources\PerimeterResource;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use OpenApi\Attributes as OA;

/**
 * Consolidation perimeters: CRUD, the pre-run validation, the run, finalization and the audit trail.
 */
final class PerimeterController extends Controller
{
    use ApiResponse;
    use InteractsWithGroupConsolidation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters', operationId: 'groupConsolidationPerimetersIndex', summary: 'Consolidation perimeters of the company', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Perimeters')])]
    public function index(Request $request, PerimeterService $service): JsonResponse
    {
        Gate::authorize('viewAny', ConsPerimeter::class);

        $year = $request->query('fiscal_year');

        return $this->paged($service->paginate($request->query('status') !== null ? (string) $request->query('status') : null, $year !== null ? (int) $year : null, $this->perPage()), PerimeterResource::class);
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters', operationId: 'groupConsolidationPerimetersStore', summary: 'Create a consolidation perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 201, description: 'Perimeter')])]
    public function store(SavePerimeterRequest $request, PerimeterService $service): JsonResponse
    {
        Gate::authorize('create', ConsPerimeter::class);

        return $this->createdResponse(new PerimeterResource($service->create($request->validated(), $this->userId())), $this->message('perimeter_saved'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}', operationId: 'groupConsolidationPerimetersShow', summary: 'A consolidation perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Perimeter')])]
    public function show(string $id, PerimeterService $service): JsonResponse
    {
        $perimeter = $service->find($id);
        Gate::authorize('view', $perimeter);

        return $this->successResponse(new PerimeterResource($perimeter), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/group-consolidation/perimeters/{id}', operationId: 'groupConsolidationPerimetersUpdate', summary: 'Change a consolidation perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Perimeter')])]
    public function update(SavePerimeterRequest $request, string $id, PerimeterService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new PerimeterResource($service->update($id, $request->validated(), $this->userId())), $this->message('perimeter_saved'));
    }

    #[OA\Delete(path: '/api/v1/group-consolidation/perimeters/{id}', operationId: 'groupConsolidationPerimetersDestroy', summary: 'Delete a consolidation perimeter that is not finalized', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, PerimeterService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id, $this->userId());

        return $this->successResponse(null, $this->message('perimeter_deleted'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/validation', operationId: 'groupConsolidationPerimetersValidation', summary: 'Pre-run checks of the consolidation wizard', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Checks')])]
    public function validation(string $id, PerimeterService $service, ValidationService $validation): JsonResponse
    {
        $perimeter = $service->find($id);
        Gate::authorize('view', $perimeter);

        return $this->successResponse($validation->check($perimeter), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/execute', operationId: 'groupConsolidationPerimetersExecute', summary: 'Translate and eliminate: run the multi-currency group consolidation', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Run summary')])]
    public function execute(ExecuteConsolidationRequest $request, string $id, PerimeterService $service, ExecuteMultiCurrencyGroupConsolidationHandler $handler): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        if ($request->boolean('finalize')) {
            Gate::authorize('finalize', $service->find($id));
        }

        $result = $handler->handle(new ExecuteMultiCurrencyGroupConsolidationCommand($id, $request->boolean('finalize'), $request->boolean('translate_only'), $this->userId()));

        return $this->successResponse([
            'perimeter' => new PerimeterResource($result['perimeter']),
            'journals_count' => $result['journals_count'],
            'totals' => $result['totals'],
            'warnings' => $result['warnings'],
        ], $this->message('executed'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/finalize', operationId: 'groupConsolidationPerimetersFinalize', summary: 'Finalize an executed perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Perimeter')])]
    public function finalize(ExecuteConsolidationRequest $request, string $id, PerimeterService $service, FinalizeConsolidationPerimeterHandler $handler): JsonResponse
    {
        Gate::authorize('finalize', $service->find($id));

        return $this->successResponse(new PerimeterResource($handler->finalize(new FinalizeConsolidationPerimeterCommand($id, $request->boolean('force'), $this->userId()))), $this->message('finalized'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/reopen', operationId: 'groupConsolidationPerimetersReopen', summary: 'Reopen a finalized perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Perimeter')])]
    public function reopen(string $id, PerimeterService $service, FinalizeConsolidationPerimeterHandler $handler): JsonResponse
    {
        Gate::authorize('finalize', $service->find($id));

        return $this->successResponse(new PerimeterResource($handler->reopen(new ReopenConsolidationPerimeterCommand($id, $this->userId()))), $this->message('reopened'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/audit-trail', operationId: 'groupConsolidationPerimetersAuditTrail', summary: 'Audit trail of a perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Events')])]
    public function auditTrail(string $id, PerimeterService $service, ConsolidationQueries $queries): JsonResponse
    {
        Gate::authorize('view', $service->find($id));

        return $this->successResponse($queries->auditTrail($id), $this->message('loaded'));
    }
}
