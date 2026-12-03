<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The decision notes of a human review (required by the service when the result is rejected).
 */
final class ReviewHitlRequest extends FormRequest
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
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
