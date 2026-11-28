<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Operation on the straws of the cryo tank inventory: add a batch, adjust the count, reserve, release or consume straws.
 */
final readonly class ManageCryoTankSemenInventoryCommand
{
    /**
     * @param  array<string, mixed>  $location  tank_code, canister_number, goblet_color_code, stallion_name, stallion_ueln, batch_code (ADD only)
     */
    public function __construct(
        public string $action,
        public int $quantity,
        public ?string $strawId = null,
        public array $location = [],
    ) {}
}
