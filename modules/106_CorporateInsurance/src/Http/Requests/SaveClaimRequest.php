<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CorporateInsurance\Domain\Enums\ClaimDirection;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;
use Modules\CorporateInsurance\Http\Requests\Concerns\InsuranceRules;

/**
 * Open a claim dossier or change its descriptive data (the policy and the direction of an open dossier never change).
 */
final class SaveClaimRequest extends FormRequest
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
        $required = $this->isCreate() ? 'required' : 'sometimes';

        return [
            'policy_id' => [$this->isCreate() ? 'required' : 'prohibited', 'uuid', $this->inTenant('corporate_policies')],
            'direction' => [$this->isCreate() ? 'required' : 'prohibited', Rule::enum(ClaimDirection::class)],
            'claim_number' => ['nullable', 'string', 'max:80'],
            'asset_type' => ['nullable', 'required_with:asset_id', Rule::enum(CoveredAssetType::class)],
            'asset_id' => ['nullable', 'required_with:asset_type', 'uuid'],
            'event_date' => [$required, 'date', 'before_or_equal:today'],
            'notified_at' => ['nullable', 'date', 'after_or_equal:event_date', 'before_or_equal:today'],
            'description' => [$required, 'string', 'max:4000'],
            'location' => ['nullable', 'string', 'max:200'],
            'authority_report' => ['nullable', 'array'],
            'authority_report.authority' => ['nullable', 'string', 'max:160'],
            'authority_report.number' => ['nullable', 'string', 'max:80'],
            'authority_report.date' => ['nullable', 'date'],
            'currency' => ['nullable', 'string', Rule::in(['CHF', 'EUR'])],
            'initial_damage_estimate' => [$required, 'numeric', 'min:0', 'max:1000000000'],
            'cost_center_id' => ['nullable', 'uuid', $this->inTenant('cost_centers')],
            'repair_order_reference' => ['nullable', 'string', 'max:80'],
            'loss_adjuster_name' => ['nullable', 'string', 'max:160'],
        ];
    }
}
