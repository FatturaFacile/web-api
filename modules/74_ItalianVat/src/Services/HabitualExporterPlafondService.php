<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\Event;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\ItalianVat\Events\PlafondExceeded;
use Modules\ItalianVat\Models\VatRegisterEntry;

/**
 * Plafond of the company as a habitual exporter (art. 8 c. 1 lett. c and art. 2 DL 746/1983): the amount of purchases and
 * imports it can make without VAT on a declaration of intent, equal to its export turnover. Two reference modes:
 *
 *  - fixed calendar year: the plafond of year Y is the export turnover of year Y-1; the purchases without VAT counted are
 *    those from 1 January of Y to the date of the check;
 *  - mobile twelve months: the plafond at a date is the export turnover of the twelve whole months before the month of the
 *    date; the purchases without VAT counted are those of the same twelve months window moved to include the date, that
 *    is the twelve months ending with the month of the date.
 *
 * The turnover is read from the sales register (exports and assimilated operations, credit notes subtract) and the
 * purchases without VAT from the purchases register (nature N3.5, the operations under a declaration of intent). When the
 * purchases exceed the plafond the excess must be regularized: a self-invoice (TD21) with the VAT and payment of the tax
 * by the 15th of the month after the excess (the splafonamento).
 */
final class HabitualExporterPlafondService
{
    public const string CALENDAR_YEAR = 'calendar_year';

    public const string MOBILE_12_MONTHS = 'mobile_12_months';

    /** Natures of the operations that make the plafond: exports (N3.1), intra-EU supplies (N3.2), San Marino (N3.3), assimilated (N3.4). */
    public const array EXPORT_NATURES = ['N3.1', 'N3.2', 'N3.3', 'N3.4'];

    /** Nature of the purchases without VAT on a declaration of intent. */
    public const string INTENT_NATURE = 'N3.5';

    /** Share of the plafond used from which the status becomes a warning. */
    private const string WARNING_THRESHOLD = '80';

    /**
     * @return list<string>
     */
    public static function modes(): array
    {
        return [self::CALENDAR_YEAR, self::MOBILE_12_MONTHS];
    }

    /**
     * @return array{mode: string, as_of: string, reference_period: array{from: string, to: string}, usage_period: array{from: string, to: string}, export_turnover: string, plafond: string, used: string, residual: string, usage_percentage: string, status: string, exceeded: bool, excess: string, regularization_deadline: string|null, period_key: string}
     */
    public function assess(string $tenantId, string $mode, CarbonImmutable $asOf): array
    {
        $asOf = $asOf->startOfDay();
        [$refFrom, $refTo, $useFrom, $useTo] = $this->periods($mode, $asOf);

        $turnover = $this->sum($tenantId, 'sales', $refFrom, $refTo, self::EXPORT_NATURES);
        $plafond = Decimal::isNegative($turnover) ? '0.00' : Decimal::round2($turnover);
        $used = Decimal::round2($this->sum($tenantId, 'purchases', $useFrom, $useTo, [self::INTENT_NATURE]));
        $residual = Decimal::round2(Decimal::sub($plafond, $used));
        $exceeded = Decimal::isNegative($residual);
        $usage = Decimal::isPositive($plafond)
            ? Decimal::round2(Decimal::div(Decimal::mul($used, '100'), $plafond))
            : (Decimal::isPositive($used) ? '100.00' : '0.00');

        return [
            'mode' => $mode,
            'as_of' => $asOf->toDateString(),
            'reference_period' => ['from' => $refFrom->toDateString(), 'to' => $refTo->toDateString()],
            'usage_period' => ['from' => $useFrom->toDateString(), 'to' => $useTo->toDateString()],
            'export_turnover' => Decimal::round2($turnover),
            'plafond' => $plafond,
            'used' => $used,
            'residual' => $exceeded ? '0.00' : $residual,
            'usage_percentage' => $usage,
            'status' => match (true) {
                $exceeded => 'exceeded',
                Decimal::compare($used, $plafond) === 0 && Decimal::isPositive($plafond) => 'exhausted',
                Decimal::compare($usage, self::WARNING_THRESHOLD) >= 0 => 'warning',
                default => 'ok',
            },
            'exceeded' => $exceeded,
            'excess' => $exceeded ? Decimal::round2(Decimal::sub($used, $plafond)) : '0.00',
            'regularization_deadline' => $exceeded ? $asOf->addMonthNoOverflow()->day(15)->toDateString() : null,
            'period_key' => $mode === self::CALENDAR_YEAR ? 'Y'.$asOf->year : 'M'.$asOf->format('Y-m'),
        ];
    }

    /**
     * Checks the plafond at a date and, when the purchases exceed it, raises the splafonamento event (alert and TD21 draft
     * hook). The event carries a period key, so its listeners are idempotent: a second evaluation of the same period is
     * the same event.
     *
     * @return array<string, mixed> the assessment
     */
    public function evaluate(string $tenantId, string $mode, CarbonImmutable $asOf): array
    {
        $assessment = $this->assess($tenantId, $mode, $asOf);

        if ($assessment['exceeded']) {
            Event::dispatch(new PlafondExceeded(
                $tenantId,
                $mode,
                $assessment['period_key'],
                $assessment['plafond'],
                $assessment['used'],
                $assessment['excess'],
                $assessment['as_of'],
                (string) $assessment['regularization_deadline'],
            ));
        }

        return $assessment;
    }

    /**
     * @return array{0: CarbonImmutable, 1: CarbonImmutable, 2: CarbonImmutable, 3: CarbonImmutable} reference from/to, usage from/to
     */
    private function periods(string $mode, CarbonImmutable $asOf): array
    {
        if ($mode === self::MOBILE_12_MONTHS) {
            $monthStart = $asOf->startOfMonth();

            return [$monthStart->subMonths(12), $monthStart->subDay(), $monthStart->subMonths(11), $asOf->endOfMonth()->startOfDay()];
        }

        return [
            CarbonImmutable::create($asOf->year - 1, 1, 1)->startOfDay(),
            CarbonImmutable::create($asOf->year - 1, 12, 31)->startOfDay(),
            CarbonImmutable::create($asOf->year, 1, 1)->startOfDay(),
            $asOf,
        ];
    }

    /**
     * @param  list<string>  $natures
     */
    private function sum(string $tenantId, string $registerType, CarbonImmutable $from, CarbonImmutable $to, array $natures): string
    {
        $total = '0';

        VatRegisterEntry::query()
            ->where('tenant_id', $tenantId)
            ->where('register_type', $registerType)
            ->whereIn('vat_nature', $natures)
            ->whereDate('entry_date', '>=', $from->toDateString())
            ->whereDate('entry_date', '<=', $to->toDateString())
            ->get(['id', 'taxable_amount'])
            ->each(function (VatRegisterEntry $entry) use (&$total): void {
                $total = Decimal::add($total, (string) $entry->taxable_amount);
            });

        return $total;
    }
}
