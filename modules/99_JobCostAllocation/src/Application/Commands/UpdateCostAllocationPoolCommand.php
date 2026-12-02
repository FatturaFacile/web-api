<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Commands;

/** Change an overhead cost pool; only the given attributes change. */
final readonly class UpdateCostAllocationPoolCommand
{
    /**
     * @param  array<string, mixed>  $attributes
     */
    public function __construct(public string $poolId, public array $attributes, public ?string $userId = null) {}
}
