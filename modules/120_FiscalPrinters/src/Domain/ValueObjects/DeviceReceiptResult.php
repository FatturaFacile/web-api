<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\ValueObjects;

/**
 * What a fiscal device answered to a receipt: accepted or refused, and the numbers it assigned (the Z closure it belongs to and its progressive
 * number). A device that does not number its receipts (a Swiss ESC/POS printer) leaves them null.
 */
final readonly class DeviceReceiptResult
{
    public function __construct(
        public bool $accepted,
        public ?int $progressiveNumber,
        public ?int $zClosureNumber,
        public ?string $message = null,
    ) {}
}
