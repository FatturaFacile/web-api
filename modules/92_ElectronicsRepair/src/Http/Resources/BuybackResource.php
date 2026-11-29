<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\BuybackRecord;

/**
 * A private purchase deed of a used device.
 *
 * @mixin BuybackRecord
 */
final class BuybackResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'deed_number' => $this->deed_number,
            'contact_id' => $this->contact_id,
            'seller_name' => $this->seller_name,
            'seller_tax_code' => $this->seller_tax_code,
            'seller_document' => $this->seller_document,
            'seller_address' => $this->seller_address,
            'device_type' => $this->device_type->value,
            'device_brand' => $this->device_brand,
            'device_model' => $this->device_model,
            'imei_or_serial' => $this->imei_or_serial,
            'imei_valid' => $this->imei_valid,
            'condition' => $this->condition->value,
            'fmi_status' => $this->fmi_status->value,
            'purchase_price' => $this->purchase_price,
            'expected_resale_price' => $this->expected_resale_price,
            'currency' => $this->currency,
            'purpose' => $this->purpose->value,
            'vat_regime' => $this->vat_regime,
            'purchased_at' => $this->purchased_at?->toIso8601String(),
        ];
    }
}
