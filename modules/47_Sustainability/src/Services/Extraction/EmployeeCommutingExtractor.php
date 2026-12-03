<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

use Carbon\CarbonImmutable;
use Modules\Sustainability\Support\Decimal;

/**
 * Scope 3 category 7 (employee commuting) estimated from the HR module (Mod 068): the full-time equivalents employed during the
 * period, the working days of the period and the configurable commuting profile (average one-way distance and the share of
 * employees commuting by car and by public transport, config/sustainability.php). One estimated line per mode, dated at the end of
 * the period; the line is replaced on every recalculation.
 */
final class EmployeeCommutingExtractor implements EmissionSourceExtractor
{
    use QueriesSourceTables;

    /** @var array<string, string> profile share => activity type */
    private const array Modes = ['car' => 'employee_commuting_car', 'transit' => 'employee_commuting_transit'];

    public function key(): string
    {
        return 'commuting';
    }

    public function extract(string $tenantId, CarbonImmutable $from, CarbonImmutable $to, string $region): ExtractionResult
    {
        $result = new ExtractionResult;
        $employees = $this->source('hr_employees', 'e', $tenantId);

        if ($employees === null) {
            return $result;
        }

        $rows = $employees
            ->whereDate('e.hire_date', '<=', $to->toDateString())
            ->where(static fn ($query) => $query->whereNull('e.termination_date')->orWhereDate('e.termination_date', '>=', $from->toDateString()))
            ->select(['e.id', 'e.hire_date', 'e.termination_date', 'e.fte_ratio'])
            ->get();

        $periodDays = (int) round($from->startOfDay()->diffInDays($to->startOfDay())) + 1;
        $yearDays = $from->isLeapYear() ? 366 : 365;
        $fteDays = '0';

        foreach ($rows as $row) {
            $start = max($from->startOfDay(), CarbonImmutable::parse((string) $row->hire_date)->startOfDay());
            $end = $row->termination_date === null ? $to->startOfDay() : min($to->startOfDay(), CarbonImmutable::parse((string) $row->termination_date)->startOfDay());
            $days = (int) round($start->diffInDays($end)) + 1;

            if ($days > 0) {
                $ratio = $row->fte_ratio === null ? '1' : (string) $row->fte_ratio;
                $fteDays = Decimal::add($fteDays, Decimal::mul((string) min($days, $periodDays), $ratio));
            }
        }

        if (! Decimal::isPositive($fteDays)) {
            return $result;
        }

        $workingDays = (string) config('sustainability.commuting.working_days_per_year');
        $oneWayKm = (string) config('sustainability.commuting.average_one_way_km');
        $workingFteYears = Decimal::mul(Decimal::div($fteDays, (string) $yearDays), $workingDays);
        $totalKm = Decimal::mul(Decimal::mul($workingFteYears, '2'), $oneWayKm);
        $date = $to->toDateString();

        foreach (self::Modes as $share => $type) {
            $fraction = (string) config("sustainability.commuting.shares.{$share}");
            $quantity = Decimal::round(Decimal::mul($totalKm, $fraction), 2);

            if (! Decimal::isPositive($quantity)) {
                continue;
            }

            $result->add([
                'activity_type' => $type,
                'quantity' => $quantity,
                'unit' => 'km',
                'activity_date' => $date,
                'region' => $region,
                'source_type' => 'hr_commuting_profile',
                'source_id' => $this->derivedId($tenantId, $from->toDateString(), $date, $share),
                'source_document_number' => null,
                'source_document_date' => $date,
                'site' => null,
                'reference' => $share,
                'data_quality' => 'estimated',
                'audit_trail_metadata' => [
                    'source_module' => 'human_resources',
                    'estimation_method' => 'commuting_profile',
                    'fte_days' => Decimal::round($fteDays, 2),
                    'working_days_per_year' => $workingDays,
                    'average_one_way_km' => $oneWayKm,
                    'mode_share' => $fraction,
                ],
            ]);
        }

        return $result;
    }
}
