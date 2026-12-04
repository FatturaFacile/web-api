<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

/**
 * A bin of the warehouse (inventory module) as the tire hotel sees it.
 */
final readonly class BinSlot
{
    public function __construct(
        public string $id,
        public string $code,
        public string $barcode,
        public ?string $zoneCode,
        public ?string $aisleCode,
        public ?string $rackCode,
        public ?string $shelfCode,
        public int $capacitySets,
        public bool $isLocked = false,
        public ?float $x = null,
        public ?float $y = null,
    ) {
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'id' => $this->id, 'code' => $this->code, 'barcode' => $this->barcode, 'zone_code' => $this->zoneCode, 'aisle_code' => $this->aisleCode,
            'rack_code' => $this->rackCode, 'shelf_code' => $this->shelfCode, 'capacity_sets' => $this->capacitySets, 'is_locked' => $this->isLocked,
            'x' => $this->x, 'y' => $this->y,
        ];
    }
}
