<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * OIC 16 deferred income of a dossier: grant revenue released in proportion to the depreciation of the year.
 *
 * @property string $dossier_id
 * @property string $fixed_asset_id
 * @property int $fiscal_year
 * @property string $asset_depreciation_rate_pct
 * @property string $asset_depreciation_amount
 * @property string $grant_revenue_recognized_amount
 * @property string $remaining_deferred_income_balance
 * @property string|null $journal_entry_id
 * @property bool $is_posted
 */
final class DeferredIncomeSchedule extends BaseEnterpriseModel
{
    protected $table = 'grants_deferred_income_schedules_oic16';

    protected function casts(): array
    {
        return [
            'asset_depreciation_rate_pct' => 'decimal:4',
            'asset_depreciation_amount' => 'decimal:2',
            'grant_revenue_recognized_amount' => 'decimal:2',
            'remaining_deferred_income_balance' => 'decimal:2',
            'is_posted' => 'boolean',
        ];
    }

    /** @return BelongsTo<Transition50Dossier, $this> */
    public function dossier(): BelongsTo
    {
        return $this->belongsTo(Transition50Dossier::class, 'dossier_id');
    }
}
