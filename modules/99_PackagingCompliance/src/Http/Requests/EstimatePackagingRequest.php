<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Estimate of the packaging weight and contribution of a quantity of a product.
 */
final class EstimatePackagingRequest extends FormRequest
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
            'product_id' => ['required', 'uuid'],
            'quantity' => ['required', 'numeric', 'gt:0', 'max:100000000'],
            'contact_id' => ['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'date' => ['nullable', 'date'],
            'levels' => ['nullable', 'array', 'max:3'],
        ] + SaveProductPackagingRequest::levelRules('levels.*.');
    }
}
