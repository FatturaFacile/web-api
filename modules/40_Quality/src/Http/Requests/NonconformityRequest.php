<?php

declare(strict_types=1);

namespace Modules\Quality\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Modules\Quality\Models\QmsNonconformity;

/**
 * Raising (POST) or editing (PUT) a non-conformity: the record, its links to partners, products, lots and orders of the
 * company, the containment and the cost of non-quality. Source, detection date and the manufacturing reference are
 * fixed at creation.
 */
final class NonconformityRequest extends QualityFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'title' => ['required', 'string', 'max:190'],
            'description' => ['nullable', 'string', 'max:4000'],
            'severity' => ['nullable', Rule::in(QmsNonconformity::Severities)],
            'priority' => ['nullable', Rule::in(QmsNonconformity::Priorities)],
            'department' => ['nullable', 'string', 'max:120'],
            'due_date' => ['nullable', 'date_format:Y-m-d'],
            'owner_id' => ['nullable', 'uuid', $this->member()],
            'contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')],
            'product_id' => ['nullable', 'uuid', $this->ownEntity('products')],
            'stock_lot_id' => ['nullable', 'uuid', $this->ownEntity('stock_lots')],
            'lot_number' => ['nullable', 'string', 'max:80'],
            'purchase_order_id' => ['nullable', 'uuid', $this->ownEntity('purchase_orders')],
            'sales_order_id' => ['nullable', 'uuid', $this->ownEntity('sales_orders')],
            'production_order_id' => ['nullable', 'uuid', $this->ownEntity('mfg_production_orders')],
            'inspection_plan_id' => ['nullable', 'uuid', $this->ownEntity('mfg_quality_plans')],
            'containment_action' => ['nullable', 'string', 'max:4000'],
            'containment_type' => ['nullable', Rule::in(QmsNonconformity::ContainmentTypes)],
            'affected_quantity' => ['nullable', 'numeric', 'min:0', 'max:99999999999'],
            'blocked_quantity' => ['nullable', 'numeric', 'min:0', 'max:99999999999'],
            'non_quality_cost' => ['nullable', 'numeric', 'min:0', 'max:99999999999'],
            'cost_currency' => ['nullable', 'string', 'size:3'],
        ]);

        if ($this->isMethod('PUT')) {
            $rules['root_cause'] = ['sometimes', 'nullable', 'string', 'max:4000'];

            return $rules;
        }

        return $rules + [
            'source' => ['required', Rule::in(QmsNonconformity::Sources)],
            'detected_at' => ['nullable', 'date_format:Y-m-d'],
            'mfg_non_conformance_id' => ['nullable', 'uuid'],
        ];
    }

    /**
     * A row of a company table that has no soft deletes.
     */
    private function ownEntity(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId());
    }
}
