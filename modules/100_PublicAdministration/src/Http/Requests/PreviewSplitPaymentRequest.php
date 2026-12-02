<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * The figures of a sales document being edited, for the live split payment and net payable summary of the form.
 */
final class PreviewSplitPaymentRequest extends FormRequest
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
            'contact_id' => ['required', 'uuid', Rule::exists('contacts', 'id')->where(static fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))],
            'reverse_charge' => ['nullable', 'boolean'],
            'withholding_tax_enabled' => ['nullable', 'boolean'],
            'total_gross' => ['required', 'numeric', 'min:0'],
            'total_tax' => ['required', 'numeric', 'min:0'],
            'withholding_amount' => ['nullable', 'numeric', 'min:0'],
            'stamp_duty_amount' => ['nullable', 'numeric', 'min:0'],
            'items' => ['required', 'array', 'min:1'],
            'items.*.tax_rate' => ['required', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
