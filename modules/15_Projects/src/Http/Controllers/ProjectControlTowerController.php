<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Projects\Commands\CalculateProjectEacAndYearEndWipValuationCommand;
use Modules\Projects\Commands\CheckProjectBudgetAvailabilityOnPurchaseOrderCommand;
use Modules\Projects\Enums\PoDerogationStatus;
use Modules\Projects\Enums\ProjectCostCategory;
use Modules\Projects\Models\Project;
use Modules\Projects\Models\ProjectBaselineBudgetAndRevision;
use Modules\Projects\Models\ProjectBaselineWbsCostLine;
use Modules\Projects\Models\ProjectPoBudgetDerogation;
use Modules\Projects\Queries\GetProjectControlTowerQuery;
use Modules\Projects\Queries\GetProjectEarnedValueSCurveQuery;

final class ProjectControlTowerController extends Controller
{
    /**
     * Resolve the project inside the active tenant scope so every action is authorised against it.
     */
    private function project(string $projectId): Project
    {
        return Project::query()->findOrFail($projectId);
    }

    public function controlTower(
        Request $request,
        string $projectId,
        GetProjectControlTowerQuery $query,
    ): JsonResponse {
        $this->authorize('view', $this->project($projectId));

        $tenantId = (string) $request->user()->tenant_id;

        return response()->json([
            'success' => true,
            'message' => 'Project Control Tower loaded',
            'data' => $query->execute($tenantId, $projectId),
        ]);
    }

    public function sCurve(
        Request $request,
        string $projectId,
        GetProjectEarnedValueSCurveQuery $query,
    ): JsonResponse {
        $this->authorize('view', $this->project($projectId));

        $tenantId = (string) $request->user()->tenant_id;

        return response()->json([
            'success' => true,
            'message' => 'Earned Value S-Curve loaded',
            'data' => $query->execute($tenantId, $projectId),
        ]);
    }

    public function runWipValuation(
        Request $request,
        string $projectId,
        CalculateProjectEacAndYearEndWipValuationCommand $command,
    ): JsonResponse {
        $this->authorize('manage', $this->project($projectId));

        $validated = $request->validate([
            'country_code' => ['required', 'string', 'in:CH,IT'],
            'as_of_date' => ['required', 'date'],
            'pv_bcws' => ['required', 'numeric', 'min:0'],
            'ev_bcwp' => ['required', 'numeric', 'min:0'],
            'billed_to_date' => ['nullable', 'numeric', 'min:0'],
            'is_ultra_annual' => ['nullable', 'boolean'],
        ]);

        $tenantId = (string) $request->user()->tenant_id;

        $valuation = $command->execute(
            tenantId: $tenantId,
            projectId: $projectId,
            countryCode: (string) $validated['country_code'],
            asOfDate: (string) $validated['as_of_date'],
            pvBcws: (float) $validated['pv_bcws'],
            evBcwp: (float) $validated['ev_bcwp'],
            billedToDate: (float) ($validated['billed_to_date'] ?? 0.0),
            isUltraAnnual: (bool) ($validated['is_ultra_annual'] ?? true),
        );

        return response()->json([
            'success' => true,
            'message' => 'EAC & WIP valuation completed',
            'data' => $valuation,
        ], 201);
    }

    public function checkPoBudget(
        Request $request,
        string $projectId,
        CheckProjectBudgetAvailabilityOnPurchaseOrderCommand $command,
    ): JsonResponse {
        $this->authorize('view', $this->project($projectId));

        $validated = $request->validate([
            'wbs_node_id' => ['required', 'uuid'],
            'purchase_order_id' => ['required', 'uuid'],
            'cost_category' => ['required', 'string', 'in:Materials,ExternalServices,InternalLabor,Rentals,Travel'],
            'amount' => ['required', 'numeric', 'min:0'],
        ]);

        $tenantId = (string) $request->user()->tenant_id;

        $result = $command->execute(
            tenantId: $tenantId,
            projectId: $projectId,
            wbsNodeId: (string) $validated['wbs_node_id'],
            purchaseOrderId: (string) $validated['purchase_order_id'],
            costCategory: ProjectCostCategory::from((string) $validated['cost_category']),
            currentPoAmount: (float) $validated['amount'],
        );

        return response()->json([
            'success' => $result['allowed'],
            'message' => $result['allowed'] ? 'Budget available' : 'Blocked: budget overrun',
            'data' => $result,
        ], $result['allowed'] ? 200 : 422);
    }

