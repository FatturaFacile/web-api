<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Create or change a spare part of the bill of materials of an asset. */
final class SaveSparePartRequest extends FormRequest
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
        $creating = $this->isMethod('POST');

        return [
            'asset_id' => [$creating && $this->route('id') === null ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)],
            'product_id' => [$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)],
            'warehouse_id' => ['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)],
            'supplier_id' => ['nullable', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)],
            'recommended_quantity' => ['sometimes', 'numeric', 'min:0'],
            'is_critical' => ['sometimes', 'boolean'],
            'lead_time_days' => ['sometimes', 'integer', 'min:0', 'max:3650'],
            'reorder_point' => ['sometimes', 'numeric', 'min:0'],
            'min_stock' => ['sometimes', 'numeric', 'min:0'],
            'safety_stock' => ['sometimes', 'numeric', 'min:0'],
            'reorder_quantity' => ['sometimes', 'numeric', 'min:0'],
        ];
    }
}
