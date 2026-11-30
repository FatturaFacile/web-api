<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\FindingFlag;

/**
 * Result line of a reconciliation run: unbilled customer or seats, over-billing, margin leak or a match.
 *
 * @property FindingFlag $flag
 * @property string $distributor_quantity
 * @property string $billed_quantity
 * @property string $unit_cost
 * @property string $unit_price
 * @property string $cost_total
 * @property string $revenue_total
 * @property string $margin_percent
 * @property string $leakage_amount
 * @property Carbon|null $resolved_at
 */
final class MspReconciliationFinding extends BaseEnterpriseModel
{
    protected $table = 'msp_reconciliation_findings';

    protected function casts(): array
    {
        return [
            'flag' => FindingFlag::class,
            'distributor_quantity' => 'decimal:2',
            'billed_quantity' => 'decimal:2',
            'unit_cost' => 'decimal:4',
            'unit_price' => 'decimal:4',
            'cost_total' => 'decimal:2',
            'revenue_total' => 'decimal:2',
            'margin_percent' => 'decimal:2',
            'leakage_amount' => 'decimal:2',
            'resolved_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<MspReconciliationRun, $this>
     */
    public function run(): BelongsTo
    {
        return $this->belongsTo(MspReconciliationRun::class, 'msp_reconciliation_run_id');
    }
}
