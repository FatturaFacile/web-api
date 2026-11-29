<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Surface defect zones of a slab (knots, cracks, veins) as bounding boxes in the coordinates of the remnant.
 */
final class DefectZonesRequest extends FormRequest
{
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
            'zones' => ['present', 'array', 'max:200'],
            'zones.*.x' => ['required', 'numeric', 'min:0'],
            'zones.*.y' => ['required', 'numeric', 'min:0'],
            'zones.*.width' => ['required', 'numeric', 'gt:0'],
            'zones.*.height' => ['required', 'numeric', 'gt:0'],
            'zones.*.type' => ['nullable', 'string', 'max:30'],
        ];
    }
}
