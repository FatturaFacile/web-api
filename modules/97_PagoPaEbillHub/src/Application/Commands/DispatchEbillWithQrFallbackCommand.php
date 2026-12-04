<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

/**
 * Sends an invoice as eBill through the biller of its issuing company; when the recipient does not take eBills (or `forceFallback` is set) the invoice goes
 * out through the fallback channel of the biller instead (e-mail with the QR-bill, postal queue, or both).
 */
final readonly class DispatchEbillWithQrFallbackCommand
{
    public function __construct(
        public string $invoiceId,
        public ?string $billerProfileId = null,
        public bool $forceFallback = false,
        public ?string $userId = null,
    ) {}
}
