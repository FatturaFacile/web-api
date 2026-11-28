<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ElectronicsRepair\Http\Requests\Concerns\RepairRules;

/**
 * Fit a scanned spare part on a ticket.
 */
final class FitPartRequest extends FormRequest
{
    use RepairRules;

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
            'barcode' => ['required_without:variant_id', 'nullable', 'string', 'max:64'],
            'variant_id' => ['required_without:barcode', 'nullable', 'uuid', $this->inTenant('erepair_part_quality_variants')],
            'quantity' => ['nullable', 'integer', 'between:1,20'],
            'serial_or_batch' => ['nullable', 'string', 'max:80'],
        ];
    }
}
