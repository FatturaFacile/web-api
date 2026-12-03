<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The token endpoint of the account linking: authorization_code (with the PKCE verifier) and refresh_token grants, with the client credentials in the
 * body or in the HTTP Basic header, as Alexa and Google send them.
 */
final class OAuthTokenRequest extends FormRequest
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
            'grant_type' => ['required', 'in:authorization_code,refresh_token'],
            'code' => ['required_if:grant_type,authorization_code', 'nullable', 'string', 'max:200'],
            'redirect_uri' => ['required_if:grant_type,authorization_code', 'nullable', 'string', 'max:500'],
            'code_verifier' => ['nullable', 'string', 'min:43', 'max:128'],
            'refresh_token' => ['required_if:grant_type,refresh_token', 'nullable', 'string', 'max:200'],
            'client_id' => ['nullable', 'string', 'max:120'],
            'client_secret' => ['nullable', 'string', 'max:200'],
        ];
    }

    public function clientId(): string
    {
        return (string) ($this->input('client_id') ?? $this->getUser() ?? '');
    }

    public function clientSecret(): ?string
    {
        $secret = $this->input('client_secret') ?? $this->getPassword();

        return $secret === null || $secret === '' ? null : (string) $secret;
    }
}
