<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Services;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Domain\ValueObjects\ProRataResult;

/**
 * Pro rata temporis of a seat / GB / license change inside a billing period: delta quantity x unit price of the period x active days / days of the period.
 * The effective day counts as active (a change on the first day of the period is the whole period); an upgrade is a positive amount (charge),
 * a downgrade a negative one (credit).
 */
final class ProRataCalculator
{
    public function calculate(CarbonInterface $periodStart, CarbonInterface $periodEnd, CarbonInterface $effectiveDate, string $deltaQuantity, string $unitPrice): ProRataResult
    {
        $start = CarbonImmutable::instance($periodStart)->startOfDay();
        $end = CarbonImmutable::instance($periodEnd)->startOfDay();
        $effective = CarbonImmutable::instance($effectiveDate)->startOfDay();

        if ($end->lessThan($start)) {
            throw MspException::because('period_invalid');
        }

        if ($effective->lessThan($start) || $effective->greaterThan($end)) {
            throw MspException::because('effective_date_outside_period', ['from' => $start->toDateString(), 'to' => $end->toDateString()]);
        }

        $periodDays = (int) $start->diffInDays($end) + 1;
        $activeDays = (int) $effective->diffInDays($end) + 1;
        $ratio = Decimal::div((string) $activeDays, (string) $periodDays, 8);
        $amount = Decimal::money(Decimal::mul(Decimal::mul($deltaQuantity, $unitPrice, 8), $ratio, 8));

        return new ProRataResult($start, $end, $effective, $periodDays, $activeDays, Decimal::round($ratio, 6), $deltaQuantity, $unitPrice, $amount);
    }
}
