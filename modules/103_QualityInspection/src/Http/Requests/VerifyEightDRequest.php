<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\QualityInspection\Domain\Enums\VerificationOutcome;

/**
 * D8 effectiveness verification and sign-off.
 */
final class VerifyEightDRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'outcome' => ['required', Rule::in([VerificationOutcome::EFFECTIVE->value, VerificationOutcome::NOT_EFFECTIVE->value])],
            'notes' => ['nullable', 'string', 'max:4000'],
        ];
    }
}
