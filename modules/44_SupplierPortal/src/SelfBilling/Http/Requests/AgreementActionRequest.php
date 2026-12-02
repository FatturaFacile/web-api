<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A step on an agreement (submit, approve, reject, suspend, resume, terminate). Rejecting, suspending and terminating
 * need a reason.
 */
final class AgreementActionRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware and the policy.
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
            'reason' => [$this->routeIs('*.reject', '*.suspend', '*.terminate') ? 'required' : 'nullable', 'string', 'max:2000'],
        ];
    }
}
