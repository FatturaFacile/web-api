<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\ValueObjects;

/**
 * Identity of a planned item across the upstream modules: the manufacturing item (Mod 060), its catalog product (sales orders,
 * forecasts) and the warehouse the plan is made for.
 */
final readonly class ItemRef
{
    public function __construct(public string $mfgItemId, public ?string $productId, public ?string $warehouseId) {}
}
