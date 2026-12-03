<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Commands;

/**
 * Customer service decision on a return request: approve the eligible lines (a line approved with quantity 0 is refused) and book the prepaid return
 * label with a carrier, or reject the whole request with a reason.
 */
final readonly class ApproveRmaAndGenerateReturnLabelCommand
{
    /**
     * @param  list<array{line_id: string, approved_qty: string|int|float}>  $lines  empty approves every line in full
     */
    public function __construct(
        public string $tenantId,
        public string $rmaId,
        public ?string $userId,
        public array $lines = [],
        public ?string $carrierCode = null,
        public bool $generateLabel = true,
        public ?string $warehouseId = null,
        public ?string $rejectionReason = null,
    ) {}
}
