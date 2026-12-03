<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\CorporateInsurance\Domain\Enums\ClaimDirection;
use Modules\CorporateInsurance\Domain\Enums\ClaimStatus;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;

/**
 * Claim dossier (pratica di sinistro): damage suffered or third-party liability, appraisal, deductible calculation and the indemnity collected.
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
 * @property string|null $claim_number
 * @property string $dossier_code
 * @property ClaimDirection $direction
 * @property ClaimStatus $status
 * @property CoveredAssetType|null $asset_type
 * @property string|null $asset_id
 * @property string|null $asset_label
 * @property Carbon $event_date
 * @property Carbon|null $notified_at
 * @property string $description
 * @property string|null $location
 * @property array<string, string|null>|null $authority_report
 * @property list<array<string, mixed>>|null $attachments
 * @property string $currency
 * @property string $initial_damage_estimate
 * @property string|null $cost_center_id
 * @property string|null $repair_order_reference
 * @property string|null $appraisal_recognized_amount
 * @property Carbon|null $appraisal_date
 * @property string|null $loss_adjuster_name
 * @property string $deductible_applied
 * @property string $uncovered_applied
 * @property string $net_indemnity_expected
 * @property string $indemnity_collected
 * @property string|null $receivable_journal_entry_id
 * @property Carbon|null $approved_at
 * @property Carbon|null $closed_at
 * @property string|null $rejection_reason
 * @property string|null $repair_cost_total
 * @property string|null $appraisal_fee_total
 */
final class CorporateClaim extends BaseEnterpriseModel
{
    protected $table = 'corporate_claims';

    protected function casts(): array
    {
        return [
            'direction' => ClaimDirection::class,
            'status' => ClaimStatus::class,
            'asset_type' => CoveredAssetType::class,
            'event_date' => 'date',
            'notified_at' => 'date',
            'authority_report' => 'array',
            'attachments' => 'array',
            'initial_damage_estimate' => 'decimal:2',
            'appraisal_recognized_amount' => 'decimal:2',
            'appraisal_date' => 'date',
            'deductible_applied' => 'decimal:2',
            'uncovered_applied' => 'decimal:2',
            'net_indemnity_expected' => 'decimal:2',
            'indemnity_collected' => 'decimal:2',
            'approved_at' => 'date',
            'closed_at' => 'date',
        ];
    }

    /** @return BelongsTo<CorporatePolicy, $this> */
    public function policy(): BelongsTo
    {
        return $this->belongsTo(CorporatePolicy::class, 'policy_id');
    }

    /** @return HasMany<ClaimCost, $this> */
    public function costs(): HasMany
    {
        return $this->hasMany(ClaimCost::class, 'claim_id');
    }
}
