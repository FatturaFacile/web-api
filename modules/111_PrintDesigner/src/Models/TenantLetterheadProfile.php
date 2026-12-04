<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Stationery of a commercial brand of the tenant: logos, header and footer, colours and the bank accounts printed on the payment parts.
 *
 * @property string $brand_name
 * @property string|null $logo_asset_path
 * @property string|null $secondary_logo_path
 * @property array<string, mixed>|null $header_html_json
 * @property array<string, mixed>|null $footer_html_json
 * @property string|null $primary_color_hex
 * @property string|null $accent_color_hex
 * @property string|null $iban_chf
 * @property string|null $iban_eur
 * @property string|null $qr_iban
 * @property bool $is_default
 */
final class TenantLetterheadProfile extends BaseEnterpriseModel
{
    protected $table = 'tenant_letterhead_profiles';

    protected function casts(): array
    {
        return [
            'header_html_json' => 'array',
            'footer_html_json' => 'array',
            'is_default' => 'boolean',
        ];
    }
}
