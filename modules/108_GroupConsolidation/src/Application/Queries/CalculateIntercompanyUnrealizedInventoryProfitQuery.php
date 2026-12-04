<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Queries;

/**
 * Previews the unrealized profit of the intercompany inventory and fixed asset lots of a perimeter and the deferred tax asset it creates (nothing is stored).
 */
final readonly class CalculateIntercompanyUnrealizedInventoryProfitQuery
{
    public function __construct(public string $perimeterId) {}
}
