<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiBranch\Models\CompanyBranchLocation;

/**
 * @mixin CompanyBranchLocation
 */
final class BranchResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'branch_code' => $this->branch_code,
            'name' => $this->name,
            'branch_type' => $this->branch_type->value,
            'bur_ree_establishment_id' => $this->bur_ree_establishment_id,
            'zefix_branch_uid' => $this->zefix_branch_uid,
            'canton_code' => $this->canton_code,
            'default_language' => $this->default_language,
            'qr_iban' => $this->qr_iban,
            'bank_account_id' => $this->bank_account_id,
            'rea_office_province' => $this->rea_office_province,
            'rea_local_unit_number' => $this->rea_local_unit_number,
            'separate_vat_activity_art36_id' => $this->separate_vat_activity_art36_id,
            'separate_vat_activity_code' => $this->relationLoaded('vatActivity') ? $this->vatActivity?->activity_code : null,
            'default_warehouse_id' => $this->default_warehouse_id,
            'default_bank_account_id' => $this->default_bank_account_id,
            'default_geo_price_list_id' => $this->default_geo_price_list_id,
            'address_street' => $this->address_street,
            'address_city' => $this->address_city,
            'address_postal_code' => $this->address_postal_code,
            'address_country' => $this->address_country,
            'letterhead_header_html' => $this->letterhead_header_html,
            'letterhead_footer_html' => $this->letterhead_footer_html,
            'logo_media_id' => $this->logo_media_id,
            'is_active' => $this->is_active,
            'is_headquarters' => $this->is_headquarters,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
