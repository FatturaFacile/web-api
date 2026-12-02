<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Commands;

/** Returns unsold / unapproved goods to the main warehouse (outbound) or to the supplier (inbound) with a return DDT. */
final readonly class ReturnConsignmentGoodsCommand
{
    /**
     * @param  list<array{lot_position_id?: ?string, product_id?: ?string, quantity: float|int|string}>  $lines
     */
    public function __construct(
        public string $agreementId,
        public array $lines,
        public ?string $destinationWarehouseId = null,
        public ?string $notes = null,
        public ?string $userId = null,
    ) {}
}
