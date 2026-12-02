<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Events;

/**
 * A debt position reached the national node and its payment notice PDF was stored. Listeners (courtesy PDF of the invoice, SDI attachments, mail) must
 * not throw: the publication is already done.
 */
final readonly class PagoPaDebtPositionPublished
{
    public function __construct(
        public string $debtPositionId,
        public ?string $invoiceId,
        public string $tenantId,
    ) {}
}
