<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\HumanResources\Models\PayrollReconciliation;

/**
 * The snapshot stored when a payroll month is locked.
 *
 * @mixin PayrollReconciliation
 */
final class PayrollReconciliationLockResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'year' => $this->year,
            'month' => $this->month,
            'status' => $this->status,
            'time_period_closing_id' => $this->time_period_closing_id,
            'locked_at' => $this->locked_at?->toIso8601String(),
            'locked_by' => $this->locked_by,
            'blocking_anomalies' => $this->blocking_count,
            'warning_anomalies' => $this->warning_count,
            'overridden' => $this->override_reason !== null,
            'override_reason' => $this->override_reason,
            'totals' => $this->totals,
            'employees' => count((array) $this->employees),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function with(Request $request): array
    {
        return ['success' => true, 'message' => __('hr_reconciliation.locked'), 'meta' => (object) []];
    }
}
