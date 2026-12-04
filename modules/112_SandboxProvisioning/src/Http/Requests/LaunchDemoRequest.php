<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Opens a public demo from the login launcher. Anonymous by design (the evaluator has no account); throttled per IP address by the route.
 */
final class LaunchDemoRequest extends FormRequest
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
            'blueprint_code' => ['required', 'string', 'max:60', Rule::exists('demo_seed_blueprints', 'code')->where('is_active', true)],
            'locale' => ['nullable', 'string', Rule::in(['it', 'en', 'de', 'fr'])],
        ];
    }
}
