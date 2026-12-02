<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\JobCostAllocation\Application\Commands\ConsolidateMonthlyAllocationRunCommand;
use Modules\JobCostAllocation\Application\Commands\ExecuteWhatIfAllocationSimulationCommand;
use Modules\JobCostAllocation\Application\Commands\ReverseAllocationRunCommand;
use Modules\JobCostAllocation\Application\Handlers\AllocationRunHandler;
use Modules\JobCostAllocation\Application\Queries\GetWhatIfSimulationPreviewQuery;
use Modules\JobCostAllocation\Application\Queries\JobCostReadModel;
use Modules\JobCostAllocation\Http\Requests\ConsolidateRunRequest;
use Modules\JobCostAllocation\Http\Requests\ReportFilterRequest;
use Modules\JobCostAllocation\Http\Requests\ReverseRunRequest;
use Modules\JobCostAllocation\Http\Requests\SimulateRunRequest;
use Modules\JobCostAllocation\Http\Resources\PostingResource;
use Modules\JobCostAllocation\Http\Resources\ReconciliationResource;
use Modules\JobCostAllocation\Http\Resources\RunResource;
use Modules\JobCostAllocation\Models\JobCostAllocationRun;
use OpenApi\Attributes as OA;

/**
 * Monthly allocation runs: what-if simulation, consolidation into immutable postings and reversal.
 */
final class RunController extends Controller
{
    use ApiResponse;
    use InteractsWithJobCostAllocation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/job-cost-allocation/runs', operationId: 'jobCostRunsIndex', summary: 'Allocation runs', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Runs')])]
    public function index(ReportFilterRequest $request, JobCostReadModel $read): JsonResponse
    {
        Gate::authorize('viewAny', JobCostAllocationRun::class);

        return $this->paged($read->runs($request->validated(), $this->perPage()), RunResource::class);
    }

    #[OA\Post(path: '/api/v1/job-cost-allocation/runs/simulate', operationId: 'jobCostRunsSimulate', summary: 'Run the monthly allocation as a what-if simulation', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 201, description: 'Simulation with its preview')])]
    public function simulate(SimulateRunRequest $request, AllocationRunHandler $handler): JsonResponse
    {
        Gate::authorize('create', JobCostAllocationRun::class);
        $data = $request->validated();

        $run = $handler->simulate(new ExecuteWhatIfAllocationSimulationCommand((int) $data['year'], (int) $data['month'], $data['notes'] ?? null, $this->userId()));

        return $this->createdResponse(new RunResource($run), $this->message('simulation_done'));
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/runs/{id}', operationId: 'jobCostRunsShow', summary: 'An allocation run with its preview', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Run')])]
    public function show(string $id, JobCostReadModel $read): JsonResponse
    {
        $run = $read->run($id);
        Gate::authorize('view', $run);

        return $this->successResponse(new RunResource($run), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/runs/{id}/preview', operationId: 'jobCostRunsPreview', summary: 'Pool x job matrix, margins and Sankey payload of a run', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(string $id, JobCostReadModel $read, GetWhatIfSimulationPreviewQuery $query): JsonResponse
    {
        Gate::authorize('view', $read->run($id));

        return $this->successResponse($query->execute($id), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/runs/{id}/reconciliation', operationId: 'jobCostRunsReconciliation', summary: 'Payroll hours against job hours of a consolidated run', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Reconciliation lines')])]
    public function reconciliation(string $id, JobCostReadModel $read): JsonResponse
    {
        Gate::authorize('view', $read->run($id));

        return $this->successResponse(ReconciliationResource::collection($read->reconciliation($id)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/job-cost-allocation/runs/{id}/postings', operationId: 'jobCostRunsPostings', summary: 'Immutable postings of a consolidated run', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Postings')])]
    public function postings(string $id, JobCostReadModel $read): JsonResponse
    {
        Gate::authorize('view', $read->run($id));

        return $this->successResponse(PostingResource::collection($read->postings($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/job-cost-allocation/runs/{id}/consolidate', operationId: 'jobCostRunsConsolidate', summary: 'Consolidate a simulated run into immutable postings', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Consolidated run')])]
    public function consolidate(ConsolidateRunRequest $request, string $id, JobCostReadModel $read, AllocationRunHandler $handler): JsonResponse
    {
        Gate::authorize('update', $read->run($id));

        $run = $handler->consolidate(new ConsolidateMonthlyAllocationRunCommand($id, $this->userId()));

        return $this->successResponse(new RunResource($run), $this->message('run_consolidated'));
    }

    #[OA\Post(path: '/api/v1/job-cost-allocation/runs/{id}/reverse', operationId: 'jobCostRunsReverse', summary: 'Reverse a consolidated run with opposite postings', security: self::SECURITY, tags: ['Job cost allocation'], responses: [new OA\Response(response: 200, description: 'Reversed run')])]
    public function reverse(ReverseRunRequest $request, string $id, JobCostReadModel $read, AllocationRunHandler $handler): JsonResponse
    {
        Gate::authorize('update', $read->run($id));

        $run = $handler->reverse(new ReverseAllocationRunCommand($id, (string) $request->validated('reason'), $this->userId()));

        return $this->successResponse(new RunResource($run), $this->message('run_reversed'));
    }
}
