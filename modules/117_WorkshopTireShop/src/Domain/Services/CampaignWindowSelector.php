<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;

/**
 * Which reminder windows hit a given day. A window hits when today is exactly `window` days before the occurrence: the due date of an inspection or the
 * start of a season. The scheduler runs daily, so each window fires once; the unique key of the dispatch makes a second run of the same day harmless.
 */
final class CampaignWindowSelector
{
    /**
     * The window (days before the due date) that falls today, or null.
     *
     * @param  list<int>  $windows
     */
    public function inspectionWindow(CarbonImmutable $today, ?CarbonImmutable $dueDate, array $windows): ?int
    {
        if ($dueDate === null) {
            return null;
        }

        $daysLeft = (int) $today->startOfDay()->diffInDays($dueDate->startOfDay(), false);

        return in_array($daysLeft, $windows, true) ? $daysLeft : null;
    }

    /**
     * The season switches that have a window today: the stored set of the season that starts is brought out.
     *
     * @param  list<int>  $windows
     * @param  array{summer_from: string, winter_from: string}  $switch  month-day of the start of each season ("03-15", "10-01")
     * @return list<array{season: SeasonType, window: int, switch_date: CarbonImmutable}>
     */
    public function seasonHits(CarbonImmutable $today, array $windows, array $switch): array
    {
        $today = $today->startOfDay();
        $hits = [];

        foreach ([[SeasonType::SUMMER, $switch['summer_from']], [SeasonType::WINTER, $switch['winter_from']]] as [$season, $monthDay]) {
            $date = $this->nextOccurrence($today, $monthDay);
            $daysLeft = (int) $today->diffInDays($date, false);

            if (in_array($daysLeft, $windows, true)) {
                $hits[] = ['season' => $season, 'window' => $daysLeft, 'switch_date' => $date];
            }
        }

        return $hits;
    }

    /**
     * The first date on or after today with the month and day.
     */
    public function nextOccurrence(CarbonImmutable $today, string $monthDay): CarbonImmutable
    {
        [$month, $day] = array_map('intval', explode('-', $monthDay));
        $candidate = $this->dateOf($today->year, $month, $day);

        return $candidate->lessThan($today->startOfDay()) ? $this->dateOf($today->year + 1, $month, $day) : $candidate;
    }

    private function dateOf(int $year, int $month, int $day): CarbonImmutable
    {
        $first = CarbonImmutable::create($year, $month, 1)->startOfDay();

        return $first->setDay(min($day, $first->daysInMonth));
    }
}