    public function approveDerogation(
        Request $request,
        string $projectId,
        string $derogationId,
    ): JsonResponse {
        $this->authorize('manage', $this->project($projectId));

        $validated = $request->validate([
            'decision_notes' => ['nullable', 'string', 'max:2000'],
        ]);

        $tenantId = (string) $request->user()->tenant_id;

        /** @var ProjectPoBudgetDerogation $derogation */
        $derogation = ProjectPoBudgetDerogation::query()
            ->where('tenant_id', $tenantId)
            ->where('project_id', $projectId)
            ->findOrFail($derogationId);

        $derogation->update([
            'status' => PoDerogationStatus::ApprovedDerogation->value,
            'decided_by' => (string) $request->user()->id,
            'decided_at' => now(),
            'decision_notes' => $validated['decision_notes'] ?? null,
        ]);

        return response()->json([
            'success' => true,
            'message' => 'Extra-budget derogation approved',
            'data' => $derogation->fresh(),
        ]);
    }

    public function convertDerogationToChangeOrder(
        Request $request,
        string $projectId,
        string $derogationId,
    ): JsonResponse {
        $this->authorize('manage', $this->project($projectId));

        $tenantId = (string) $request->user()->tenant_id;

        $derogation = DB::transaction(function () use ($tenantId, $projectId, $derogationId, $request): ProjectPoBudgetDerogation {
            /** @var ProjectPoBudgetDerogation $derogation */
            $derogation = ProjectPoBudgetDerogation::query()
                ->where('tenant_id', $tenantId)
                ->where('project_id', $projectId)
                ->lockForUpdate()
                ->findOrFail($derogationId);

            /** @var ProjectBaselineBudgetAndRevision|null $latestBudget */
            $latestBudget = ProjectBaselineBudgetAndRevision::query()
                ->where('tenant_id', $tenantId)
                ->where('project_id', $projectId)
                ->orderByDesc('version_number')
                ->first();

            if ($latestBudget !== null) {
                $line = ProjectBaselineWbsCostLine::query()
                    ->where('tenant_id', $tenantId)
                    ->where('baseline_budget_id', $latestBudget->id)
                    ->where('wbs_node_id', $derogation->wbs_node_id)
                    ->where('cost_category', $derogation->cost_category->value)
                    ->first();

                if ($line !== null) {
                    $newVariations = (float) $line->approved_variations + (float) $derogation->overrun_amount;
                    $newRevised = (float) $line->total_baseline_cost + $newVariations;
                    $line->update([
                        'approved_variations' => number_format($newVariations, 4, '.', ''),
                        'revised_budget' => number_format($newRevised, 4, '.', ''),
                    ]);
                }
            }

            $changeOrderId = (string) Str::uuid();
            $derogation->update([
                'status' => PoDerogationStatus::ConvertedChangeOrder->value,
                'decided_by' => (string) $request->user()->id,
                'decided_at' => now(),
                'change_order_id' => $changeOrderId,
            ]);

            return $derogation->fresh() ?? $derogation;
        });

        return response()->json([
            'success' => true,
            'message' => 'Derogation converted to Change Order',
            'data' => $derogation,
        ]);
    }

    public function updateWbsEtc(
        Request $request,
        string $projectId,
        string $lineId,
    ): JsonResponse {
        $this->authorize('manage', $this->project($projectId));

        $validated = $request->validate([
            'manual_etc_override' => ['nullable', 'numeric', 'min:0'],
        ]);

        $tenantId = (string) $request->user()->tenant_id;

        /** @var ProjectBaselineWbsCostLine $line */
        $line = ProjectBaselineWbsCostLine::query()
            ->where('tenant_id', $tenantId)
            ->findOrFail($lineId);

        $line->update([
            'manual_etc_override' => $validated['manual_etc_override'] !== null
                ? number_format((float) $validated['manual_etc_override'], 4, '.', '')
                : null,
        ]);

        return response()->json([
            'success' => true,
            'message' => 'WBS ETC override updated',
            'data' => $line->fresh(),
        ]);
    }
}
