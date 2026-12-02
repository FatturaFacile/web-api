<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Support;

use Carbon\CarbonImmutable;
use InvalidArgumentException;

/**
 * Parses iCal RRULE strings (e.g. FREQ=MONTHLY;INTERVAL=3;COUNT=12;UNTIL=20281231) and computes the next occurrence.
 */
final class RecurrenceRuleCalculator
{
    /**
     * @return array{freq: string, interval: int, count: ?int, until: ?CarbonImmutable}
     */
    public static function parse(string $rrule): array
    {
        $parts = array_filter(explode(';', strtoupper(trim($rrule))));
        $map = [];

        foreach ($parts as $part) {
            if (! str_contains($part, '=')) {
                continue;
            }
            [$key, $value] = explode('=', $part, 2);
            $map[trim($key)] = trim($value);
        }

        $freq = $map['FREQ'] ?? '';
        if (! in_array($freq, ['DAILY', 'WEEKLY', 'MONTHLY', 'QUARTERLY', 'YEARLY'], true)) {
            throw new InvalidArgumentException("Unsupported RRULE frequency [{$freq}].");
        }

        $interval = isset($map['INTERVAL']) ? max(1, (int) $map['INTERVAL']) : 1;
        $count = isset($map['COUNT']) ? max(1, (int) $map['COUNT']) : null;
        $until = isset($map['UNTIL']) ? CarbonImmutable::parse($map['UNTIL'])->startOfDay() : null;

        return [
            'freq' => $freq,
            'interval' => $interval,
            'count' => $count,
            'until' => $until,
        ];
    }

    public static function nextDueDate(CarbonImmutable $currentDueDate, string $rrule): ?CarbonImmutable
    {
        $parsed = self::parse($rrule);
        $interval = $parsed['interval'];

        $next = match ($parsed['freq']) {
            'DAILY' => $currentDueDate->addDays($interval),
            'WEEKLY' => $currentDueDate->addWeeks($interval),
            'MONTHLY' => $currentDueDate->addMonthsNoOverflow($interval),
            'QUARTERLY' => $currentDueDate->addMonthsNoOverflow($interval * 3),
            'YEARLY' => $currentDueDate->addYearsNoOverflow($interval),
            default => throw new InvalidArgumentException("Unsupported RRULE frequency [{$parsed['freq']}]."),
        };

        if ($parsed['until'] !== null && $next->gt($parsed['until'])) {
            return null;
        }

        return $next;
    }
}
