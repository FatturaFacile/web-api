<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FiscalRetail\Models\RetailGiftCard;

/**
 * Issue of a gift card, voucher or store credit; the code is generated when not given.
 */
final class GiftCardRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'type' => ['required', Rule::in(RetailGiftCard::Types)],
            'amount' => ['required', 'numeric', 'gt:0', 'max:99999'],
            'code' => ['nullable', 'string', 'min:4', 'max:40', 'alpha_dash'],
            'contact_id' => ['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))],
            'expires_at' => ['nullable', 'date', 'after:now'],
        ];
    }
}
