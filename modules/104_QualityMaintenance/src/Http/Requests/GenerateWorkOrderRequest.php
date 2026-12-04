<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Manual generation of the work order of a maintenance plan.
 */
final class GenerateWorkOrderRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'scheduled_date' => ['sometimes', 'nullable', 'date'],
        ];
    }
}
