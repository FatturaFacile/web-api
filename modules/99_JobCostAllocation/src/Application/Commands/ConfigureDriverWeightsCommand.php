<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Commands;

/** Type the manual driver bases (machine hours, workshop square meters, custom percentage) of a pool for one period. */
final readonly class ConfigureDriverWeightsCommand
{
    /**
     * @param  list<array{project_id: string, raw_base_value: numeric-string|int|float}>  $bases
     */
    public function __construct(public string $poolId, public int $year, public int $month, public array $bases, public ?string $userId = null) {}
}
