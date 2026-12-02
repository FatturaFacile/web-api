<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\MasterProductionSchedule\Domain\Enums\TimeFenceZone;

/**
 * Puts a bucket into the Frozen, Slushy or Liquid zone. The zones are consecutive from the anchor date: the first
 * `frozenDays` days are Frozen, the next `slushyDays` days Slushy, everything after is Liquid (the liquid fence length only
 * sizes the default horizon). A bucket belongs to the zone its first day falls into, so a bucket that overlaps the frozen
 * fence is frozen, the conservative choice.
 */
final class TimeFenceClassifier
{
    public function classify(CarbonImmutable $anchor, CarbonImmutable $bucketStart, int $frozenDays, int $slushyDays): TimeFenceZone
    {
        $offset = (int) $anchor->startOfDay()->diffInDays($bucketStart->startOfDay(), false);

        return match (true) {
            $offset < max(0, $frozenDays) => TimeFenceZone::Frozen,
            $offset < max(0, $frozenDays) + max(0, $slushyDays) => TimeFenceZone::Slushy,
            default => TimeFenceZone::Liquid,
        };
    }

    /**
     * Last day of the planning window covered by the three fences, counted from the anchor.
     */
    public function windowEnd(CarbonImmutable $anchor, int $frozenDays, int $slushyDays, int $liquidDays): CarbonImmutable
    {
        return $anchor->startOfDay()->addDays(max(1, $frozenDays + $slushyDays + $liquidDays) - 1);
    }
}
