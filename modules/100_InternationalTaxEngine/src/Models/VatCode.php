<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;

/**
 * A time-versioned VAT / MWST code of a jurisdiction (Switzerland, an EU Member State): the rate lives in its validity intervals. Rows without tenant are
 * the global reference data; a company may add codes of its own.
 *
 * @property string $code
 * @property string $country_jurisdiction
 * @property TaxCategory $tax_category
 * @property int $sort_order
 * @property bool $is_active
 */
final class VatCode extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tax_engine_vat_codes';

    protected function casts(): array
    {
        return ['tax_category' => TaxCategory::class, 'sort_order' => 'integer', 'is_active' => 'boolean'];
    }

    /**
     * @return HasMany<VatRateInterval, $this>
     */
    public function intervals(): HasMany
    {
        return $this->hasMany(VatRateInterval::class, 'vat_code_id')->orderBy('valid_from_date');
    }

    /**
     * @return HasMany<VatCodeTranslation, $this>
     */
    public function translations(): HasMany
    {
        return $this->hasMany(VatCodeTranslation::class, 'vat_code_id');
    }
}
