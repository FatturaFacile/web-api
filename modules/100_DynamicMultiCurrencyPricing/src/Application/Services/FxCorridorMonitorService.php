<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\ProposalStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\FxCorridorEvaluator;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorRule;

/**
 * Daily watch of the FX pegging corridors. The spot rate of the FX source of each active price list is compared with
 * `[reference * (1 - lower / 100), reference * (1 + upper / 100)]`: every day outside the corridor adds one to the breach streak, a day inside
 * resets it to zero. When the streak reaches the threshold of consecutive days a repricing proposal is raised (one pending proposal per list,
 * refreshed while the breach goes on) and the commercial managers and directors are notified once.
 *
 * A rate is counted once per effective date, whatever the number of runs a day; a day without a recent rate is skipped, never counted.
 */
final class FxCorridorMonitorService
{
    public const string EVALUATED = 'EVALUATED';

    public const string ALREADY_EVALUATED = 'ALREADY_EVALUATED';

    public const string NO_RATE = 'NO_RATE';

    public const string INACTIVE = 'INACTIVE';

    public function __construct(
        private readonly FxSpotRateProvider $rates,
        private readonly FxCorridorEvaluator $evaluator,
        private readonly FxPricingNotifier $notifier,
    ) {}

    /**
     * Evaluate every active corridor of the active company.
     *
     * @return list<array<string, mixed>>
     */
    public function evaluateAll(?CarbonInterface $on = null): array
    {
        $results = [];

        FxCorridorRule::query()
            ->where('is_active', true)
            ->with('priceList')
            ->get()
            ->each(function (FxCorridorRule $rule) use ($on, &$results): void {
                if ($rule->priceList !== null && $rule->priceList->is_active) {
                    $results[] = $this->evaluate($rule, $on);
                }
            });

        return $results;
    }

    /**
     * One more daily evaluation of a corridor.
     *
     * @return array<string, mixed> `outcome`, the spot rate and date, the corridor bounds, the streak and the proposal raised
     */
    public function evaluate(FxCorridorRule $rule, ?CarbonInterface $on = null): array
    {
        $list = $rule->priceList ?? throw FxPricingException::because('price_list_not_found', [], 404);

        if (! $rule->is_active || ! $list->is_active) {
            return $this->result(self::INACTIVE, $rule, $list);
        }

        $spot = $this->rates->freshSpot($list->base_currency->value, $list->target_currency->value, [$list->fx_source], $on);

        if ($spot === null) {
            return $this->result(self::NO_RATE, $rule, $list);
        }

        $breach = $this->evaluator->breach($spot->rate, (string) $rule->reference_fx_rate, (string) $rule->lower_tolerance_pct, (string) $rule->upper_tolerance_pct);
        $alreadyCounted = $rule->last_evaluated_rate_date?->toDateString() === $spot->effectiveDate;

        return DB::transaction(function () use ($rule, $list, $spot, $breach, $alreadyCounted): array {
            // The same rate date again (a second run of the day) does not add a day, unless the rate is back inside the corridor.
            $next = $alreadyCounted && $breach !== null
                ? ['streak' => max(1, (int) $rule->current_breach_streak_days), 'direction' => $rule->last_breach_direction ?? $breach]
                : $this->evaluator->nextStreak((int) $rule->current_breach_streak_days, $breach);

            $rule->update([
                'current_breach_streak_days' => $next['streak'],
                'last_breach_direction' => $next['direction'],
                'last_evaluated_at' => now(),
                'last_evaluated_rate_date' => $spot->effectiveDate,
                'last_spot_rate' => $spot->rate,
            ]);

            $proposal = null;

            if ($breach === null) {
                // Back inside the corridor: a proposal nobody applied is obsolete.
                $this->closePending($list, ProposalStatus::DISMISSED);
            } elseif ($rule->auto_propose_recalculation && $next['streak'] >= (int) $rule->consecutive_breach_days_threshold) {
                $proposal = $this->raiseProposal($rule, $list, $spot->rate, $next['streak']);
            }

            return $this->result($alreadyCounted ? self::ALREADY_EVALUATED : self::EVALUATED, $rule->refresh(), $list, $spot->rate, $spot->effectiveDate, $proposal);
        });
    }

    /**
     * Pending proposals of the company, newest first.
     *
     * @return Collection<int, FxCorridorBreachProposal>
     */
    public function pendingProposals(): Collection
    {
        return FxCorridorBreachProposal::query()->with('priceList')->where('status', ProposalStatus::PENDING->value)->latest()->get();
    }

    public function dismiss(string $proposalId, ?string $userId): FxCorridorBreachProposal
    {
        $proposal = FxCorridorBreachProposal::query()->findOrFail($proposalId);

        if ($proposal->status !== ProposalStatus::PENDING) {
            throw FxPricingException::because('proposal_not_pending');
        }

        $proposal->update(['status' => ProposalStatus::DISMISSED->value, 'reviewed_by_user_id' => $userId, 'reviewed_at' => now()]);

        return $proposal->refresh();
    }

    private function raiseProposal(FxCorridorRule $rule, CurrencyPriceList $list, string $spotRate, int $streak): FxCorridorBreachProposal
    {
        $values = [
            'fx_corridor_rule_id' => $rule->id,
            'detected_spot_rate' => $spotRate,
            'reference_rate' => $rule->reference_fx_rate,
            'deviation_pct' => $this->evaluator->deviationPercent($spotRate, (string) $rule->reference_fx_rate),
            'breach_days' => $streak,
            'proposed_new_fx_rate' => $spotRate,
        ];

        $proposal = FxCorridorBreachProposal::query()
            ->where('currency_price_list_id', $list->id)
            ->where('status', ProposalStatus::PENDING->value)
            ->first();

        if ($proposal === null) {
            $proposal = FxCorridorBreachProposal::query()->create($values + ['currency_price_list_id' => $list->id, 'status' => ProposalStatus::PENDING->value]);
        } else {
            $proposal->update($values);
        }

        if ($proposal->notified_at === null) {
            $this->notifier->breach($list, $proposal);
            $proposal->update(['notified_at' => now()]);
        }

        return $proposal->refresh();
    }

    private function closePending(CurrencyPriceList $list, ProposalStatus $status): void
    {
        FxCorridorBreachProposal::query()
            ->where('currency_price_list_id', $list->id)
            ->where('status', ProposalStatus::PENDING->value)
            ->update(['status' => $status->value, 'reviewed_at' => now()]);
    }

    /**
     * @return array<string, mixed>
     */
    private function result(string $outcome, FxCorridorRule $rule, CurrencyPriceList $list, ?string $spotRate = null, ?string $spotDate = null, ?FxCorridorBreachProposal $proposal = null): array
    {
        $bounds = $this->evaluator->bounds((string) $rule->reference_fx_rate, (string) $rule->lower_tolerance_pct, (string) $rule->upper_tolerance_pct);

        return [
            'outcome' => $outcome,
            'price_list_id' => (string) $list->id,
            'spot_rate' => $spotRate,
            'spot_rate_date' => $spotDate,
            'reference_fx_rate' => Decimal::of((string) $rule->reference_fx_rate, 6),
            'lower_bound' => $bounds['lower'],
            'upper_bound' => $bounds['upper'],
            'deviation_pct' => $spotRate === null ? null : $this->evaluator->deviationPercent($spotRate, (string) $rule->reference_fx_rate),
            'breach_streak_days' => (int) $rule->current_breach_streak_days,
            'breach_direction' => $rule->last_breach_direction?->value,
            'proposal_id' => $proposal === null ? null : (string) $proposal->id,
        ];
    }
}
