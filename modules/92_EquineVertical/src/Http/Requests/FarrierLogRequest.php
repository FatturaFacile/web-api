<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\EquineVertical\Domain\Enums\FarrierServiceType;
use Modules\EquineVertical\Http\Requests\Concerns\EquineRules;

/**
 * Log a farrier session.
 */
final class FarrierLogRequest extends FormRequest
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
            'performed_on' => ['required', 'date'],
            'service_type' => ['required', Rule::enum(FarrierServiceType::class)],
            'interval_weeks' => ['nullable', 'integer', 'between:'.config('equine_vertical.farrier.min_interval_weeks').','.config('equine_vertical.farrier.max_interval_weeks')],
            'farrier_name' => ['nullable', 'string', 'max:120'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'fee_net' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'vat_rate' => ['nullable', 'numeric', 'between:0,100'],
        ];
    }
}
