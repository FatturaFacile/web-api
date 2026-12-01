<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Request of a one-time login code by a supplier portal user: the email, and optionally the company when the same address
 * works for several companies.
 */
final class PortalLoginRequest extends FormRequest
{
    /**
     * Public endpoint: the throttle protects it.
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
            'email' => ['required', 'string', 'email', 'max:255'],
            'tenant_id' => ['nullable', 'uuid'],
        ];
    }
}
