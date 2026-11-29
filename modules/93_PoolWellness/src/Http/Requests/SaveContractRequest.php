<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\ContractStatus;
use Modules\PoolWellness\Domain\Enums\ContractTier;
use Modules\PoolWellness\Domain\Enums\ContractType;
use Modules\PoolWellness\Domain\Enums\VisitFrequency;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Create or replace a seasonal contract.
 */
final class SaveContractRequest extends FormRequest
{
    use PoolRules;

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
            'installation_id' => ['required', 'uuid', $this->inTenant('pool_installations')],
            'customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'contract_type' => ['required', Rule::enum(ContractType::class)],
            'contract_tier' => ['required', Rule::enum(ContractTier::class)],
            'status' => ['required', Rule::enum(ContractStatus::class)],
            'season_year' => ['required', 'integer', 'between:2000,2100'],
            'starts_on' => ['required', 'date'],
            'ends_on' => ['required', 'date', 'after_or_equal:starts_on'],
            'price_net' => ['required', 'numeric', 'min:0', 'max:99999999'],
            'vat_rate' => ['nullable', 'numeric', 'between:0,100'],
            'currency' => ['nullable', Rule::in(['EUR', 'CHF'])],
            'includes_opening' => ['nullable', 'boolean'],
            'includes_winterizing' => ['nullable', 'boolean'],
            'weekly_visits_count' => ['nullable', 'integer', 'between:0,200'],
            'visit_frequency' => ['nullable', Rule::enum(VisitFrequency::class)],
            'shock_treatments_included' => ['nullable', 'integer', 'between:0,50'],
            'chemicals_included' => ['nullable', 'boolean'],
            'bills_extra_consumables' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:4000'],
        ];
    }
}
