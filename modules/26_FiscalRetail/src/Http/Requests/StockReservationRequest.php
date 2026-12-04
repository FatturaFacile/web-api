<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * An order of a channel asking to hold stock for its lines.
 */
final class StockReservationRequest extends FormRequest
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
        $ownOrGlobal = static fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id');

        return [
            'channel' => ['required', 'string', 'max:30', 'alpha_dash'],
            'reference' => ['required', 'string', 'max:120'],
            'warehouse_id' => ['nullable', 'uuid', Rule::exists('warehouses', 'id')->where($ownOrGlobal)],
            'ttl_minutes' => ['nullable', 'integer', 'min:0', 'max:10080'],
            'lines' => ['required', 'array', 'min:1', 'max:100'],
            'lines.*.product_id' => ['required', 'uuid', Rule::exists('products', 'id')->where($ownOrGlobal)],
            'lines.*.quantity' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
