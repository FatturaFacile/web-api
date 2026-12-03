<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Refund claim of the Verrechnungssteuer (ESTV form 25), standing alone or linked to a declaration.
 */
final class StoreVstRefundClaimRequest extends FormRequest
{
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
            'declaration_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('tpc_vst_declarations', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')],
            'claimant_name' => ['nullable', 'string', 'max:190'],
            'claim_year' => ['sometimes', 'integer', 'between:1990,2100'],
            'due_date' => ['required_without:declaration_id', 'nullable', 'date_format:Y-m-d'],
            'gross_income' => ['required_without:declaration_id', 'nullable', 'numeric', 'gt:0', 'max:999999999999'],
            'withheld_amount' => ['sometimes', 'nullable', 'numeric', 'gte:0', 'max:999999999999'],
            'form_data' => ['nullable', 'array'],
            'notes' => ['nullable', 'string', 'max:255'],
        ];
    }
}
