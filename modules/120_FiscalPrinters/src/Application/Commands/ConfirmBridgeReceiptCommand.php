<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Commands;

/**
 * The local bridge confirms what the printer answered to the payload of a pending emission.
 */
final readonly class ConfirmBridgeReceiptCommand
{
    public function __construct(
        public string $emissionId,
        public string $rawDeviceResponse,
    ) {}
}
