<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Price simulator: the price of a product for a destination and an emitting branch. */
final class ResolvePriceRequest extends FormRequest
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
            'quantity' => ['required', 'numeric', 'gt:0'],
            'date' => ['sometimes', 'date_format:Y-m-d'],
            'country' => ['nullable', 'string', 'size:2'],
            'canton' => ['nullable', 'string', 'size:2'],
            'region' => ['nullable', 'string', 'max:60'],
            'province' => ['nullable', 'string', 'size:2'],
            'branch_id' => ['nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)],
            'currency' => ['nullable', Rule::in(['CHF', 'EUR'])],
            'weight_kg' => ['nullable', 'numeric', 'min:0'],
            'price_list_id' => ['nullable', 'uuid', Rule::exists('geographic_regional_price_lists', 'id')->where('tenant_id', $tenantId)],
        ];
    }
}
