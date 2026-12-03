<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

/**
 * Parameter, product and period of an SPC control chart.
 */
final class SpcChartRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'parameter_id' => ['required', 'uuid', $this->ownRow('qi_check_parameters')],
            'product_id' => ['nullable', 'uuid'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'limit' => ['sometimes', 'integer', 'min:1', 'max:500'],
        ];
    }
}
