<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\ValueObjects\BinSlot;

/**
 * What the tire hotel needs from the warehouse: the bins and a free one to put a set away. The inventory module answers through InventoryBinGateway.
 */
interface TireBinGateway
{
    /**
     * Every bin of the warehouse topology (unlocked and locked), ordered by zone, aisle, rack, shelf, bin.
     *
     * @return list<BinSlot>
     */
    public function bins(): array;

    public function find(string $binId): ?BinSlot;

    /**
     * A bin with free capacity: the preferred zones first, then the first free one; null when the warehouse is full or has no bin.
     */
    public function allocate(SeasonType $season): ?BinSlot;

    /**
     * Whether the bin has room for one more set.
     */
    public function hasRoom(string $binId): bool;

    /**
     * Lays out a tire rack zone (aisles, racks, shelves, bins) in the default warehouse; returns the number of bins created (0 when the zone exists or the
     * company has no warehouse).
     */
    public function provisionRack(string $zoneCode, int $aisles, int $racks, int $shelves, int $bins): int;
}
