<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Support;

use Modules\JobCostAllocation\Domain\Enums\CostTier;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Domain\Enums\PostingType;

/** How the amount of one pool (or of the indirect labour) was spread over the jobs: driver bases, normalised weights and allocated amounts per job. */
final readonly class PoolAllocation
{
    /**
     * @param  numeric-string  $poolAmount
     * @param  array<string, numeric-string>  $bases  raw driver base per job
     * @param  array<string, numeric-string>  $weights  percentage per job, summing to 100 (empty when nothing was allocated)
     * @param  array<string, numeric-string>  $amounts  allocated amount per job, summing to the pool amount
     * @param  list<string>  $warnings  translation error codes (JOBCOST.ERR.<code>)
     */
    public function __construct(
        public ?string $poolId,
        public string $code,
        public string $name,
        public ?CostTier $tier,
        public PostingType $postingType,
        public DriverType $driver,
        public bool $usedFallbackDriver,
        public bool $manualBases,
        public string $poolAmount,
        public array $bases,
        public array $weights,
        public array $amounts,
        public array $warnings = [],
    ) {}

    /** @return numeric-string */
    public function allocatedTotal(): string
    {
        $total = '0.00';

        foreach ($this->amounts as $amount) {
            $total = bcadd($total, $amount, 2);
        }

        return $total;
    }

    public function isAllocated(): bool
    {
        return $this->weights !== [];
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'pool_id' => $this->poolId,
            'code' => $this->code,
            'name' => $this->name,
            'cost_tier' => $this->tier?->value,
            'posting_type' => $this->postingType->value,
            'driver_type' => $this->driver->value,
            'used_fallback_driver' => $this->usedFallbackDriver,
            'manual_bases' => $this->manualBases,
            'pool_amount' => $this->poolAmount,
            'allocated_amount' => $this->allocatedTotal(),
            'bases' => $this->bases,
            'weights' => $this->weights,
            'amounts' => $this->amounts,
            'warnings' => $this->warnings,
        ];
    }
}
