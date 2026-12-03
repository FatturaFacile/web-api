<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GrantsInnovation\Domain\Services\RegularizationPlanner;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Generate the regularisation draft of a non compliant invoice.
 */
final class RegularizationRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'document_type' => ['required', Rule::in(RegularizationPlanner::DOCUMENT_TYPES)],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
