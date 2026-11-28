<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\HospitalizationStatus;
use Modules\EquineVertical\Domain\Enums\VisitType;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Record a clinical visit with the AAEP lameness grades of the four limbs.
 */
final class RecordVisitRequest extends FormRequest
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
            'visit_type' => ['required', Rule::enum(VisitType::class)],
            'visited_at' => ['required', 'date'],
            'veterinarian_name' => ['nullable', 'string', 'max:120'],
            'clinical_notes' => ['nullable', 'string', 'max:10000'],
            'hospitalization_status' => ['nullable', Rule::enum(HospitalizationStatus::class)],
            'admitted_at' => ['nullable', 'date'],
            'discharged_at' => ['nullable', 'date'],
            'discharge_summary' => ['nullable', 'string', 'max:10000'],
            'fee_net' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'vat_rate' => ['nullable', 'numeric', 'between:0,100'],
        ] + $this->lamenessRules();
    }
}
