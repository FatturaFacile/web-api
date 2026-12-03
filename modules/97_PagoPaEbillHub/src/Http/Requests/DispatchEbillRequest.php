<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PagoPaEbillHub\Http\Requests\Concerns\HubRules;

/**
 * Send an invoice as eBill through a biller profile, falling back to the QR-bill when the recipient does not take eBills.
 */
final class DispatchEbillRequest extends FormRequest
{
    use HubRules;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'invoice_id' => ['required', 'uuid', $this->inTenant('invoices')],
            'biller_profile_id' => ['nullable', 'uuid', $this->inTenant('ebill_biller_profiles')],
            'force_fallback' => ['sometimes', 'boolean'],
        ];
    }
}
