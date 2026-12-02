<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\InternationalTaxEngine\Models\CompanyTaxSetting;

/**
 * @mixin CompanyTaxSetting
 */
final class CompanyTaxSettingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'fiscal_country' => $this->fiscal_country,
            'vies_active' => $this->vies_active,
            'vat_identification_number' => $this->vat_identification_number,
            'oss_voluntary_opt_in' => $this->oss_voluntary_opt_in,
            'ioss_registered' => $this->ioss_registered,
            'ioss_number' => $this->ioss_number,
            'ch_mail_order_opt_in' => $this->ch_mail_order_opt_in,
            'ch_mail_order_registered_at' => $this->ch_mail_order_registered_at?->toDateString(),
            'eu_b2c_volume_eur_ytd' => (string) $this->eu_b2c_volume_eur_ytd,
            'ch_mail_order_volume_chf_ytd' => (string) $this->ch_mail_order_volume_chf_ytd,
            'volume_year' => $this->volume_year,
        ];
    }
}
