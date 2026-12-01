<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Validity interval of the rate of a VAT code (inclusive dates, null end = currently active) with the AFC / ESTV form cipher and the SDI Natura code.
 *
 * @property string $vat_code_id
 * @property Carbon $valid_from_date
 * @property Carbon|null $valid_to_date
 * @property string $percentage_rate
 * @property string|null $estv_form_code_ch
 * @property string|null $sdi_natura_code_it
 */
final class VatRateInterval extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tax_engine_vat_rate_intervals';

    protected function casts(): array
    {
        return ['valid_from_date' => 'date', 'valid_to_date' => 'date', 'percentage_rate' => 'decimal:3'];
    }

    /**
     * @return BelongsTo<VatCode, $this>
     */
    public function vatCode(): BelongsTo
    {
        return $this->belongsTo(VatCode::class, 'vat_code_id');
    }
}
