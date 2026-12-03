<?php

declare(strict_types=1);

namespace Modules\Projects\Commands;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Projects\Enums\PoDerogationStatus;
use Modules\Projects\Enums\ProjectCostCategory;
use Modules\Projects\Models\ProjectBaselineBudgetAndRevision;
use Modules\Projects\Models\ProjectBaselineWbsCostLine;
use Modules\Projects\Models\ProjectPoBudgetDerogation;
use Modules\Projects\Models\RealtimeProjectCostCommitment;

final class CheckProjectBudgetAvailabilityOnPurchaseOrderCommand
{
    /**
     * Synchronous budget availability check for Mod 045 Purchase Order creation/update/issuance.
     *
     * @return array{
     *     allowed: bool,
     *     status: string,
     *     authorized_budget: float,
     *     tolerance_limit: float,
     *     current_exposure: float,
     *     projected_exposure: float,
     *     overrun_amount: float,
     *     derogation_id: string|null,
     * }
     */
    public function execute(
        string $tenantId,
        string $projectId,
        string $wbsNodeId,
        string $purchaseOrderId,
        ProjectCostCategory $costCategory,
        float $currentPoAmount,
    ): array {
        return DB::transaction(function () use (
            $tenantId,
            $projectId,
            $wbsNodeId,
            $purchaseOrderId,
            $costCategory,
            $currentPoAmount,
        ): array {
            /** @var ProjectBaselineBudgetAndRevision|null $budget */
            $budget = ProjectBaselineBudgetAndRevision::query()
                ->where('tenant_id', $tenantId)
                ->where('project_id', $projectId)
                ->orderByDesc('version_number')
                ->first();

            $tolerancePct = $budget !== null ? (float) $budget->tolerance_pct : 0.0;

            /** @var ProjectBaselineWbsCostLine|null $line */
            $line = $budget !== null
                ? ProjectBaselineWbsCostLine::query()
                    ->where('tenant_id', $tenantId)
                    ->where('baseline_budget_id', $budget->id)
                    ->where('wbs_node_id', $wbsNodeId)
                    ->where('cost_category', $costCategory->value)
                    ->first()
                : null;

            $authorizedBudget = $line !== null ? (float) $line->revised_budget : 0.0;
            $toleranceLimit = round($authorizedBudget * (1.0 + ($tolerancePct / 100.0)), 4);

            /** @var RealtimeProjectCostCommitment|null $commitment */
            $commitment = RealtimeProjectCostCommitment::query()
                ->where('tenant_id', $tenantId)
                ->where('project_id', $projectId)
                ->where('wbs_node_id', $wbsNodeId)
                ->where('cost_category', $costCategory->value)
                ->first();

            $currentExposure = $commitment !== null ? $commitment->totalExposure() : 0.0;
            $projectedExposure = round($currentExposure + max(0.0, $currentPoAmount), 4);

            if ($projectedExposure <= $toleranceLimit) {
                return [
                    'allowed' => true,
                    'status' => 'approved',
                    'authorized_budget' => $authorizedBudget,
                    'tolerance_limit' => $toleranceLimit,
                    'current_exposure' => $currentExposure,
                    'projected_exposure' => $projectedExposure,
                    'overrun_amount' => 0.0,
                    'derogation_id' => null,
                ];
            }

            $overrunAmount = round($projectedExposure - $toleranceLimit, 4);

            /** @var ProjectPoBudgetDerogation $derogation */
            $derogation = ProjectPoBudgetDerogation::query()->create([
                'id' => (string) Str::uuid(),
                'tenant_id' => $tenantId,
                'project_id' => $projectId,
                'wbs_node_id' => $wbsNodeId,
                'purchase_order_id' => $purchaseOrderId,
                'cost_category' => $costCategory->value,
                'requested_amount' => number_format($currentPoAmount, 4, '.', ''),
                'authorized_budget' => number_format($authorizedBudget, 4, '.', ''),
                'current_exposure' => number_format($currentExposure, 4, '.', ''),
                'overrun_amount' => number_format($overrunAmount, 4, '.', ''),
                'status' => PoDerogationStatus::Pending->value,
            ]);

            return [
                'allowed' => false,
                'status' => 'blocked_budget_overrun',
                'authorized_budget' => $authorizedBudget,
                'tolerance_limit' => $toleranceLimit,
                'current_exposure' => $currentExposure,
                'projected_exposure' => $projectedExposure,
                'overrun_amount' => $overrunAmount,
                'derogation_id' => $derogation->id,
            ];
        });
    }
}
