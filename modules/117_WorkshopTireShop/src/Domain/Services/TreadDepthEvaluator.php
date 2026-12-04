<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Services;

use Modules\WorkshopTireShop\Domain\Enums\AlertSeverity;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\Enums\WheelPosition;
use Modules\WorkshopTireShop\Domain\ValueObjects\TreadAlert;

/**
 * Tread depth warnings of a tire set, wheel by wheel (FL, FR, RL, RR).
 * Below the legal minimum (1.6 mm): danger. Below the winter recommendation (4.0 mm): warning, for winter and all season sets only. A depth exactly equal to a
 * threshold is not below it. A wheel without a reading raises nothing.
 */
final readonly class TreadDepthEvaluator
{
    public function __construct(private float $legalMinimumMm = 1.6, private float $winterRecommendedMm = 4.0)
    {
    }

    /**
     * @param  array<string, float|int|string|null>  $depthsByPosition  keyed by the wheel position value (fl, fr, rl, rr)
     * @return list<TreadAlert>
     */
    public function evaluate(SeasonType $season, array $depthsByPosition): array
    {
        $alerts = [];

        foreach (WheelPosition::cases() as $position) {
            $reading = $depthsByPosition[$position->value] ?? null;

            if ($reading === null || $reading === '') {
                continue;
            }

            $depth = round((float) $reading, 1);

            if ($depth < $this->legalMinimumMm) {
                $alerts[] = new TreadAlert($position, TreadAlert::BELOW_LEGAL_MINIMUM, AlertSeverity::DANGER, $depth, $this->legalMinimumMm);

                continue;
            }

            if ($season->isWinterRated() && $depth < $this->winterRecommendedMm) {
                $alerts[] = new TreadAlert($position, TreadAlert::BELOW_WINTER_RECOMMENDED, AlertSeverity::WARNING, $depth, $this->winterRecommendedMm);
            }
        }

        return $alerts;
    }
}
