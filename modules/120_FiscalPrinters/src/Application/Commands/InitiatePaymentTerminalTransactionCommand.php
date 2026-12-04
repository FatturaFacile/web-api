<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Commands;

/**
 * Send an exact amount to the EFT/POS terminal of a device (or generate the TWINT QR code), without the cashier typing it again.
 */
final readonly class InitiatePaymentTerminalTransactionCommand
{
    public function __construct(
        public string $fiscalDeviceId,
        public string $amount,
        public ?string $currency = null,
        public ?string $posOrderId = null,
    ) {}
}
