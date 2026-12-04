<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;

/**
 * The signed-in user approves the account linking asked by a voice platform (step 1 of the authorization code grant with PKCE).
 */
final class AuthorizeOAuthRequest extends FormRequest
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
            'response_type' => ['required', 'in:code'],
            'client_id' => ['required', 'string', 'max:120'],
            'redirect_uri' => ['required', 'string', 'max:500'],
            'state' => ['nullable', 'string', 'max:500'],
            'scope' => ['nullable', 'string', 'max:200'],
            'code_challenge' => ['nullable', 'string', 'min:43', 'max:128'],
            'code_challenge_method' => ['required_with:code_challenge', 'in:S256'],
            'locale' => ['nullable', 'string', Rule::in(VoiceLocale::values())],
        ];
    }
}
