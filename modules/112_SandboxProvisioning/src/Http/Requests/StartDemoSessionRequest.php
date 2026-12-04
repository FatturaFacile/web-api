<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SandboxProvisioning\Domain\Enums\DemoPersona;

/**
 * Enters a ready public demo as a persona. The credential is the access token of the environment (header X-Demo-Access-Token), checked by the handler.
 */
final class StartDemoSessionRequest extends FormRequest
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
            'persona' => ['nullable', 'string', Rule::in(DemoPersona::codes())],
            'token_mode' => ['nullable', 'boolean'],
        ];
    }
}
