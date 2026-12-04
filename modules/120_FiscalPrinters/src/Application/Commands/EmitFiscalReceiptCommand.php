<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Commands;

/**
 * Emit a sale receipt on a fiscal device. `data` carries what the till sent: `pos_order_id` or `lines`, the tender split, `lottery_code`,
 * `customer_tax_id` and `payment_terminal_transaction_id`.
 */
final readonly class EmitFiscalReceiptCommand
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function __construct(
        public string $fiscalDeviceId,
        public array $data,
        public ?string $userId = null,
    ) {}
}
