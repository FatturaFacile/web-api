<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\JobCostAllocation\Domain\Enums\PostingType;
use Modules\JobCostAllocation\Domain\Exceptions\JobCostAllocationRuleViolation;

/**
 * Immutable analytical posting of an allocated amount onto a job order. A posting is never changed or deleted: a reversal writes the opposite amount in new
 * rows that point to the original ones.
 *
 * @property string $run_id
 * @property string|null $pool_id
 * @property string $project_id
 * @property PostingType $posting_type
 * @property CarbonInterface $posting_date
 * @property string $driver_base
 * @property string $weight_percentage
 * @property string $amount
 * @property string $journal_reference
 * @property string|null $reverses_posting_id
 */
final class JobIndirectCostPosting extends BaseEnterpriseModel
{
    protected $table = 'job_indirect_cost_postings';

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw JobCostAllocationRuleViolation::because('posting_is_immutable', [], 409);
        });

        self::deleting(static function (): never {
            throw JobCostAllocationRuleViolation::because('posting_is_immutable', [], 409);
        });
    }

    protected function casts(): array
    {
        return [
            'posting_type' => PostingType::class,
            'posting_date' => 'date',
            'driver_base' => 'decimal:4',
            'weight_percentage' => 'decimal:6',
            'amount' => 'decimal:2',
        ];
    }
}
