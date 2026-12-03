<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Domain\Enums\NcrSeverity;

/**
 * Details and cost of poor quality of an open NCR.
 */
final class UpdateNcrRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'title' => ['sometimes', 'string', 'max:190'],
            'description' => ['nullable', 'string', 'max:4000'],
            'severity' => ['sometimes', Rule::in(NcrSeverity::values())],
            'quantity' => ['sometimes', 'numeric', 'min:0'],
            'unit' => ['nullable', 'string', 'max:20'],
            'unit_cost' => ['sometimes', 'numeric', 'min:0'],
            'currency' => ['sometimes', 'string', 'size:3'],
            'scrap_cost' => ['sometimes', 'numeric', 'min:0'],
            'rework_labor_cost' => ['sometimes', 'numeric', 'min:0'],
            'rework_material_cost' => ['sometimes', 'numeric', 'min:0'],
            'admin_cost' => ['sometimes', 'numeric', 'min:0'],
            'return_cost' => ['sometimes', 'numeric', 'min:0'],
            'supplier_id' => ['nullable', 'uuid'],
            'customer_id' => ['nullable', 'uuid'],
        ];
    }
}
