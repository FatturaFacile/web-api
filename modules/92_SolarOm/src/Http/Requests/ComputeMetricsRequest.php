<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

final class ComputeMetricsRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
        ];
    }
}
