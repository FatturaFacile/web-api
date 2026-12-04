<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CorporateInsurance\Domain\Enums\ClaimCostType;
use Modules\CorporateInsurance\Http\Requests\Concerns\InsuranceRules;

/**
 * A cost line of a claim: internal repair order, supplier repair invoice, appraisal fee or other (indemnity receipts are created by the settlement).
 */
final class SaveClaimCostRequest extends FormRequest
{
    use InsuranceRules;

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
            'cost_type' => ['required', Rule::enum(ClaimCostType::class)->except(ClaimCostType::SettlementReceipt)],
            'description' => ['required', 'string', 'max:255'],
            'cost_date' => ['required', 'date'],
            'amount' => ['required', 'numeric', 'gt:0', 'max:1000000000'],
            'supplier_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'cost_center_id' => ['nullable', 'uuid', $this->inTenant('cost_centers')],
            'document_reference' => ['nullable', 'string', 'max:80'],
        ];
    }
}
