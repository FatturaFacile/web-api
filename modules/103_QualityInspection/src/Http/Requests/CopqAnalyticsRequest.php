<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

/**
 * Period and scope of the cost of poor quality analytics.
 */
final class CopqAnalyticsRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'product_id' => ['nullable', 'uuid'],
            'supplier_id' => ['nullable', 'uuid'],
        ];
    }
}
