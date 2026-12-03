<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Events;

use Illuminate\Foundation\Events\Dispatchable;

/**
 * A return was settled with a refund (credit note or store credit). Listeners reverse the agent commissions and the loyalty points of the original
 * sale in proportion to `$ratio`, the refunded share of the value of that sale (decimal string, 0 to 1).
 */
final readonly class RmaRefundSettled
{
    use Dispatchable;

    public function __construct(
        public string $rmaId,
        public string $tenantId,
        public string $ratio,
    ) {}
}
