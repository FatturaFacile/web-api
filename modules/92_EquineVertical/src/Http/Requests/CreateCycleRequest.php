<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\BreedingContractType;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Open a breeding cycle of a mare with its contract.
 */
final class CreateCycleRequest extends FormRequest
{
    use EquineRules;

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
            'mare_dossier_id' => ['required', 'uuid', $this->inTenant('equine_patient_dossiers')],
            'stallion_dossier_id' => ['nullable', 'uuid', $this->inTenant('equine_patient_dossiers')],
            'stallion_name' => ['nullable', 'string', 'max:120'],
            'stallion_ueln' => ['nullable', 'string', 'size:15', 'regex:'.config('equine_vertical.identifiers.ueln_pattern')],
            'contract_type' => ['required', Rule::enum(BreedingContractType::class)],
            'season_year' => ['required', 'integer', 'between:2000,2100'],
            'contract_fee_net' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'vat_rate' => ['nullable', 'numeric', 'between:0,100'],
        ];
    }
}
