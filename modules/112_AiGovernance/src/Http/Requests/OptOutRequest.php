<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiGovernance\Domain\Enums\OptOutSubjectType;

/**
 * Register the objection of a user or of a person of the registry to the AI processing.
 */
final class OptOutRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'subject_type' => ['required', Rule::in(OptOutSubjectType::values())],
            'subject_id' => ['required', 'uuid'],
            'reason' => ['nullable', 'string', 'max:500'],
        ];
    }
}
