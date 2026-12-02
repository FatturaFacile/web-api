<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Commands;

/** Create an overhead cost pool; the attributes are the validated fields of the pool form. */
final readonly class CreateCostAllocationPoolCommand
{
    /**
     * @param  array<string, mixed>  $attributes
     */
    public function __construct(public array $attributes, public ?string $userId = null) {}
}
