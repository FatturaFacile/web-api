<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\AdministrationRoute;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Dry run of the DPA and FEI antidoping guards of a medication.
 */
final class MedicationPreviewRequest extends FormRequest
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
            'dossier_id' => ['required', 'uuid', $this->inTenant('equine_patient_dossiers')],
            'substance_code' => ['required', 'string', 'max:60'],
            'route' => ['required', Rule::enum(AdministrationRoute::class)],
            'dose_ml' => ['nullable', 'numeric', 'gt:0', 'max:100000'],
            'administered_at' => ['nullable', 'date'],
        ];
    }
}
