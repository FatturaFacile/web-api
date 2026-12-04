<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * First factor of the login: the 6-digit code with the email, or the token of the magic link.
 */
final class PortalVerifyRequest extends FormRequest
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
            'email' => ['nullable', 'required_without:token', 'string', 'email', 'max:255'],
            'code' => ['nullable', 'required_without:token', 'string', 'regex:/^\s*\d{3}\s?\d{3}\s*$/'],
            'token' => ['nullable', 'required_without:code', 'string', 'size:64'],
        ];
    }
}
