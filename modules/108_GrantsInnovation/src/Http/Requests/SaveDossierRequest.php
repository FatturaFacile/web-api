<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GrantsInnovation\Domain\Enums\PvTier;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Create, change or simulate a Transizione 5.0 dossier.
 */
final class SaveDossierRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'fixed_asset_id' => ['nullable', 'uuid'],
            'iot_device_id' => ['nullable', 'uuid'],
            'investment_amount' => ['required', 'numeric', 'min:0', 'max:50000000000'],
            'pv_investment_amount' => ['nullable', 'numeric', 'min:0'],
            'energy_reduction_facility_pct' => ['nullable', 'numeric', 'between:0,100'],
            'energy_reduction_process_pct' => ['nullable', 'numeric', 'between:0,100'],
            'energy_savings_tep' => ['nullable', 'numeric', 'min:0'],
            'pv_module_enea_registry_tier' => ['nullable', Rule::enum(PvTier::class)],
        ];
    }
}
