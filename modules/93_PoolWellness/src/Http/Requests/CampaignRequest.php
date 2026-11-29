<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\CampaignType;
use Modules\PoolWellness\Domain\Enums\ContractTier;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Preview or create a mass scheduling campaign.
 */
final class CampaignRequest extends FormRequest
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
            'campaign_type' => ['required', Rule::enum(CampaignType::class)],
            'from' => ['required', 'date'],
            'to' => ['required', 'date', 'after_or_equal:from'],
            'zones' => ['nullable', 'array', 'max:200'],
            'zones.*' => ['string', 'max:80'],
            'postal_codes' => ['nullable', 'array', 'max:500'],
            'postal_codes.*' => ['string', 'max:12'],
            'technician_ids' => ['nullable', 'array', 'max:100'],
            'technician_ids.*' => ['uuid'],
            'crew_label' => ['nullable', 'string', 'max:60'],
            'contract_tiers' => ['nullable', 'array', 'max:3'],
            'contract_tiers.*' => [Rule::enum(ContractTier::class)],
            'assign_technician_id' => ['nullable', 'uuid'],
            'assign_crew_label' => ['nullable', 'string', 'max:60'],
        ];
    }
}
