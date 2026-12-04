<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Lookup of the loyalty points of a customer; the value of a point comes from the terminal when one is given.
 */
final class LoyaltyLookupRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'customer_id' => ['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'pos_terminal_id' => ['nullable', 'uuid', Rule::exists('pos_terminals', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
        ];
    }
}
