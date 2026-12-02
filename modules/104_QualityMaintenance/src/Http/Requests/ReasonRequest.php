<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Cancellation of a record with an optional reason.
 */
final class ReasonRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'reason' => ['sometimes', 'nullable', 'string', 'max:2000'],
        ];
    }
}
