<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use Carbon\CarbonImmutable;
use Modules\TransferPricing\Domain\Enums\AgreementStatus;
use Modules\TransferPricing\Domain\Enums\CorridorStatus;
use Modules\TransferPricing\Domain\Enums\CostClassification;
use Modules\TransferPricing\Domain\Enums\ProfitLevelIndicator;
use Modules\TransferPricing\Domain\Enums\RunStatus;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Domain\Services\Cents;
use Modules\TransferPricing\Domain\Services\CorridorEvaluator;
use Modules\TransferPricing\Models\AllocationRun;
use Modules\TransferPricing\Models\AllocationRunLine;
use Modules\TransferPricing\Models\BenchmarkCorridor;
use Modules\TransferPricing\Models\IntercompanyAgreement;
use Modules\TransferPricing\Models\ResponsibilityCenter;

/**
 * Continuous OECD arm's length corridor monitor. For every active agreement the tested party (the provider of the service) is measured with the
 * profit level indicators (net cost plus, ROS, Berry ratio, ROCE) against the interquartile range Q1 - median - Q3 of the matching benchmark study:
 *  - year to date: what was really recharged (invoiced runs) against the cost really incurred, including the costs not yet recharged;
 *  - projected: the pro-forma after recharging the pending costs at the contractual mark-up, extrapolated to the full year (run-rate).
 * Outside the range, the year-end adjustment (true-up / true-down) that brings the entity back to the median is computed.
 */
