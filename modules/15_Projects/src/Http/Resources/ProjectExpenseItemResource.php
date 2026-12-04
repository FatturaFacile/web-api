<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Projects\Models\ProjectExpenseItem;

/**
 * API representation of a line of a project expense report (schema ProjectsExpenseItem).
 *
 * @mixin ProjectExpenseItem
 */
final class ProjectExpenseItemResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var ProjectExpenseItem $item */
        $item = $this->resource;

        return [
            'id' => $item->id,
            'expense_report_id' => $item->expense_report_id,
            'expense_date' => $item->expense_date->toDateString(),
            'project_id' => $item->project_id,
            'wbs_node_id' => $item->wbs_node_id,
            'category_code' => $item->category_code,
            'description' => $item->description,
            'amount' => (string) $item->amount,
            'currency' => $item->currency,
            'exchange_rate' => (string) $item->exchange_rate,
            'vat_rate' => (string) $item->vat_rate,
            'vat_amount' => (string) $item->vat_amount,
            'is_billable' => $item->is_billable,
            'is_reimbursable' => $item->is_reimbursable,
            'mileage_km' => $item->mileage_km === null ? null : (string) $item->mileage_km,
            'mileage_rate' => $item->mileage_rate === null ? null : (string) $item->mileage_rate,
            'receipt_path' => $item->receipt_path,
            'receipt_name' => $item->receipt_original_name,
            'receipt_url' => $item->receipt_path === null ? null : url("/api/v1/projects/expenses/reports/{$item->expense_report_id}/items/{$item->id}/receipt"),
            'billing_status' => $item->billing_status,
        ];
    }
}
