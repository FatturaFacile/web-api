<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\AdministrationRoute;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Administer a medication (deducts the dose in milliliters from the lot).
 */
final class AdministerMedicationRequest extends FormRequest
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
            'visit_id' => ['nullable', 'uuid', $this->inTenant('equine_clinical_visits')],
            'substance_code' => ['required', 'string', 'max:60'],
            'route' => ['required', Rule::enum(AdministrationRoute::class)],
            'dose_ml' => ['required', 'numeric', 'gt:0', 'max:100000', 'decimal:0,3'],
            'lot_id' => ['nullable', 'uuid', $this->inTenant('equine_medication_lots')],
            'administered_at' => ['nullable', 'date'],
            'prescription_note' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
