<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Services\PackagingCatalog;

/**
 * A new parcel (packaging only) or the packaging, dimensions and content of an open parcel.
 */
final class PackingParcelRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'packaging_type_code' => ['sometimes', 'nullable', 'string', Rule::in(app(PackagingCatalog::class)->codes((string) app(TenantContext::class)->getTenantId()))],
            'length_cm' => ['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999'],
            'width_cm' => ['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999'],
            'height_cm' => ['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999'],
            'items' => ['sometimes', 'array', 'max:500'],
            'items.*.sales_order_line_id' => ['required', 'uuid'],
            'items.*.quantity' => ['required', 'numeric', 'gt:0', 'max:999999999'],
            'items.*.lot_id' => ['nullable', 'uuid', $this->ownRow('stock_lots')],
        ];
    }
}
