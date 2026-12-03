<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Commands;

/**
 * The partner declares the goods taken from the consignment stock (mode "direct": consumed quantities) or the shelf is counted (mode "shelf_difference":
 * Consumed = RemainingOpenQty - CountedRemainingQty). The consumption is allocated FIFO and invoiced (or ordered, for a passive consignment).
 */
final readonly class DeclareConsignmentConsumptionAndInvoiceCommand
{
    public const string MODE_DIRECT = 'direct';

    public const string MODE_SHELF_DIFFERENCE = 'shelf_difference';

    /**
     * @param  list<array{product_id: string, consumed_qty?: float|int|string|null, counted_remaining_qty?: float|int|string|null}>  $lines
     */
    public function __construct(
        public string $agreementId,
        public string $mode,
        public array $lines,
        public ?string $periodDate = null,
        public ?string $notes = null,
        public ?string $reportedByUserId = null,
        public bool $preview = false,
    ) {}
}
