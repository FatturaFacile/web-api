<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FiduciaryPortal\Domain\Enums\FiduciarySection;
use Modules\FiduciaryPortal\Domain\Enums\GrantAccessLevel;
use Modules\FiduciaryPortal\Services\FiduciaryAccessGrantService;

final class InviteFiduciaryRequest extends FormRequest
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
            'invitee_email' => ['required', 'email', 'max:190'],
            'invitee_name' => ['nullable', 'string', 'max:160'],
            'role' => ['required', Rule::in(FiduciaryAccessGrantService::AssignableRoles)],
            'access_level' => ['required', Rule::enum(GrantAccessLevel::class)],
            'scopes' => ['nullable', 'array'],
            'scopes.*' => ['string', Rule::enum(FiduciarySection::class)],
            'period_from' => ['nullable', 'date_format:Y-m-d'],
            'period_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:period_from'],
            'expires_at' => ['required', 'date', 'after:now', 'before:'.now()->addDays(366)->toDateString()],
        ];
    }
}
