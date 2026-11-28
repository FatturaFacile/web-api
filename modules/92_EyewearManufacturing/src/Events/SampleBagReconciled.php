<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Events;

/**
 * A sample bag was reconciled: the returned, outlet and missing frames.
 */
final readonly class SampleBagReconciled
{
    public function __construct(
        public string $bagId,
        public string $reference,
        public int $returned,
        public int $outlet,
        public int $missing,
    ) {}
}
