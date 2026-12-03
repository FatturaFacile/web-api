<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A user objects to, or accepts again, the AI processing of the own requests.
 */
final class SelfOptOutRequest extends FormRequest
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
            'opted_out' => ['required', 'boolean'],
            'reason' => ['nullable', 'string', 'max:500'],
        ];
    }
}
