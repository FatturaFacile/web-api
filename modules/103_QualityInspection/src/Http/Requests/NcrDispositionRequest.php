<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Domain\Enums\NcrDisposition;

/**
 * Technical disposition of an NCR.
 */
final class NcrDispositionRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'disposition' => ['required', Rule::in(array_values(array_diff(NcrDisposition::values(), [NcrDisposition::PENDING->value])))],
            'disposition_notes' => ['nullable', 'string', 'max:2000', 'required_if:disposition,'.NcrDisposition::USE_AS_IS->value],
            'scrap_cost' => ['nullable', 'numeric', 'min:0'],
            'rework_labor_cost' => ['nullable', 'numeric', 'min:0'],
            'rework_material_cost' => ['nullable', 'numeric', 'min:0'],
            'admin_cost' => ['nullable', 'numeric', 'min:0'],
            'return_cost' => ['nullable', 'numeric', 'min:0'],
        ];
    }
}
