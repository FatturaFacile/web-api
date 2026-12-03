<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IntellectualProperty\Domain\Enums\StatementStatus;

/**
 * @property string $agreement_id
 * @property string $statement_number
 * @property CarbonInterface $period_start
 * @property CarbonInterface $period_end
 * @property string $gross_sales_amount
 * @property string $deductions_amount
 * @property string $net_royalty_base_amount
 * @property string $units_sold
 * @property list<array<string, mixed>>|null $tier_breakdown
 * @property string $calculated_royalty_amount
 * @property string $advance_recouped_amount
 * @property string $net_royalty_after_recoupment
 * @property string $minimum_guarantee_target
 * @property string $minimum_guarantee_shortfall_amount
 * @property string $total_payable_or_receivable_gross
 * @property string $withholding_tax_rate
 * @property string $withholding_tax_amount
 * @property string $net_settlement_amount
 * @property string $currency
 * @property string|null $generated_invoice_id
 * @property string|null $generated_invoice_type
 * @property array<string, mixed>|null $source_data
 * @property StatementStatus $status
 * @property CarbonInterface|null $confirmed_at
 */
final class IpRoyaltyStatement extends BaseEnterpriseModel
{
    protected $table = 'ip_royalty_statements';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'status' => StatementStatus::class,
            'period_start' => 'date:Y-m-d',
            'period_end' => 'date:Y-m-d',
            'tier_breakdown' => 'array',
            'source_data' => 'array',
            'confirmed_at' => 'datetime',
            'gross_sales_amount' => 'decimal:2',
            'deductions_amount' => 'decimal:2',
            'net_royalty_base_amount' => 'decimal:2',
            'units_sold' => 'decimal:4',
            'calculated_royalty_amount' => 'decimal:2',
            'advance_recouped_amount' => 'decimal:2',
            'net_royalty_after_recoupment' => 'decimal:2',
            'minimum_guarantee_target' => 'decimal:2',
            'minimum_guarantee_shortfall_amount' => 'decimal:2',
            'total_payable_or_receivable_gross' => 'decimal:2',
            'withholding_tax_rate' => 'decimal:2',
            'withholding_tax_amount' => 'decimal:2',
            'net_settlement_amount' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<IpLicensingAgreement, $this> */
    public function agreement(): BelongsTo
    {
        return $this->belongsTo(IpLicensingAgreement::class, 'agreement_id');
    }
}
