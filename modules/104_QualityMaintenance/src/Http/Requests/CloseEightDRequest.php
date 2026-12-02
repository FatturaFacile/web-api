<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Sign-off and closure of an 8D report (approvers only).
 */
final class CloseEightDRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'recognition_notes' => ['sometimes', 'nullable', 'string', 'max:10000'],
            'closure_notes' => ['sometimes', 'nullable', 'string', 'max:5000'],
        ];
    }
}
