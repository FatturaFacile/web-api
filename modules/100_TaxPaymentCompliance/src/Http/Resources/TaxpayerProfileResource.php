<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\TaxpayerProfile;

/**
 * @mixin TaxpayerProfile
 */
final class TaxpayerProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'country' => $this->country,
            'fiscal_code' => $this->fiscal_code,
            'vat_number' => $this->vat_number,
            'taxpayer_name' => $this->taxpayer_name,
            'canton_code' => $this->canton_code,
            'swiss_vat_method' => $this->swiss_vat_method,
            'swiss_uid' => $this->swiss_uid,
            'overdue_tax_rolls_amount' => $this->overdue_tax_rolls_amount,
            'debtor_iban' => $this->debtor_iban,
            'inps_matricola' => $this->inps_matricola,
            'inps_office_code' => $this->inps_office_code,
            'inail_office_code' => $this->inail_office_code,
            'inail_position' => $this->inail_position,
        ];
    }
}
