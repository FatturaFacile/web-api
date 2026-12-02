<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\Services\PortalTwoFactorService;

/**
 * Setup (method), confirmation (method and code) and removal (code) of the second factor of a portal user.
 */
final class PortalTwoFactorRequest extends FormRequest
{
    /**
     * The portal session authenticates the user.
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
        $method = ['required', Rule::in([PortalTwoFactorService::MethodTotp, PortalTwoFactorService::MethodEmail])];
        $code = ['required', 'string', 'regex:/^\s*\d{3}\s?\d{3}\s*$/'];

        return match ($this->route()?->getName()) {
            'api.v1.supplier-self-service.auth.2fa.setup' => ['method' => $method],
            'api.v1.supplier-self-service.auth.2fa.enable' => ['method' => $method, 'code' => $code],
            'api.v1.supplier-self-service.auth.2fa.disable' => ['code' => $code],
            default => [],
        };
    }
}
