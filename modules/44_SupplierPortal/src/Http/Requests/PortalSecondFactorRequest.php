<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Second factor of the login: the pending token returned by the first factor and the code of the factor.
 */
final class PortalSecondFactorRequest extends FormRequest
{
    /**
     * Public endpoint: the throttle and the attempt limit of the challenge protect it.
     */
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
            'second_factor_token' => ['required', 'string', 'size:64'],
            'code' => ['required', 'string', 'regex:/^\s*\d{3}\s?\d{3}\s*$/'],
        ];
    }
}
