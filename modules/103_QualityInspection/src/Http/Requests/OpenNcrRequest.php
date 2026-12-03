<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Domain\Enums\NcrSeverity;
use Modules\QualityInspection\Domain\Enums\NcrSource;

/**
 * Opens an NCR by hand (a failed inspection opens its own).
 */
final class OpenNcrRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'title' => ['required', 'string', 'max:190'],
            'description' => ['nullable', 'string', 'max:4000'],
            'source_type' => ['required', Rule::in(NcrSource::values())],
            'severity' => ['required', Rule::in(NcrSeverity::values())],
            'inspection_id' => ['nullable', 'uuid', $this->ownRow('qi_inspections')],
            'product_id' => ['nullable', 'uuid', $this->ownRow('products')],
            'lot_id' => ['nullable', 'uuid'],
            'lot_code' => ['nullable', 'string', 'max:80'],
            'serial_number' => ['nullable', 'string', 'max:80'],
            'supplier_id' => ['nullable', 'uuid'],
            'customer_id' => ['nullable', 'uuid'],
            'quantity' => ['required', 'numeric', 'min:0'],
            'unit' => ['nullable', 'string', 'max:20'],
            'origin_location_id' => ['nullable', 'uuid'],
            'unit_cost' => ['nullable', 'numeric', 'min:0'],
            'currency' => ['nullable', 'string', 'size:3'],
        ];
    }
}
