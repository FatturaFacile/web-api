<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Events;

/**
 * The counters of an asset were updated (manual input, MES, IoT or API): the preventive plans of the asset are evaluated.
 */
final readonly class CountersRecorded
{
    public function __construct(public string $assetId) {}
}
