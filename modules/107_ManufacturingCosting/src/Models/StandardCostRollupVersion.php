<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\ManufacturingCosting\Domain\Enums\RollupStatus;
use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;

/**
 * A versioned multi-level standard cost rollup. A simulated version can be recalculated and deleted; a frozen version is immutable: its figures are the
 * standard costs of the fiscal year, only one frozen version per tenant is active at a time over an effective period.
 *
 * @property string $code
 * @property string $name
 * @property int $fiscal_year
 * @property Carbon $effective_from
 * @property Carbon|null $effective_to
 * @property RollupStatus $status
 * @property ValuationStandard $valuation_standard
 * @property string $currency_code
 * @property string|null $notes
 * @property list<string>|null $root_item_ids
 * @property int $items_count
 * @property int $nodes_count
 * @property string $total_standard_value
 * @property Carbon|null $calculated_at
 * @property Carbon|null $frozen_at
 * @property string|null $frozen_by
 * @property string|null $created_by
 */
final class StandardCostRollupVersion extends BaseEnterpriseModel
{
    protected $table = 'standard_cost_rollup_versions';

    protected static function booted(): void
    {
        // A frozen version is never modified (only archived) nor deleted.
        self::updating(static function (self $version): void {
            $original = (string) $version->getOriginal('status');
            if ($original === RollupStatus::FrozenActive->value && $version->status !== RollupStatus::Archived) {
                throw ManufacturingCostingException::conflict('version_frozen', ['code' => $version->code]);
            }
            if ($original === RollupStatus::Archived->value) {
                throw ManufacturingCostingException::conflict('version_archived', ['code' => $version->code]);
            }
        });
        self::deleting(static function (self $version): void {
            if ($version->status !== RollupStatus::Simulated) {
                throw ManufacturingCostingException::conflict('version_frozen', ['code' => $version->code]);
            }
        });
    }

    protected function casts(): array
    {
        return [
            'fiscal_year' => 'integer',
            'effective_from' => 'date:Y-m-d',
            'effective_to' => 'date:Y-m-d',
            'status' => RollupStatus::class,
            'valuation_standard' => ValuationStandard::class,
            'root_item_ids' => 'array',
            'items_count' => 'integer',
            'nodes_count' => 'integer',
            'total_standard_value' => 'decimal:4',
            'calculated_at' => 'datetime',
            'frozen_at' => 'datetime',
        ];
    }

    public function isFrozen(): bool
    {
        return $this->status === RollupStatus::FrozenActive;
    }

    /**
     * @return HasMany<StandardCostItemBreakdown, $this>
     */
    public function breakdowns(): HasMany
    {
        return $this->hasMany(StandardCostItemBreakdown::class, 'rollup_version_id');
    }

    /**
     * @return HasMany<StandardCostRollupNode, $this>
     */
    public function nodes(): HasMany
    {
        return $this->hasMany(StandardCostRollupNode::class, 'rollup_version_id');
    }
}
