<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Picking;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Services\PackagingCatalog;

/**
 * Automatic cartonization of a packing session: a preview of the proposed parcels (the default) or their creation.
 */
final class PackingCartonizeRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'apply' => ['sometimes', 'boolean'],
            'replace_open' => ['sometimes', 'boolean'],
            'carton_codes' => ['sometimes', 'nullable', 'array', 'max:50'],
            'carton_codes.*' => ['string', 'distinct', Rule::in(app(PackagingCatalog::class)->codes((string) app(TenantContext::class)->getTenantId()))],
        ];
    }
}
