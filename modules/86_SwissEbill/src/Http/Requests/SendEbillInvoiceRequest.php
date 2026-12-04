<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Sends an invoice, optionally through a chosen issuer of the company (the default issuer when none is given).
 */
final class SendEbillInvoiceRequest extends FormRequest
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
        return [
            'issuer_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('ebill_settings', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')],
        ];
    }
}
