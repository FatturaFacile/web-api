<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;

/**
 * A step on a run: generate, regenerate, issue (no body), cancel (reason required) or the SDI outcome (outcome required,
 * with the reason of a rejection).
 */
final class RunActionRequest extends FormRequest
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
            'reason' => [$this->routeIs('*.cancel') ? 'required' : 'nullable', 'string', 'max:2000'],
            'outcome' => [$this->routeIs('*.sdi-outcome') ? 'required' : 'prohibited', Rule::in([SelfBillingRun::SdiDelivered, SelfBillingRun::SdiAccepted, SelfBillingRun::SdiRejected])],
            'message' => ['nullable', 'string', 'max:1000', 'required_if:outcome,'.SelfBillingRun::SdiRejected],
        ];
    }
}
