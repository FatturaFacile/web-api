<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\InternationalTaxEngine\Domain\Enums\OssRegimeType;
use Modules\InternationalTaxEngine\Domain\Enums\ReturnStatus;

/**
 * Quarterly EU OSS (Union scheme) or IOSS return of a company.
 *
 * @property OssRegimeType $regime_type
 * @property string $quarter_period
 * @property Carbon $period_start_date
 * @property Carbon $period_end_date
 * @property string $member_state_of_identification
 * @property ReturnStatus $status
 * @property string $total_taxable_base_eur
 * @property string $total_oss_vat_payable_eur
 * @property int $transaction_count
 * @property string|null $exported_xml_file_id
 */
final class OssReturn extends BaseEnterpriseModel
{
    protected $table = 'tax_engine_oss_returns';

    protected function casts(): array
    {
        return [
            'regime_type' => OssRegimeType::class,
            'status' => ReturnStatus::class,
            'period_start_date' => 'date',
            'period_end_date' => 'date',
            'total_taxable_base_eur' => 'decimal:2',
            'total_oss_vat_payable_eur' => 'decimal:2',
            'transaction_count' => 'integer',
        ];
    }

    /**
     * @return HasMany<OssReturnLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(OssReturnLine::class, 'oss_return_id')->orderBy('country_iso2')->orderBy('vat_rate_applied');
    }
}
