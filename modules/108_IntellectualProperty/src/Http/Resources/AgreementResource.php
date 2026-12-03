<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IntellectualProperty\Http\Resources\Concerns\CastsAttributes;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;

/**
 * @mixin IpLicensingAgreement
 */
final class AgreementResource extends JsonResource
{
    use CastsAttributes;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $model = $this->resource;
        $data = $this->attributesOf($model, ['minimum_guarantee_amount', 'upfront_advance_amount', 'advance_recoupment_balance', 'withholding_tax_rate']);

        return $data;
    }
}
