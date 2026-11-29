<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Routing;

/**
 * A bin to visit: where it is in the warehouse. Measured coordinates (meters) win over the grid derived from the aisle,
 * bay and level numbers; the walk sequence is the last resort for the position along the aisle.
 */
final readonly class RouteStop
{
    public function __construct(
        public string $key,
        public string $zone,
        public string $aisle,
        public ?int $bay = null,
        public ?int $level = null,
        public ?float $x = null,
        public ?float $y = null,
        public ?float $z = null,
        public ?int $walkSequence = null,
        public string $binCode = '',
    ) {}
}
