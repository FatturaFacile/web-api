<?php

declare(strict_types=1);

namespace App\Http\Requests\Auth;

use App\Models\User;
use App\Services\Auth\Security\Cidr;
use App\Services\Auth\Security\CountryCodes;
use App\Services\Auth\Security\MfaMethods;
use App\Services\Auth\Sso\ProvisionableRoles;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Validator;

/**
 * The shape of an update of the tenant security policy. Every group is optional: only what is sent changes.
 */
class UpdateSecurityPolicyRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() instanceof User;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'password' => ['sometimes', 'array'],
            'password.min_length' => ['sometimes', 'integer', 'min:8', 'max:128'],
            'password.require_mixed_case' => ['sometimes', 'boolean'],
            'password.require_numbers' => ['sometimes', 'boolean'],
            'password.require_symbols' => ['sometimes', 'boolean'],
            'password.history_count' => ['sometimes', 'integer', 'min:0', 'max:24'],
            'password.max_age_days' => ['sometimes', 'nullable', 'integer', 'min:1', 'max:730'],
            'password.check_breached' => ['sometimes', 'boolean'],
            'lockout' => ['sometimes', 'array'],
            'lockout.max_attempts' => ['sometimes', 'integer', Rule::in([0, ...range(3, 20)])],
            'lockout.minutes' => ['sometimes', 'integer', 'min:1', 'max:1440'],
            'lockout.backoff' => ['sometimes', 'boolean'],
            'lockout.max_minutes' => ['sometimes', 'integer', 'min:1', 'max:10080'],
            'session' => ['sometimes', 'array'],
            'session.idle_timeout_minutes' => ['sometimes', 'nullable', 'integer', 'min:5', 'max:1440'],
            'session.max_concurrent_sessions' => ['sometimes', 'nullable', 'integer', 'min:1', 'max:50'],
            'two_factor' => ['sometimes', 'array'],
            'two_factor.require_for' => ['sometimes', 'string', Rule::in(['none', 'all', 'roles'])],
            'two_factor.roles' => ['sometimes', 'array', 'max:30'],
            'two_factor.roles.*' => ['string', Rule::in(['owner', ...ProvisionableRoles::all()])],
            'two_factor.allowed_methods' => ['sometimes', 'array', 'max:10'],
            'two_factor.allowed_methods.*' => ['string', 'distinct', Rule::in(MfaMethods::ALL)],
            'two_factor.grace_period_hours' => ['sometimes', 'integer', 'min:0', 'max:720'],
            'session.absolute_timeout_hours' => ['sometimes', 'nullable', 'integer', 'min:1', 'max:720'],
            'conditional_access' => ['sometimes', 'array'],
            'conditional_access.allowed_countries' => ['sometimes', 'array', 'max:250'],
            'conditional_access.allowed_countries.*' => ['string', 'distinct', Rule::in(CountryCodes::ALL)],
            'conditional_access.allowed_ips' => ['sometimes', 'array', 'max:100'],
            'conditional_access.allowed_ips.*' => ['string', 'distinct', static function (string $attribute, mixed $value, \Closure $fail): void {
                if (! is_string($value) || ! Cidr::isValid($value)) {
                    $fail(__('advanced_auth.errors.invalid_cidr', ['value' => is_scalar($value) ? (string) $value : '']));
                }
            }],
            'sso_only' => ['sometimes', 'boolean'],
        ];
    }

    protected function prepareForValidation(): void
    {
        $countries = $this->input('conditional_access.allowed_countries');

        if (is_array($countries)) {
            $this->merge(['conditional_access' => [
                ...(array) $this->input('conditional_access'),
                'allowed_countries' => array_map(static fn (mixed $code): mixed => is_string($code) ? strtoupper(trim($code)) : $code, $countries),
            ]]);
        }
    }

    /**
     * @return array<int, callable(Validator): void>
     */
    public function after(): array
    {
        return [
            function (Validator $validator): void {
                $minutes = $this->input('lockout.minutes');
                $cap = $this->input('lockout.max_minutes');

                if ($minutes !== null && $cap !== null && (int) $cap < (int) $minutes) {
                    $validator->errors()->add('lockout.max_minutes', __('advanced_auth.errors.lockout_cap_too_small'));
                }

                if ($this->input('two_factor.require_for') === 'roles' && $this->input('two_factor.roles', []) === []) {
                    $validator->errors()->add('two_factor.roles', __('enterprise_auth.errors.roles_required'));
                }
            },
        ];
    }
}
