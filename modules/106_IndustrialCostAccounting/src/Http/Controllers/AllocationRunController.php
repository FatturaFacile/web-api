<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\IndustrialCostAccounting\Application\Commands\ExecuteStepDownCostCenterAllocationCommand;
use Modules\IndustrialCostAccounting\Application\Handlers\ExecuteStepDownCostCenterAllocationHandler;
use Modules\IndustrialCostAccounting\Application\Queries\IndustrialCostQueries;
use Modules\IndustrialCostAccounting\Application\Services\StandardVsActualVarianceService;
use Modules\IndustrialCostAccounting\Domain\Enums\AccountingStandard;
use Modules\IndustrialCostAccounting\Domain\Enums\AllocationMethod;
use Modules\IndustrialCostAccounting\Http\Controllers\Concerns\InteractsWithIndustrialCosting;
use Modules\IndustrialCostAccounting\Http\Requests\RunAllocationRequest;
use Modules\IndustrialCostAccounting\Http\Resources\AllocationRunResource;
use OpenApi\Attributes as OA;

/**
 * BAB allocation runs (simulation and period close), the BAB sheet, the analytical journal, the Sankey cost flows and the variance dashboard.
 */
final class AllocationRunController extends Controller
{
    use ApiResponse;
    use InteractsWithIndustrialCosting;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/industrial-accounting/allocation-runs', operationId: 'industrialAllocationRunsIndex', summary: 'Allocation runs by period and status', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Runs')])]
    public function index(IndustrialCostQueries $queries): JsonResponse
    {
        return $this->paged($queries->runs($this->intQuery('period_year'), $this->intQuery('period_month'), $this->stringQuery('status'), $this->perPage()), AllocationRunResource::class);
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/allocation-runs/{id}', operationId: 'industrialAllocationRunsShow', summary: 'An allocation run with the result of every cost center', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Run')])]
    public function show(string $id, IndustrialCostQueries $queries): JsonResponse
    {
        return $this->successResponse(new AllocationRunResource($queries->run($id)), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/allocation-runs/{id}/matrix', operationId: 'industrialAllocationRunsMatrix', summary: 'The BAB sheet of a run', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'BAB matrix')])]
    public function matrix(string $id, IndustrialCostQueries $queries): JsonResponse
    {
        $matrix = $queries->babMatrix($id);

        return $this->successResponse([
            'run' => new AllocationRunResource($matrix['run']),
            'columns' => $matrix['columns'],
            'rows' => $matrix['rows'],
            'transfers' => $matrix['transfers'],
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/allocation-runs/{id}/journal', operationId: 'industrialAllocationRunsJournal', summary: 'Analytical (extra-accounting) journal entries of a run', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Entries')])]
    public function journal(string $id, IndustrialCostQueries $queries): JsonResponse
    {
        return $this->successResponse($queries->run($id)->analytical_journal_entries_json ?? [], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/industrial-accounting/allocation-runs/simulate', operationId: 'industrialAllocationRunsSimulate', summary: 'Simulate the BAB run of a period', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Simulated run')])]
    public function simulate(RunAllocationRequest $request, ExecuteStepDownCostCenterAllocationHandler $handler): JsonResponse
    {
        return $this->successResponse(new AllocationRunResource($handler->handle($this->command($request, ExecuteStepDownCostCenterAllocationCommand::SIMULATE))), $this->message('simulated'));
    }

    #[OA\Post(path: '/api/v1/industrial-accounting/allocation-runs/close', operationId: 'industrialAllocationRunsClose', summary: 'Close the period and post the analytical entries', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 201, description: 'Closed run')])]
    public function close(RunAllocationRequest $request, ExecuteStepDownCostCenterAllocationHandler $handler): JsonResponse
    {
        return $this->createdResponse(new AllocationRunResource($handler->handle($this->command($request, ExecuteStepDownCostCenterAllocationCommand::COMMIT))), $this->message('closed'));
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/cost-flows', operationId: 'industrialCostFlowsSankey', summary: 'Sankey graph of the cost flows (nodes and links)', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Sankey')])]
    public function sankey(IndustrialCostQueries $queries): JsonResponse
    {
        return $this->successResponse($queries->sankey($this->stringQuery('run_id'), $this->intQuery('period_year'), $this->intQuery('period_month')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/industrial-accounting/variances', operationId: 'industrialVariancesShow', summary: 'Standard versus actual variances of a run', security: self::SECURITY, tags: ['IndustrialCostAccounting'], responses: [new OA\Response(response: 200, description: 'Variances')])]
    public function variances(StandardVsActualVarianceService $service): JsonResponse
    {
        return $this->successResponse($service->forRun($this->stringQuery('run_id'), $this->intQuery('period_year'), $this->intQuery('period_month')), $this->message('loaded'));
    }

    private function command(RunAllocationRequest $request, string $mode): ExecuteStepDownCostCenterAllocationCommand
    {
        $data = $request->validated();
        $hours = [];

        foreach ($data['hours'] ?? [] as $row) {
            $hours[$row['cost_center_id']] = ['actual_hours' => $row['actual_hours'] ?? null, 'standard_hours_allowed' => $row['standard_hours_allowed'] ?? null];
        }

        return new ExecuteStepDownCostCenterAllocationCommand(
            (int) $data['period_year'],
            (int) $data['period_month'],
            AccountingStandard::from($data['accounting_standard']),
            AllocationMethod::from($data['allocation_method']),
            $mode,
            (bool) ($data['collect_from_erp'] ?? true),
            $hours,
            $this->userId(),
        );
    }
}
