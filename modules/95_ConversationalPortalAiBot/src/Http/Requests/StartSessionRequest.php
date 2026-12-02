<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;

/**
 * Start of a chat session. The party and the company come from the verified session, never from the body; the body may only suggest a language.
 */
final class StartSessionRequest extends FormRequest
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
            'locale' => ['nullable', 'string', Rule::in(ChatLocales::SUPPORTED)],
        ];
    }
}
