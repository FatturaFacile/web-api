<?php

declare(strict_types=1);

namespace Modules\BondedWarehouses\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class ConfirmMrnLotProposalRequest extends FormRequest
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
            'authorization_id' => ['required', 'uuid', Rule::exists('customs_warehouse_authorizations', 'id')->where('tenant_id', $tenantId)],
            'vat_rate_percent' => ['required', 'numeric', 'min:0', 'max:100'],
            'duty_rate_percent' => ['sometimes', 'numeric', 'min:0', 'max:100'],
            'product_id' => ['sometimes', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)],
            'quantity' => ['sometimes', 'numeric', 'gt:0', 'max:999999999999.9999'],
            'unit_of_measure' => ['sometimes', 'string', 'max:10'],
            'country_of_origin' => ['sometimes', 'string', 'size:2', 'alpha'],
            'wms_lot_id' => ['nullable', 'uuid', Rule::exists('stock_lots', 'id')->where('tenant_id', $tenantId)],
        ];
    }
}
