<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SandboxProvisioning\Domain\Enums\DemoPersona;

/**
 * Switches the session to another persona of the sandbox the user is in. Membership of the sandbox is checked by the handler, the module gate by the route.
 */
final class SwitchPersonaRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'persona' => ['required', 'string', Rule::in(DemoPersona::codes())],
            'token_mode' => ['nullable', 'boolean'],
        ];
    }
}
