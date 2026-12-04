<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Return of unsold / unapproved goods. */
final class ReturnGoodsRequest extends FormRequest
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
            'destination_warehouse_id' => ['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)],
            'notes' => ['nullable', 'string', 'max:2000'],
            'lines' => ['required', 'array', 'min:1'],
            'lines.*.lot_position_id' => ['nullable', 'uuid', Rule::exists('consignment_stock_lot_positions', 'id')->where('tenant_id', $tenantId)],
            'lines.*.product_id' => ['required_without:lines.*.lot_position_id', 'nullable', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)],
            'lines.*.quantity' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
