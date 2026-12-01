<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\SoftDeletes;

final class TaxJurisdiction extends Model
{
    use HasUuids;
    use SoftDeletes;

    protected $table = 'tax_jurisdictions';

    protected $fillable = [
        'country_code',
        'region_code',
        'name_key',
        'currency_code',
        'is_eu_member',
        'is_eea_member',
        'oss_supported',
        'ioss_supported',
        'distance_selling_threshold_eur',
        'mail_order_threshold_local',
        'peppol_scheme_id',
        'is_active',
        'metadata',
    ];

    protected function casts(): array
    {
        return [
            'is_eu_member' => 'boolean',
            'is_eea_member' => 'boolean',
            'oss_supported' => 'boolean',
            'ioss_supported' => 'boolean',
            'distance_selling_threshold_eur' => 'decimal:2',
            'mail_order_threshold_local' => 'decimal:2',
            'is_active' => 'boolean',
            'metadata' => 'array',
        ];
    }

    public function rateVersions(): HasMany
    {
        return $this->hasMany(TaxRateVersion::class, 'jurisdiction_id');
    }
}
