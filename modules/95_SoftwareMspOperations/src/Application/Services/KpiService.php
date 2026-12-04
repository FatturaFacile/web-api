<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Collection as SupportCollection;
use Modules\SoftwareMspOperations\Domain\Enums\CloudStatus;
use Modules\SoftwareMspOperations\Domain\Enums\ContractStatus;
use Modules\SoftwareMspOperations\Domain\Enums\LedgerKind;
use Modules\SoftwareMspOperations\Domain\Enums\SeatEventStatus;
use Modules\SoftwareMspOperations\Domain\Enums\SlaPhase;
use Modules\SoftwareMspOperations\Domain\Enums\TargetOutcome;
use Modules\SoftwareMspOperations\Domain\Services\KpiCalculator;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\MspKpiSnapshot;
use Modules\SoftwareMspOperations\Models\MspTicketSla;
use Modules\SoftwareMspOperations\Models\SubscriptionSeatEvent;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;

/**
 * Executive indicators of the MSP: MRR and ARR of the cloud subscriptions and the monthly fees of the contracts, logo and net revenue churn over a window, SLA
 * compliance, the burn rate of the prepaid hours and the balances at risk. A snapshot per day keeps the history for the trend.
 */
final class KpiService
{
    public function __construct(
        private readonly KpiCalculator $calculator,
        private readonly SlaService $sla,
        private readonly DistributorService $distributors,
        private readonly AssetService $assets,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function compute(?CarbonInterface $asOf = null): array
    {
        $day = CarbonImmutable::instance($asOf ?? now())->startOfDay();
        $windowDays = (int) config('msp_operations.kpi.window_days');
        $start = $day->subDays($windowDays);
        $currency = $this->currency();

        $subscriptions = MspCloudSubscription::query()->where('currency', $currency)->get();
        $contracts = MspContract::query()->where('currency', $currency)->where('status', '!=', ContractStatus::DRAFT->value)->get();

        $current = $this->recurringItems($subscriptions, $contracts, $day, true);
        $atStart = $this->recurringItems($subscriptions, $contracts, $start, false);
        $mrr = $this->calculator->mrr(array_map(static fn (array $item): array => ['amount' => $item['amount'], 'months' => $item['months']], $current));
        $customersNow = array_unique(array_filter(array_column($current, 'customer_id')));
        $customersStart = array_unique(array_filter(array_column($atStart, 'customer_id')));
        $lost = count(array_diff($customersStart, $customersNow));

        $churned = $this->calculator->mrr(array_map(
            static fn (array $item): array => ['amount' => $item['amount'], 'months' => $item['months']],
            array_filter($atStart, static fn (array $item): bool => ! in_array($item['key'], array_column($current, 'key'), true)),
        ));
        $new = $this->calculator->mrr(array_map(
            static fn (array $item): array => ['amount' => $item['amount'], 'months' => $item['months']],
            array_filter($current, static fn (array $item): bool => ! in_array($item['key'], array_column($atStart, 'key'), true)),
        ));
        [$expansion, $contraction] = $this->movements($start, $day);
        $mrrAtStart = Decimal::max(Decimal::sub(Decimal::add(Decimal::sub(Decimal::sub($mrr, $new, 2), $expansion, 2), Decimal::add($contraction, $churned, 2), 2), '0', 2), '0');

        $sla = $this->sla->compliance($start, $day->endOfDay());
        $burn = $this->calculator->burnRatePer30Days($this->consumedHours($start, $day), $windowDays);
        $active = MspContract::query()->where('status', ContractStatus::ACTIVE->value)->get();
        $balance = $active->reduce(static fn (string $carry, MspContract $contract): string => Decimal::add($carry, Decimal::max($contract->balanceHours(), '0'), 4), '0');
        $low = $active->filter(static fn (MspContract $contract): bool => Decimal::isPositive((string) $contract->getRawOriginal('min_hours_threshold')) && Decimal::cmp($contract->balanceHours(), (string) $contract->getRawOriginal('min_hours_threshold'), 4) <= 0);

        return [
            'snapshot_date' => $day->toDateString(),
            'currency' => $currency,
            'mrr' => $mrr,
            'arr' => $this->calculator->arr($mrr),
            'active_customers' => count($customersNow),
            'logo_churn_percent' => $this->calculator->logoChurnPercent(count($customersStart), $lost),
            'net_revenue_churn_percent' => $this->calculator->netRevenueChurnPercent($mrrAtStart, $churned, $contraction, $expansion),
            'sla_compliance_percent' => $this->calculator->slaCompliancePercent($sla['met'], $sla['measured']),
            'burn_rate_hours_30d' => $burn,
            'hours_balance_total' => $balance,
            'active_contracts' => $active->count(),
            'low_balance_contracts' => $low->values(),
            'open_sla_breaches' => MspTicketSla::query()
                ->whereIn('phase', [SlaPhase::RUNNING->value, SlaPhase::PAUSED->value])
                ->where(static fn ($query) => $query->where('frt_outcome', TargetOutcome::BREACHED->value)->orWhere('resolution_outcome', TargetOutcome::BREACHED->value))
                ->count(),
            'unbilled_leakage' => $this->distributors->openLeakage(),
        ];
    }

    public function snapshot(?CarbonInterface $asOf, ?string $userId): MspKpiSnapshot
    {
        $kpis = $this->compute($asOf);

        return MspKpiSnapshot::query()->updateOrCreate(
            ['snapshot_date' => $kpis['snapshot_date']],
            [
                'currency' => $kpis['currency'],
                'mrr' => $kpis['mrr'],
                'arr' => $kpis['arr'],
                'active_customers' => $kpis['active_customers'],
                'logo_churn_percent' => $kpis['logo_churn_percent'],
                'net_revenue_churn_percent' => $kpis['net_revenue_churn_percent'],
                'sla_compliance_percent' => $kpis['sla_compliance_percent'],
                'burn_rate_hours_30d' => $kpis['burn_rate_hours_30d'],
                'hours_balance_total' => $kpis['hours_balance_total'],
                'details' => ['active_contracts' => $kpis['active_contracts'], 'open_sla_breaches' => $kpis['open_sla_breaches'], 'unbilled_leakage' => (float) $kpis['unbilled_leakage']],
                'created_by' => $userId,
            ],
        );
    }

    /**
     * @return Collection<int, MspKpiSnapshot>
     */
    public function history(?string $from, ?string $to): Collection
    {
        return MspKpiSnapshot::query()
            ->when($from !== null && $from !== '', static fn ($query) => $query->whereDate('snapshot_date', '>=', $from))
            ->when($to !== null && $to !== '', static fn ($query) => $query->whereDate('snapshot_date', '<=', $to))
            ->orderBy('snapshot_date')
            ->get();
    }

    /**
     * @return array<string, mixed>
     */
    public function dashboard(): array
    {
        $kpis = $this->compute();
        $trend = MspKpiSnapshot::query()->orderByDesc('snapshot_date')->limit((int) config('msp_operations.kpi.trend_points'))->get()->sortBy('snapshot_date')->values();
        $balances = MspContract::query()->with('customer')->where('status', ContractStatus::ACTIVE->value)->get()
            ->sortByDesc(static fn (MspContract $contract): string => Decimal::div((string) $contract->getRawOriginal('consumed_hours'), Decimal::max($contract->totalHours(), '0.0001'), 6))
            ->take(10)->values();

        return ['kpis' => $kpis, 'trend' => $trend, 'hours_balances' => $balances, 'expiring_assets' => $this->assets->expiring()->take(10)->values()];
    }

    /**
     * Hours consumed per ticket time and manual debits between two days, net of reversals.
     */
    public function consumedHours(CarbonInterface $from, CarbonInterface $to): string
    {
        $total = '0';

        foreach (TicketTimeDeduction::query()->whereBetween('worked_at', [$from, CarbonImmutable::instance($to)->endOfDay()])->whereIn('kind', [LedgerKind::TICKET_TIME->value, LedgerKind::MANUAL_DEBIT->value, LedgerKind::REVERSAL->value])->get(['kind', 'deducted_hours', 'credited_hours']) as $entry) {
            $total = $entry->kind === LedgerKind::REVERSAL
                ? Decimal::sub($total, (string) $entry->getRawOriginal('credited_hours'), 4)
                : Decimal::add($total, (string) $entry->getRawOriginal('deducted_hours'), 4);
        }

        return Decimal::max($total, '0');
    }

    /**
     * Burn rate of one contract over the window: hours per 30 days and the days its balance lasts.
     *
     * @return array{burn_rate_hours_30d: string, days_to_depletion: int|null}
     */
    public function contractBurn(MspContract $contract): array
    {
        $windowDays = (int) config('msp_operations.kpi.window_days');
        $from = CarbonImmutable::today()->subDays($windowDays);
        $consumed = '0';

        foreach (TicketTimeDeduction::query()->where('msp_contract_id', $contract->id)->where('worked_at', '>=', $from)->whereIn('kind', [LedgerKind::TICKET_TIME->value, LedgerKind::MANUAL_DEBIT->value, LedgerKind::REVERSAL->value])->get(['kind', 'deducted_hours', 'credited_hours']) as $entry) {
            $consumed = $entry->kind === LedgerKind::REVERSAL ? Decimal::sub($consumed, (string) $entry->getRawOriginal('credited_hours'), 4) : Decimal::add($consumed, (string) $entry->getRawOriginal('deducted_hours'), 4);
        }

        $burn = $this->calculator->burnRatePer30Days(Decimal::max($consumed, '0'), $windowDays);

        return ['burn_rate_hours_30d' => $burn, 'days_to_depletion' => $this->calculator->daysToDepletion(Decimal::max($contract->balanceHours(), '0'), $burn)];
    }

    // ------------------------------------------------------------------ internals

    /**
     * Recurring revenue items (subscriptions and contract fees) in force on a day.
     *
     * @param  SupportCollection<int, MspCloudSubscription>|Collection<int, MspCloudSubscription>  $subscriptions
     * @param  SupportCollection<int, MspContract>|Collection<int, MspContract>  $contracts
     * @return list<array{key: string, customer_id: string|null, amount: string, months: int}>
     */
    private function recurringItems(iterable $subscriptions, iterable $contracts, CarbonImmutable $day, bool $currentStatus): array
    {
        $items = [];

        foreach ($subscriptions as $subscription) {
            if ($subscription->started_on->greaterThan($day) || ($subscription->ended_on !== null && $subscription->ended_on->lessThan($day))) {
                continue;
            }

            if ($currentStatus && $subscription->status !== CloudStatus::ACTIVE) {
                continue;
            }

            $items[] = [
                'key' => 'sub:'.$subscription->id,
                'customer_id' => $subscription->customer_id !== null ? (string) $subscription->customer_id : null,
                'amount' => Decimal::mul((string) $subscription->getRawOriginal('quantity'), (string) $subscription->getRawOriginal('unit_price'), 4),
                'months' => $subscription->billing_cycle->months(),
            ];
        }

        foreach ($contracts as $contract) {
            if ($contract->starts_on->greaterThan($day) || ($contract->ends_on !== null && $contract->ends_on->lessThan($day))) {
                continue;
            }

            if ($currentStatus && ! in_array($contract->status, [ContractStatus::ACTIVE, ContractStatus::DEPLETED], true)) {
                continue;
            }

            if (Decimal::isPositive((string) $contract->getRawOriginal('monthly_fee'))) {
                $items[] = ['key' => 'ctr:'.$contract->id, 'customer_id' => $contract->customer_id !== null ? (string) $contract->customer_id : null, 'amount' => (string) $contract->getRawOriginal('monthly_fee'), 'months' => 1];
            }
        }

        return $items;
    }

    /**
     * Expansion and contraction of the MRR from the seat changes applied in the window.
     *
     * @return array{0: string, 1: string}
     */
    private function movements(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $expansion = '0';
        $contraction = '0';
        $events = SubscriptionSeatEvent::query()->with('subscription')->where('status', SeatEventStatus::APPLIED->value)->where('event_type', '!=', 'initial')
            ->whereDate('effective_date', '>', $from->toDateString())->whereDate('effective_date', '<=', $to->toDateString())->get();

        foreach ($events as $event) {
            $months = $event->subscription?->billing_cycle->months() ?? 1;
            $value = Decimal::div(Decimal::mul((string) $event->getRawOriginal('delta_quantity'), (string) $event->getRawOriginal('unit_price'), 4), (string) $months, 4);

            if (Decimal::isPositive($value)) {
                $expansion = Decimal::add($expansion, $value, 4);
            } else {
                $contraction = Decimal::add($contraction, Decimal::abs($value), 4);
            }
        }

        return [Decimal::money($expansion), Decimal::money($contraction)];
    }

    private function currency(): string
    {
        $tenant = Tenant::query()->find($this->tenantContext->getTenantId());

        return (string) ($tenant?->default_currency ?: 'EUR');
    }
}
