<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\IntellectualProperty\Domain\Enums\AnnuityPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\FeeType;
use Modules\IntellectualProperty\Domain\Enums\IpType;
use Modules\IntellectualProperty\Domain\Enums\JurisdictionOffice;

/**
 * Statutory deadlines of an IP right: Paris Convention priority window, PCT national phase entry, annuity schedule of patents (year 3 or 4 up to 20),
 * 10-year trademark and 5-year design renewals, grace period with surcharge and the 90 / 60 / 30 day alerts. Pure: the legal parameters are passed
 * in (config/intellectual_property.php), nothing is read from the database.
 *
 * @phpstan-type ScheduleRow array{annuity_year_or_cycle: int, fee_type: string, due_date: string, grace_period_end_date: string, official_fee_amount: float, attorney_fee_amount: float, late_surcharge_amount: float, currency: string}
 */
final class StatutoryDeadlineCalculator
{
    /**
     * @param  array<string, mixed>  $config  the `intellectual_property` configuration
     */
    public function __construct(private readonly array $config) {}

    public static function fromConfig(): self
    {
        /** @var array<string, mixed> $config */
        $config = (array) config('intellectual_property');

        return new self($config);
    }

    /**
     * Paris Convention: 12 months for patents and utility models, 6 months for designs and trademarks; the other rights have no priority window.
     */
    public function priorityDeadline(IpType $type, CarbonImmutable $earliestPriorityDate): ?CarbonImmutable
    {
        $months = $this->config['priority_months'][$type->value] ?? null;

        return $months === null ? null : $earliestPriorityDate->addMonthsNoOverflow((int) $months);
    }

    /**
     * PCT national phase: 30 months from the earliest priority date, 31 for the EPO and the configured jurisdictions.
     */
    public function pctNationalPhaseDeadline(JurisdictionOffice $office, ?string $countryCode, CarbonImmutable $earliestPriorityDate): CarbonImmutable
    {
        $pct = (array) $this->config['pct'];
        $extended = in_array($office->value, (array) ($pct['extended_offices'] ?? []), true)
            || ($countryCode !== null && in_array(strtoupper($countryCode), (array) ($pct['extended_countries'] ?? []), true));

        return $earliestPriorityDate->addMonthsNoOverflow((int) ($extended ? $pct['extended_months'] : $pct['default_months']));
    }

    public function firstAnnuityYear(JurisdictionOffice $office): int
    {
        $years = (array) $this->config['first_annuity_year'];

        return (int) ($years[$office->value] ?? $years['default']);
    }

    /**
     * Annuity of year N is due on the last day of the month in which the (N-1)th anniversary of the filing date falls.
     */
    public function annuityDueDate(CarbonImmutable $filingDate, int $year): CarbonImmutable
    {
        return $filingDate->addYearsNoOverflow($year - 1)->endOfMonth()->startOfDay();
    }

    /**
     * The grace period (default 6 months, with surcharge) ends on the last day of the month that follows the due date by the configured months.
     */
    public function graceEnd(CarbonImmutable $dueDate): CarbonImmutable
    {
        return $dueDate->addMonthsNoOverflow((int) $this->config['grace_period_months'])->endOfMonth()->startOfDay();
    }

    /**
     * @return array<int, CarbonImmutable> days before the due date => alert date
     */
    public function alertDates(CarbonImmutable $dueDate): array
    {
        $dates = [];

        foreach ((array) $this->config['alert_days'] as $days) {
            $dates[(int) $days] = $dueDate->subDays((int) $days);
        }

        return $dates;
    }

