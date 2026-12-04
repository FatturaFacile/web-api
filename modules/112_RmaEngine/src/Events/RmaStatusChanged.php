<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Events;

use Illuminate\Foundation\Events\Dispatchable;
use Modules\RmaEngine\Domain\Enums\RmaStatus;

/**
 * A return moved to a new status. Notification listeners (customer portal, e-commerce, POS, mobile WMS) subscribe to it.
 */
final readonly class RmaStatusChanged
{
    use Dispatchable;

    public function __construct(
        public string $rmaId,
        public string $tenantId,
        public RmaStatus $from,
        public RmaStatus $to,
    ) {}
}
