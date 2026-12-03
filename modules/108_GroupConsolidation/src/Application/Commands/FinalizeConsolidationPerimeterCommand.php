<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Commands;

/**
 * Locks an executed perimeter: its inputs and results can no longer change until it is reopened.
 */
final readonly class FinalizeConsolidationPerimeterCommand
{
    public function __construct(public string $perimeterId, public bool $force = false, public ?string $userId = null) {}
}