final class OecdBenchmarkCorridorService
{
    public function __construct(
        private readonly CorridorEvaluator $evaluator,
        private readonly CostCollector $collector,
        private readonly CostPlusAllocationEngine $engine,
        private readonly AgreementService $agreements,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function monitor(int $fiscalYear, ?CarbonImmutable $asOf = null, ?float $bufferPct = null): array
    {
        $asOf ??= CarbonImmutable::today();
        $buffer = $bufferPct ?? (float) config('transfer_pricing.corridor_buffer_pct', 10);
        $active = $this->activeAgreements($fiscalYear);
        $unbilled = $this->unbilled($active, $fiscalYear, $asOf);
        $names = $this->agreements->entityNames($active);
        $entries = [];

        foreach ($active as $agreement) {
            $primary = $this->primaryIndicator($agreement);
            $figures = $this->figures($agreement, $fiscalYear, $asOf, $unbilled[(string) $agreement->getKey()] ?? null);
            $indicators = [];

            foreach ($this->indicatorsOf($agreement) as $indicator) {
                $indicators[] = $this->indicatorResult($agreement, $indicator, $fiscalYear, $figures, $buffer) + ['primary' => $indicator === $primary];
            }

            $entries[] = [
                'agreement_id' => (string) $agreement->getKey(),
                'contract_code' => $agreement->contract_code,
                'title' => $agreement->title,
                'recipient_tenant_id' => (string) $agreement->recipient_tenant_id,
                'recipient_name' => $names[(string) $agreement->recipient_tenant_id] ?? null,
                'service_category' => $agreement->service_category->value,
                'tp_method' => $agreement->tp_method->value,
                'currency' => $agreement->currency,
                'primary_indicator' => $primary->value,
                'alert' => collect($indicators)->contains(static fn (array $result): bool => $result['primary'] && in_array($result['ytd']['status'], [CorridorStatus::OUT_OF_RANGE_BELOW_Q1->value, CorridorStatus::OUT_OF_RANGE_ABOVE_Q3->value], true)),
                'indicators' => $indicators,
            ];
        }

        return [
            'fiscal_year' => $fiscalYear,
            'as_of' => $asOf->toDateString(),
            'months_elapsed' => $this->monthsElapsed($fiscalYear, $asOf),
            'buffer_pct' => $buffer,
            'entries' => $entries,
        ];
    }

    /**
     * The indicator of one agreement with its year-end adjustment to the median (the calculator behind the "generate adjustment run" action).
     *
     * @return array<string, mixed>
     */
    public function adjustment(IntercompanyAgreement $agreement, int $fiscalYear, ?ProfitLevelIndicator $indicator = null, ?CarbonImmutable $asOf = null, ?float $bufferPct = null): array
    {
        $asOf ??= CarbonImmutable::today();
        $indicator ??= $this->primaryIndicator($agreement);
        $unbilled = $this->unbilled([$agreement], $fiscalYear, $asOf);
        $figures = $this->figures($agreement, $fiscalYear, $asOf, $unbilled[(string) $agreement->getKey()] ?? null);

        return ['agreement_id' => (string) $agreement->getKey(), 'fiscal_year' => $fiscalYear]
            + $this->indicatorResult($agreement, $indicator, $fiscalYear, $figures, $bufferPct ?? (float) config('transfer_pricing.corridor_buffer_pct', 10))
            + ['primary' => $indicator === $this->primaryIndicator($agreement)];
    }

    /**
     * Profit level indicator the OECD method of the agreement tests by default.
     */
    public function primaryIndicator(IntercompanyAgreement $agreement): ProfitLevelIndicator
    {
        return ProfitLevelIndicator::from(TransferPricingDictionary::PLI_BY_METHOD[$agreement->tp_method->value]);
    }

    /**
     * The matching study: same category, indicator and axis, the study year closest to (not after) the fiscal year, the own studies before the shared ones.
     */
    public function corridorFor(IntercompanyAgreement $agreement, ProfitLevelIndicator $indicator, int $fiscalYear): ?BenchmarkCorridor
    {
        return BenchmarkCorridor::query()
            ->where('is_active', true)
            ->where('service_category', $agreement->service_category->value)
            ->where('profit_level_indicator', $indicator->value)
            ->where('jurisdiction_axis', $agreement->jurisdiction_axis->value)
            ->where('fiscal_year', '<=', $fiscalYear)
            ->get()
            ->sortBy([
                static fn (BenchmarkCorridor $a, BenchmarkCorridor $b): int => $b->fiscal_year <=> $a->fiscal_year,
                static fn (BenchmarkCorridor $a, BenchmarkCorridor $b): int => ($a->tenant_id === null ? 1 : 0) <=> ($b->tenant_id === null ? 1 : 0),
                fn (BenchmarkCorridor $a, BenchmarkCorridor $b): int => ($b->tp_method === $agreement->tp_method ? 1 : 0) <=> ($a->tp_method === $agreement->tp_method ? 1 : 0),
            ])
            ->first();
    }

    /**
     * @return list<ProfitLevelIndicator>
     */
    private function indicatorsOf(IntercompanyAgreement $agreement): array
    {
        $indicators = [ProfitLevelIndicator::NET_COST_PLUS, ProfitLevelIndicator::ROS, ProfitLevelIndicator::BERRY_RATIO];

        if ($this->capitalOf($agreement) > 0 || $this->primaryIndicator($agreement) === ProfitLevelIndicator::ROCE) {
            $indicators[] = ProfitLevelIndicator::ROCE;
        }

        return $indicators;
    }

    /**
     * @param  array{revenue: int, eligible: int, pass_through: int, pending_markup: int, pending_eligible: int, pending_pass_through: int, factor: float}  $figures
     * @return array<string, mixed>
     */
    private function indicatorResult(IntercompanyAgreement $agreement, ProfitLevelIndicator $indicator, int $fiscalYear, array $figures, float $buffer): array
    {
        $capital = $this->capitalOf($agreement);
        $corridor = $this->corridorFor($agreement, $indicator, $fiscalYear);

        $ytdProfit = $figures['revenue'] - $figures['eligible'] - $figures['pass_through'];
        $pfRevenue = $figures['revenue'] + $figures['pending_eligible'] + $figures['pending_pass_through'] + $figures['pending_markup'];
        $pfEligible = $figures['eligible'];
        $pfPassThrough = $figures['pass_through'];
        $pfProfit = $pfRevenue - $pfEligible - $pfPassThrough;
        $factor = $figures['factor'];

        $block = function (int $revenue, int $eligible, int $passThrough, int $profit, float $scale) use ($indicator, $capital, $corridor, $buffer): array {
            $value = $this->evaluator->indicator($indicator, $profit, $eligible, $passThrough, $capital);

            return [
                'revenue' => Cents::format((int) round($revenue * $scale)),
                'eligible_cost' => Cents::format((int) round($eligible * $scale)),
                'passthrough_cost' => Cents::format((int) round($passThrough * $scale)),
                'operating_profit' => Cents::format((int) round($profit * $scale)),
                'value' => $value,
                'status' => $this->statusOf($value, $corridor, $buffer, $revenue === 0 && $eligible === 0),
            ];
        };

        $adjustment = null;

        if ($corridor !== null && $figures['eligible'] > 0) {
            $median = (float) $corridor->median_value;
            $result = $this->evaluator->adjustmentToMedian($indicator, $median, $ytdProfit, $figures['eligible'], $figures['pass_through'], $capital);
            $adjustment = [
                'target' => $median,
                'required_revenue' => Cents::format($figures['eligible'] + $figures['pass_through'] + $result['required_markup_cents']),
                'adjustment_amount' => Cents::format($result['adjustment_cents']),
                'direction' => $result['direction'],
            ];
        }

        return [
            'indicator' => $indicator->value,
            'corridor' => $corridor === null ? null : [
                'id' => (string) $corridor->getKey(), 'study_reference' => $corridor->study_reference, 'sample_size' => $corridor->sample_size,
                'min_value' => (float) $corridor->min_value, 'q1_value' => (float) $corridor->q1_value, 'median_value' => (float) $corridor->median_value,
                'q3_value' => (float) $corridor->q3_value, 'max_value' => (float) $corridor->max_value,
            ],
            'ytd' => $block($figures['revenue'], $figures['eligible'], $figures['pass_through'], $ytdProfit, 1.0),
            'projected' => $block($pfRevenue, $pfEligible, $pfPassThrough, $pfProfit, $factor),
            'adjustment' => $adjustment,
        ];
    }

    private function statusOf(?float $value, ?BenchmarkCorridor $corridor, float $buffer, bool $noData): string
    {
        if ($noData || $value === null) {
            return CorridorStatus::NO_DATA->value;
        }

        if ($corridor === null) {
            return CorridorStatus::NO_BENCHMARK->value;
        }

        return $this->evaluator->status($value, (float) $corridor->q1_value, (float) $corridor->q3_value, $buffer)->value;
    }

    /**
     * Figures of the agreement for the fiscal year up to the date: invoiced runs and the pending costs.
     *
     * @param  array{eligible: int, pass_through: int, markup: int}|null  $pending
     * @return array{revenue: int, eligible: int, pass_through: int, pending_markup: int, pending_eligible: int, pending_pass_through: int, factor: float}
     */
    private function figures(IntercompanyAgreement $agreement, int $fiscalYear, CarbonImmutable $asOf, ?array $pending): array
    {
        $runIds = AllocationRun::query()
            ->where('fiscal_year', $fiscalYear)
            ->where('status', RunStatus::INVOICED->value)
            ->whereDate('period_start', '<=', $asOf->toDateString())
            ->pluck('id');

        $revenue = $eligible = $passThrough = 0;

        foreach (AllocationRunLine::query()->whereIn('run_id', $runIds)->where('agreement_id', $agreement->getKey())->get() as $line) {
            $revenue += Cents::from($line->total_line_amount);

            if ($line->cost_classification === CostClassification::PASS_THROUGH_NO_MARKUP) {
                $passThrough += Cents::from($line->allocated_base_amount);
            } elseif ($line->cost_classification !== CostClassification::SHAREHOLDER_COST_EXCLUDED) {
                $eligible += Cents::from($line->allocated_base_amount);
            }
        }

        $months = $this->monthsElapsed($fiscalYear, $asOf);
        $pendingEligible = $pending['eligible'] ?? 0;
        $pendingPassThrough = $pending['pass_through'] ?? 0;

        return [
            'revenue' => $revenue,
            'eligible' => $eligible + $pendingEligible,
            'pass_through' => $passThrough + $pendingPassThrough,
            'pending_markup' => $pending['markup'] ?? 0,
            'pending_eligible' => $pendingEligible,
            'pending_pass_through' => $pendingPassThrough,
            'factor' => $months > 0 && $months < 12 ? 12 / $months : 1.0,
        ];
    }

    /**
     * Costs of the shared centers not yet recharged by an approved or invoiced run, attributed to the agreements by the certified driver.
     *
     * @param  list<IntercompanyAgreement>  $agreements
     * @return array<string, array{eligible: int, pass_through: int, markup: int}>
     */
    private function unbilled(array $agreements, int $fiscalYear, CarbonImmutable $asOf): array
    {
        $from = CarbonImmutable::create($fiscalYear, 1, 1)->startOfDay();
        $to = $asOf->year === $fiscalYear ? $asOf : CarbonImmutable::create($fiscalYear, 12, 31);
        $result = [];

        if ($to->lt($from)) {
            return $result;
        }

        $groups = collect($agreements)->groupBy(static fn (IntercompanyAgreement $agreement): string => $agreement->allocation_driver->value);

        foreach ($groups as $group) {
            $list = $group->values()->all();

            try {
                $costs = $this->collector->collect($list, $from, $to);
                $allocation = $this->engine->allocate($costs, $list);
            } catch (TransferPricingException) {
                continue;
            }

            foreach ($allocation['by_agreement'] as $id => $figures) {
                $result[$id] = ['eligible' => Cents::from($figures['eligible']), 'pass_through' => Cents::from($figures['passthrough']), 'markup' => Cents::from($figures['markup'])];
            }
        }

        return $result;
    }

    /**
     * @return list<IntercompanyAgreement>
     */
    private function activeAgreements(int $fiscalYear): array
    {
        $start = CarbonImmutable::create($fiscalYear, 1, 1);
        $end = CarbonImmutable::create($fiscalYear, 12, 31);

        return IntercompanyAgreement::query()->where('status', AgreementStatus::ACTIVE->value)->orderBy('contract_code')->get()
            ->filter(static fn (IntercompanyAgreement $agreement): bool => $agreement->coversPeriod($start, $end))
            ->values()
            ->all();
    }

    private function monthsElapsed(int $fiscalYear, CarbonImmutable $asOf): int
    {
        if ($asOf->year < $fiscalYear) {
            return 0;
        }

        return $asOf->year > $fiscalYear ? 12 : $asOf->month;
    }

    private function capitalOf(IntercompanyAgreement $agreement): int
    {
        $centers = array_map('strval', $agreement->shared_cost_center_ids ?? []);

        if ($centers === []) {
            return 0;
        }

        return ResponsibilityCenter::query()->whereIn('analytical_cost_center_id', $centers)->get()
            ->sum(static fn (ResponsibilityCenter $center): int => Cents::from($center->invested_capital));
    }
}
