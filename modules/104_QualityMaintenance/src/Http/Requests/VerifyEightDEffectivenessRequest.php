<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Result of the effectiveness check of an 8D report.
 */
final class VerifyEightDEffectivenessRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'result' => ['required', Rule::in(['effective', 'not_effective'])],
            'notes' => ['sometimes', 'nullable', 'string', 'max:5000'],
        ];
    }
}
