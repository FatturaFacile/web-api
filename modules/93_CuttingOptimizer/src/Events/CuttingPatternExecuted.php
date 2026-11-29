<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Events;

use Illuminate\Foundation\Events\Dispatchable;

/**
 * A cutting pattern was executed: the pieces cut for every production order (Mod 064 progress) and the stock consumed.
 */
final class CuttingPatternExecuted
{
    use Dispatchable;

    /**
     * @param  array<string, int>  $piecesByProductionOrder  production order id => pieces cut
     * @param  list<string>  $createdRemnantIds
     */
    public function __construct(
        public readonly string $jobId,
        public readonly string $patternId,
        public readonly array $piecesByProductionOrder,
        public readonly array $createdRemnantIds,
    ) {}
}
