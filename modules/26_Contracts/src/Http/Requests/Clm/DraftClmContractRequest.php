<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Contracts\Domain\Enums\ClauseCategory;
use Modules\Contracts\Domain\Enums\ContractCategory;
use Modules\Contracts\Domain\Enums\CounterpartyType;
use Modules\Contracts\Domain\Enums\GoverningLaw;
use Modules\Contracts\Domain\Enums\IndexationRule;
use Modules\Contracts\Domain\Enums\RenewalType;

final class DraftClmContractRequest extends FormRequest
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
            'legal_entity_id' => ['nullable', 'uuid'],
            'contract_number' => ['nullable', 'string', 'max:64'],
            'title' => ['required', 'string', 'max:255'],
            'description' => ['nullable', 'string', 'max:5000'],
            'counterparty_type' => ['required', 'string', Rule::in(CounterpartyType::values())],
            'counterparty_id' => ['nullable', 'uuid'],
            'counterparty_name' => ['nullable', 'string', 'max:255'],
            'category' => ['required', 'string', Rule::in(ContractCategory::values())],
            'effective_date' => ['required', 'date'],
            'initial_end_date' => ['nullable', 'date', 'after_or_equal:effective_date'],
            'renewal_type' => ['required', 'string', Rule::in(RenewalType::values())],
            'renewal_term_months' => ['nullable', 'integer', 'min:1', 'max:600'],
            'termination_notice_days' => ['required', 'integer', 'min:0', 'max:3650'],
            'total_contract_value' => ['required', 'numeric', 'min:0'],
            'currency' => ['required', 'string', 'size:3'],
            'indexation_rule' => ['required', 'string', Rule::in(IndexationRule::values())],
            'indexation_percentage' => ['nullable', 'numeric', 'min:-100', 'max:100'],
            'next_indexation_date' => ['nullable', 'date'],
            'governing_law' => ['required', 'string', Rule::in(GoverningLaw::values())],
            'owner_user_id' => ['nullable', 'uuid'],
            'requires_double_signature_art_1341' => ['sometimes', 'boolean'],
            'clause_template_ids' => ['sometimes', 'array'],
            'clause_template_ids.*' => ['uuid'],
            'custom_clauses' => ['sometimes', 'array'],
            'custom_clauses.*.clause_code' => ['nullable', 'string', 'max:64'],
            'custom_clauses.*.category' => ['required', 'string', Rule::in(ClauseCategory::values())],
            'custom_clauses.*.title' => ['required', 'string', 'max:255'],
            'custom_clauses.*.body' => ['required', 'string'],
            'custom_clauses.*.is_onerous_art_1341' => ['sometimes', 'boolean'],
            'metadata' => ['nullable', 'array'],
        ];
    }
}
