<?php

declare(strict_types=1);

namespace Modules\Cmms\Events;

use Illuminate\Foundation\Events\Dispatchable;

/**
 * A meter reading was stored for an asset: the usage based maintenance plans of the asset are evaluated against the new counter.
 */
final class MeterReadingRecorded
{
    use Dispatchable;

    public function __construct(public readonly string $assetId, public readonly float $reading) {}
}
