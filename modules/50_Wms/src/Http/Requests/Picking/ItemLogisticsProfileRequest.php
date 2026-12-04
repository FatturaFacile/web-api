<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use Illuminate\Validation\Validator;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Payload of the logistic profile of a stock item: the three dimensions together (or none) and the stackability.
 */
final class ItemLogisticsProfileRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'length_cm' => ['nullable', 'numeric', 'gt:0', 'max:9999'],
            'width_cm' => ['nullable', 'numeric', 'gt:0', 'max:9999'],
            'height_cm' => ['nullable', 'numeric', 'gt:0', 'max:9999'],
            'is_stackable' => ['sometimes', 'boolean'],
        ];
    }

    /**
     * Length, width and height are given together or not at all.
     */
    public function after(): array
    {
        return [
            function (Validator $validator): void {
                $given = array_filter(['length_cm', 'width_cm', 'height_cm'], fn (string $field): bool => $this->filled($field));

                if ($given !== [] && count($given) !== 3) {
                    $validator->errors()->add('length_cm', __('wms_picking.errors.dimensions_incomplete'));
                }
            },
        ];
    }
}
