<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Contracts\Domain\Enums\ClauseCategory;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Domain\Enums\ContractCategory;
use Modules\Contracts\Domain\Enums\CounterpartyType;
use Modules\Contracts\Domain\Enums\GoverningLaw;
use Modules\Contracts\Domain\Enums\IndexationRule;
use Modules\Contracts\Domain\Enums\RenewalType;

final class UpdateClmContractRequest extends FormRequest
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
            'legal_entity_id' => ['sometimes', 'nullable', 'uuid'],
            'title' => ['sometimes', 'string', 'max:255'],
            'description' => ['sometimes', 'nullable', 'string', 'max:5000'],
            'counterparty_type' => ['sometimes', 'string', Rule::in(CounterpartyType::values())],
            'counterparty_id' => ['sometimes', 'nullable', 'uuid'],
            'counterparty_name' => ['sometimes', 'nullable', 'string', 'max:255'],
            'category' => ['sometimes', 'string', Rule::in(ContractCategory::values())],
            'effective_date' => ['sometimes', 'date'],
            'initial_end_date' => ['sometimes', 'nullable', 'date'],
            'renewal_type' => ['sometimes', 'string', Rule::in(RenewalType::values())],
            'renewal_term_months' => ['sometimes', 'nullable', 'integer', 'min:1', 'max:600'],
            'termination_notice_days' => ['sometimes', 'integer', 'min:0', 'max:3650'],
            'total_contract_value' => ['sometimes', 'numeric', 'min:0'],
            'currency' => ['sometimes', 'string', 'size:3'],
            'indexation_rule' => ['sometimes', 'string', Rule::in(IndexationRule::values())],
            'indexation_percentage' => ['sometimes', 'nullable', 'numeric', 'min:-100', 'max:100'],
            'next_indexation_date' => ['sometimes', 'nullable', 'date'],
            'governing_law' => ['sometimes', 'string', Rule::in(GoverningLaw::values())],
            'status' => ['sometimes', 'string', Rule::in(ContractAgreementStatus::values())],
            'owner_user_id' => ['sometimes', 'nullable', 'uuid'],
            'requires_double_signature_art_1341' => ['sometimes', 'boolean'],
            'change_summary' => ['nullable', 'string', 'max:500'],
            'clauses' => ['sometimes', 'array'],
            'clauses.*.clause_template_id' => ['nullable', 'uuid'],
            'clauses.*.clause_code' => ['required', 'string', 'max:64'],
            'clauses.*.category' => ['required', 'string', Rule::in(ClauseCategory::values())],
            'clauses.*.title' => ['required', 'string', 'max:255'],
            'clauses.*.body' => ['required', 'string'],
            'clauses.*.is_onerous_art_1341' => ['sometimes', 'boolean'],
            'clauses.*.is_custom_override' => ['sometimes', 'boolean'],
        ];
    }
}
