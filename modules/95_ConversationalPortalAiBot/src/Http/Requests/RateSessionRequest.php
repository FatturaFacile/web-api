<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Rating of a conversation (1 to 5) with an optional comment.
 */
final class RateSessionRequest extends FormRequest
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
            'rating' => ['required', 'integer', 'between:1,5'],
            'comment' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
