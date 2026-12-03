<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Commands;

/**
 * Unlocks a finalized perimeter; its stored results stay valid.
 */
final readonly class ReopenConsolidationPerimeterCommand
{
    public function __construct(public string $perimeterId, public ?string $userId = null) {}
}
