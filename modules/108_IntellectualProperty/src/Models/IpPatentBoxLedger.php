<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IntellectualProperty\Domain\Enums\DossierStatus;
use Modules\IntellectualProperty\Domain\Enums\TaxRegime;

/**
 * @property string $ip_family_id
 * @property int $fiscal_year
 * @property TaxRegime $tax_regime
 * @property string $qualifying_rd_internal_costs
 * @property string $qualifying_rd_unrelated_outsourced_costs
 * @property string $non_qualifying_related_party_rd_costs
 * @property string $ip_acquisition_costs
 * @property string $oecd_nexus_ratio
 * @property string $eligible_ip_gross_income
 * @property string $eligible_ip_net_profit
 * @property string|null $ch_cantonal_relief_percentage
 * @property string $ch_tax_exempt_ip_income
 * @property string $ch_rd_super_deduction_extra_amount
 * @property string $it_super_deduction_110_amount
 * @property list<array<string, mixed>>|null $it_recapture_8yr_tracking
 * @property string $estimated_tax_saving_amount
 * @property string $currency
 * @property DossierStatus $penalty_protection_dossier_status
 * @property string|null $digital_timestamp_hash
 * @property CarbonInterface|null $digital_timestamp_at
 * @property string|null $digital_timestamp_provider
 * @property bool $digital_timestamp_qualified
 * @property string|null $digital_timestamp_token
 * @property array<string, mixed>|null $dossier_snapshot
 */
final class IpPatentBoxLedger extends BaseEnterpriseModel
{
    protected $table = 'ip_patent_box_nexus_ledgers';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'tax_regime' => TaxRegime::class,
            'penalty_protection_dossier_status' => DossierStatus::class,
            'it_recapture_8yr_tracking' => 'array',
            'dossier_snapshot' => 'array',
            'digital_timestamp_at' => 'datetime',
            'digital_timestamp_qualified' => 'boolean',
            'qualifying_rd_internal_costs' => 'decimal:2',
            'qualifying_rd_unrelated_outsourced_costs' => 'decimal:2',
            'non_qualifying_related_party_rd_costs' => 'decimal:2',
            'ip_acquisition_costs' => 'decimal:2',
            'oecd_nexus_ratio' => 'decimal:4',
            'eligible_ip_gross_income' => 'decimal:2',
            'eligible_ip_net_profit' => 'decimal:2',
            'ch_cantonal_relief_percentage' => 'decimal:2',
            'ch_tax_exempt_ip_income' => 'decimal:2',
            'ch_rd_super_deduction_extra_amount' => 'decimal:2',
            'it_super_deduction_110_amount' => 'decimal:2',
            'estimated_tax_saving_amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<IpFamily, $this> */
    public function family(): BelongsTo
    {
        return $this->belongsTo(IpFamily::class, 'ip_family_id');
    }
}
