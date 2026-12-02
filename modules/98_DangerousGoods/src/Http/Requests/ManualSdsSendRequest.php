<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Manual resend of a safety data sheet to a customer.
 */
final class ManualSdsSendRequest extends FormRequest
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
            'customer_id' => ['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)],
            'product_id' => ['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)],
            'revision_id' => ['nullable', 'uuid', Rule::exists('sds_document_revisions', 'id')->where('tenant_id', $tenantId)],
            'language' => ['nullable', 'string', Rule::in((array) config('dangerous_goods.languages'))],
        ];
    }
}
