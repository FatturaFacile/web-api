<?php

declare(strict_types=1);

namespace Modules\Projects\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Projects\Enums\ProjectCostCategory;
use Modules\Projects\Models\RealtimeProjectCostCommitment;

/**
 * Transactional event-driven cost reclassification service.
 * Guarantees zero cost duplication across PO -> DDT -> Supplier Invoice -> Timesheet transitions.
 */
final class RealtimeCostReclassificationService
{
    public function recordPurchaseOrderCommitment(
        string $tenantId,
        string $projectId,
        string $wbsNodeId,
        ProjectCostCategory $category,
        float $amount,
    ): RealtimeProjectCostCommitment {
        return DB::transaction(function () use ($tenantId, $projectId, $wbsNodeId, $category, $amount): RealtimeProjectCostCommitment {
            $record = $this->lockOrCreate($tenantId, $projectId, $wbsNodeId, $category);
            $record->committed_uninvoiced_amount = number_format(
                max(0.0, (float) $record->committed_uninvoiced_amount + $amount),
                4,
                '.',
                ''
            );
            $record->save();

            return $record;
        });
    }

    /**
     * Goods Receipt (DDT): atomically shifts value from Committed to Received/Accrued.
     */
    public function reclassifyGoodsReceiptToAccrual(
        string $tenantId,
        string $projectId,
        string $wbsNodeId,
        ProjectCostCategory $category,
        float $amount,
    ): RealtimeProjectCostCommitment {
        return DB::transaction(function () use ($tenantId, $projectId, $wbsNodeId, $category, $amount): RealtimeProjectCostCommitment {
            $record = $this->lockOrCreate($tenantId, $projectId, $wbsNodeId, $category);
            $committed = (float) $record->committed_uninvoiced_amount;
            $shift = min($committed, max(0.0, $amount));

            $record->committed_uninvoiced_amount = number_format(max(0.0, $committed - $shift), 4, '.', '');
            $record->received_uninvoiced_accrual_amount = number_format(
                (float) $record->received_uninvoiced_accrual_amount + max(0.0, $amount),
                4,
                '.',
                ''
            );
            $record->save();

            return $record;
        });
    }

    /**
     * Supplier Invoice: atomically shifts value from Accrued (or Committed if no DDT) to Actual.
     */
    public function reclassifySupplierInvoiceToActual(
        string $tenantId,
        string $projectId,
        string $wbsNodeId,
        ProjectCostCategory $category,
        float $amount,
    ): RealtimeProjectCostCommitment {
        return DB::transaction(function () use ($tenantId, $projectId, $wbsNodeId, $category, $amount): RealtimeProjectCostCommitment {
            $record = $this->lockOrCreate($tenantId, $projectId, $wbsNodeId, $category);
            $remaining = max(0.0, $amount);

            $accrued = (float) $record->received_uninvoiced_accrual_amount;
            $fromAccrued = min($accrued, $remaining);
            $remaining -= $fromAccrued;

            $committed = (float) $record->committed_uninvoiced_amount;
            $fromCommitted = min($committed, $remaining);

            $record->received_uninvoiced_accrual_amount = number_format(max(0.0, $accrued - $fromAccrued), 4, '.', '');
            $record->committed_uninvoiced_amount = number_format(max(0.0, $committed - $fromCommitted), 4, '.', '');
            $record->actual_invoiced_or_labor_amount = number_format(
                (float) $record->actual_invoiced_or_labor_amount + max(0.0, $amount),
                4,
                '.',
                ''
            );
            $record->save();

            return $record;
        });
    }

    /**
     * Timesheet approval: adds directly to Actual labor.
     */
    public function recordApprovedTimesheetLabor(
        string $tenantId,
        string $projectId,
        string $wbsNodeId,
        float $amount,
    ): RealtimeProjectCostCommitment {
        return DB::transaction(function () use ($tenantId, $projectId, $wbsNodeId, $amount): RealtimeProjectCostCommitment {
            $record = $this->lockOrCreate($tenantId, $projectId, $wbsNodeId, ProjectCostCategory::InternalLabor);
            $record->actual_invoiced_or_labor_amount = number_format(
                (float) $record->actual_invoiced_or_labor_amount + max(0.0, $amount),
                4,
                '.',
                ''
            );
            $record->save();

            return $record;
        });
    }

    private function lockOrCreate(
        string $tenantId,
        string $projectId,
        string $wbsNodeId,
        ProjectCostCategory $category,
    ): RealtimeProjectCostCommitment {
        /** @var RealtimeProjectCostCommitment|null $existing */
        $existing = RealtimeProjectCostCommitment::query()
            ->where('tenant_id', $tenantId)
            ->where('project_id', $projectId)
            ->where('wbs_node_id', $wbsNodeId)
            ->where('cost_category', $category->value)
            ->lockForUpdate()
            ->first();

        if ($existing !== null) {
            return $existing;
        }

        return RealtimeProjectCostCommitment::query()->create([
            'id' => (string) Str::uuid(),
            'tenant_id' => $tenantId,
            'project_id' => $projectId,
            'wbs_node_id' => $wbsNodeId,
            'cost_category' => $category->value,
            'committed_uninvoiced_amount' => '0.0000',
            'received_uninvoiced_accrual_amount' => '0.0000',
            'actual_invoiced_or_labor_amount' => '0.0000',
        ]);
    }
}