    /**
     * Annuity or renewal rows of one filing: patents from the first annuity year up to year 20 (utility models 10), trademarks every 10 years up to 30,
     * designs every 5 years up to 25. The other rights have no schedule.
     *
     * @return list<ScheduleRow>
     */
    public function schedule(IpType $type, JurisdictionOffice $office, CarbonImmutable $filingDate): array
    {
        return match ($type) {
            IpType::PATENT => $this->annuities($office, $filingDate, (int) $this->config['max_patent_annuity_year']),
            IpType::UTILITY_MODEL => $this->annuities($office, $filingDate, 10),
            IpType::TRADEMARK => $this->renewals($office, $filingDate, FeeType::TRADEMARK_RENEWAL, (array) $this->config['renewal']['trademark']),
            IpType::INDUSTRIAL_DESIGN => $this->renewals($office, $filingDate, FeeType::DESIGN_RENEWAL, (array) $this->config['renewal']['design']),
            default => [],
        };
    }

    /**
     * Payment status of an open row on a given day (a paid or waived row keeps its own status).
     */
    public function statusOn(CarbonImmutable $dueDate, CarbonImmutable $graceEnd, CarbonImmutable $today): AnnuityPaymentStatus
    {
        $today = $today->startOfDay();

        if ($today->greaterThan($graceEnd)) {
            return AnnuityPaymentStatus::LAPSED;
        }

        if ($today->greaterThan($dueDate)) {
            return AnnuityPaymentStatus::IN_GRACE_PERIOD;
        }

        $firstAlert = max(array_map('intval', (array) $this->config['alert_days']));

        return $today->greaterThanOrEqualTo($dueDate->subDays($firstAlert)) ? AnnuityPaymentStatus::DUE_SOON : AnnuityPaymentStatus::UPCOMING;
    }

    /**
     * @return list<ScheduleRow>
     */
    private function annuities(JurisdictionOffice $office, CarbonImmutable $filingDate, int $lastYear): array
    {
        $rows = [];

        for ($year = $this->firstAnnuityYear($office); $year <= $lastYear; $year++) {
            $rows[] = $this->row($office, FeeType::PATENT_ANNUITY, $year, $this->annuityDueDate($filingDate, $year), $this->annuityFee($office, $year));
        }

        return $rows;
    }

    /**
     * @param  array<string, mixed>  $rule
     * @return list<ScheduleRow>
     */
    private function renewals(JurisdictionOffice $office, CarbonImmutable $filingDate, FeeType $feeType, array $rule): array
    {
        $cycleYears = (int) $rule['cycle_years'];
        $fees = (array) $this->config['fees'][$feeType === FeeType::TRADEMARK_RENEWAL ? 'trademark_renewal' : 'design_renewal'];
        $fee = (float) ($fees[$office->value] ?? $fees['default']);
        $rows = [];

        for ($cycle = 1; $cycle <= (int) $rule['cycles']; $cycle++) {
            $years = $cycle * $cycleYears;
            $rows[] = $this->row($office, $feeType, $years, $filingDate->addYearsNoOverflow($years)->endOfMonth()->startOfDay(), $fee);
        }

        return $rows;
    }

    /**
     * @return ScheduleRow
     */
    private function row(JurisdictionOffice $office, FeeType $feeType, int $cycle, CarbonImmutable $due, float $officialFee): array
    {
        $surcharges = (array) $this->config['fees']['late_surcharge_pct'];
        $surchargePct = (float) ($surcharges[$office->value] ?? $surcharges['default']);

        return [
            'annuity_year_or_cycle' => $cycle,
            'fee_type' => $feeType->value,
            'due_date' => $due->toDateString(),
            'grace_period_end_date' => $this->graceEnd($due)->toDateString(),
            'official_fee_amount' => round($officialFee, 2),
            'attorney_fee_amount' => round((float) $this->config['fees']['attorney_fee'], 2),
            'late_surcharge_amount' => round($officialFee * $surchargePct / 100, 2),
            'currency' => (string) ($this->config['fees']['currency'][$office->value] ?? 'EUR'),
        ];
    }

    private function annuityFee(JurisdictionOffice $office, int $year): float
    {
        $table = (array) $this->config['fees']['annuity'];
        $bands = (array) ($table[$office->value] ?? $table['default']);
        $fee = 0.0;

        foreach ($bands as $band) {
            if ($year >= (int) $band[0]) {
                $fee = (float) $band[1];
            }
        }

        return $fee;
    }
}
