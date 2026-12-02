<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentStatus;

/**
 * Year-end premium adjustment (regolazione del premio) of a policy: certified data, calculation and the accrual posting.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $company_id
 * @property Carbon|null $created_at
 * @property Carbon|null $updated_at
 * @property Carbon|null $deleted_at
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property string|null $deleted_by
 * @property string $policy_id
 * @property int $fiscal_year
 * @property AdjustmentStatus $status
 * @property array<string, mixed>|null $extracted_data
 * @property array<string, string>|null $manual_overrides
 * @property string|null $override_notes
 * @property list<array<string, string>>|null $components
 * @property string $declared_base
 * @property string $computed_premium
 * @property bool $minimum_applied
 * @property string $final_premium
 * @property string $provisional_premium_paid
 * @property string $adjustment_delta
 * @property string $tax_rate
 * @property string $tax_amount
 * @property string $gross_delta
 * @property string $direction
 * @property string $currency
 * @property Carbon|null $extracted_at
 * @property Carbon|null $certified_at
 * @property string|null $certified_by
 * @property Carbon|null $submitted_at
 * @property Carbon|null $settled_at
 * @property string|null $settlement_reference
 * @property string|null $accrual_journal_entry_id
 * @property Carbon|null $accrual_posting_date
 * @property Carbon|null $accrual_posted_at
 */
final class PremiumAdjustment extends BaseEnterpriseModel
{
    protected $table = 'premium_adjustments';

    protected function casts(): array
    {
        return [
            'status' => AdjustmentStatus::class,
            'extracted_data' => 'array',
            'manual_overrides' => 'array',
            'components' => 'array',
            'declared_base' => 'decimal:2',
            'computed_premium' => 'decimal:2',
            'minimum_applied' => 'boolean',
            'final_premium' => 'decimal:2',
            'provisional_premium_paid' => 'decimal:2',
            'adjustment_delta' => 'decimal:2',
            'tax_rate' => 'decimal:3',
            'tax_amount' => 'decimal:2',
            'gross_delta' => 'decimal:2',
            'extracted_at' => 'datetime',
            'certified_at' => 'datetime',
            'submitted_at' => 'datetime',
            'settled_at' => 'datetime',
            'accrual_posting_date' => 'date',
            'accrual_posted_at' => 'datetime',
            'fiscal_year' => 'integer',
        ];
    }

    /** @return BelongsTo<CorporatePolicy, $this> */
    public function policy(): BelongsTo
    {
        return $this->belongsTo(CorporatePolicy::class, 'policy_id');
    }
}
