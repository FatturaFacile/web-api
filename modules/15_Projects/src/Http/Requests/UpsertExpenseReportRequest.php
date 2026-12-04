<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use App\Http\Requests\Concerns\TenantScopedRules;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Projects\Models\ProjectExpenseItem;
use OpenApi\Attributes as OA;

/**
 * A project expense report with its lines. Lines of category MILEAGE state kilometres (and optionally the rate) instead
 * of an amount; the server prices them.
 */
#[OA\Schema(
    schema: 'ProjectsUpsertExpenseReportRequest',
    required: ['title', 'period_start', 'period_end', 'currency', 'items'],
    properties: [
        new OA\Property(property: 'title', type: 'string', maxLength: 200),
        new OA\Property(property: 'period_start', type: 'string', format: 'date'),
        new OA\Property(property: 'period_end', type: 'string', format: 'date'),
        new OA\Property(property: 'currency', type: 'string', enum: ['CHF', 'EUR']),
        new OA\Property(property: 'items', type: 'array', items: new OA\Items(type: 'object')),
    ]
)]
final class UpsertExpenseReportRequest extends FormRequest
{
    use TenantScopedRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'title' => ['required', 'string', 'max:200'],
            'period_start' => ['required', 'date_format:Y-m-d'],
            'period_end' => ['required', 'date_format:Y-m-d', 'after_or_equal:period_start'],
            'currency' => ['required', 'string', Rule::in((array) config('project_timesheets.expenses.currencies', ['CHF', 'EUR']))],
            'items' => ['present', 'array', 'max:200'],
            'items.*.id' => ['nullable', 'uuid'],
            'items.*.expense_date' => ['required', 'date_format:Y-m-d'],
            'items.*.project_id' => ['required', 'uuid', $this->tenantOwns('projects')],
            'items.*.wbs_node_id' => ['nullable', 'uuid', $this->tenantOwns('project_wbs_nodes')],
            'items.*.category_code' => ['required', 'string', Rule::in(ProjectExpenseItem::Categories)],
            'items.*.description' => ['required', 'string', 'max:500'],
            'items.*.amount' => ['nullable', 'numeric', 'gt:0', 'max:9999999999'],
            'items.*.currency' => ['nullable', 'string', Rule::in((array) config('project_timesheets.expenses.currencies', ['CHF', 'EUR']))],
            'items.*.exchange_rate' => ['nullable', 'numeric', 'gt:0', 'max:99999'],
            'items.*.vat_rate' => ['nullable', 'numeric', 'gte:0', 'max:100'],
            'items.*.is_billable' => ['sometimes', 'boolean'],
            'items.*.is_reimbursable' => ['sometimes', 'boolean'],
            'items.*.mileage_km' => ['nullable', 'numeric', 'gt:0', 'max:100000'],
            'items.*.mileage_rate' => ['nullable', 'numeric', 'gt:0', 'max:1000'],
        ];
    }
}
