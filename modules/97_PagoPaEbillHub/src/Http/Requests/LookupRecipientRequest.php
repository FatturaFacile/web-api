<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PagoPaEbillHub\Http\Requests\Concerns\HubRules;

/**
 * Recipient discovery: by customer, e-mail, Swiss UID or eBill account id (at least one identifier, or a customer that has one).
 */
final class LookupRecipientRequest extends FormRequest
{
    use HubRules;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'biller_profile_id' => ['required', 'uuid', $this->inTenant('ebill_biller_profiles')],
            'customer_id' => ['nullable', 'uuid', $this->inTenant('contacts'), 'required_without_all:email,uid,ebill_account_id'],
            'email' => ['nullable', 'email:rfc', 'max:190'],
            'uid' => ['nullable', 'string', 'max:20'],
            'ebill_account_id' => ['nullable', 'string', 'max:40'],
            'force_refresh' => ['sometimes', 'boolean'],
        ];
    }
}
