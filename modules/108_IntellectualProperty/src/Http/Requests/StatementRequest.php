<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\IntellectualProperty\Http\Requests\Concerns\TenantRules;

/**
 * Preview or generate the royalty statement of an agreement for a period. The sales come from the ERP; the figures reported by the counterparty
 * (licensing out) can replace them.
 */
final class StatementRequest extends FormRequest
{
    use TenantRules;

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
            'agreement_id' => ['required', 'uuid', $this->existsInTenant('ip_licensing_agreements')],
            'period_start' => ['required', 'date'],
            'period_end' => ['required', 'date', 'after_or_equal:period_start'],
            'gross_sales_amount' => ['nullable', 'numeric', 'min:0'],
            'returns' => ['nullable', 'numeric', 'min:0'],
            'unconditional_discounts' => ['nullable', 'numeric', 'min:0'],
            'freight' => ['nullable', 'numeric', 'min:0'],
            'units_sold' => ['nullable', 'numeric'],
        ];
    }
}
