<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Projects\Models\ProjectExpenseReport;

/**
 * API representation of a project expense report with its lines (schema ProjectsExpenseReport).
 *
 * @mixin ProjectExpenseReport
 */
final class ProjectExpenseReportResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var ProjectExpenseReport $report */
        $report = $this->resource;

        return [
            'id' => $report->id,
            'employee_id' => $report->employee_id,
            'employee_name' => $report->employee?->name,
            'title' => $report->title,
            'period_start' => $report->period_start->toDateString(),
            'period_end' => $report->period_end->toDateString(),
            'currency' => $report->currency,
            'total_amount' => (string) $report->total_amount,
            'billable_amount' => (string) $report->billable_amount,
            'reimbursable_amount' => (string) $report->reimbursable_amount,
            'status' => $report->status,
            'rejection_reason' => $report->rejection_reason,
            'submitted_at' => $report->submitted_at?->toIso8601String(),
            'approved_at' => $report->approved_at?->toIso8601String(),
            'paid_at' => $report->paid_at?->toIso8601String(),
            'is_editable' => $report->isEditable(),
            'items' => ProjectExpenseItemResource::collection($report->items)->resolve($request),
        ];
    }
}
