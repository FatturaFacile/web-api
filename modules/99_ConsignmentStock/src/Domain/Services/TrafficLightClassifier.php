<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Services;

use DateTimeImmutable;
use Modules\ConsignmentStock\Domain\Enums\TrafficLight;

/** The 365-day traffic light: green above 30 days, amber up to 30 days, red up to 7 days and once the deadline has passed. */
final class TrafficLightClassifier
{
    public const int AMBER_DAYS = 30;

    public const int RED_DAYS = 7;

    public function classify(int $daysRemaining): TrafficLight
    {
        return match (true) {
            $daysRemaining <= self::RED_DAYS => TrafficLight::Red,
            $daysRemaining <= self::AMBER_DAYS => TrafficLight::Amber,
            default => TrafficLight::Green,
        };
    }

    /** Whole calendar days from `$today` to the deadline; negative once the deadline has passed. */
    public function daysRemaining(DateTimeImmutable $today, DateTimeImmutable $deadline): int
    {
        return (int) $today->setTime(0, 0)->diff($deadline->setTime(0, 0))->format('%r%a');
    }
}
