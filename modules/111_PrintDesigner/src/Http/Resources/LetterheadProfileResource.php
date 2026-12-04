<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;

/**
 * @mixin TenantLetterheadProfile
 */
final class LetterheadProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'brand_name' => $this->brand_name,
            'logo_asset_path' => $this->logo_asset_path,
            'secondary_logo_path' => $this->secondary_logo_path,
            'header_html_json' => $this->header_html_json,
            'footer_html_json' => $this->footer_html_json,
            'primary_color_hex' => $this->primary_color_hex,
            'accent_color_hex' => $this->accent_color_hex,
            'iban_chf' => $this->iban_chf,
            'iban_eur' => $this->iban_eur,
            'qr_iban' => $this->qr_iban,
            'is_default' => $this->is_default,
        ];
    }
}
