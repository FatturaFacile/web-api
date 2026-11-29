<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Services;

use InvalidArgumentException;
use Modules\PoolWellness\Domain\Enums\CalculationMode;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\DosingTarget;
use Modules\PoolWellness\Domain\ValueObjects\DosingRuleSpec;

/**
 * Exact chemical dosing on the volume of the pool. The engine steers every parameter that left its operating window (the ideal range of the
 * normative profile) to the middle of that window:
 *
 *   PH_DOWN / PH_UP     pH above / below the ideal window; amount = volume * (delta / per_delta) * amount_per_m3 * buffer factor, the buffer factor being
 *                       the alkalinity over the reference alkalinity, clamped (a buffered water needs more product).
 *   SHOCK_CHLORINATION  combined chlorine above its limit: free chlorine raised to breakpoint (factor * combined chlorine).
 *   FREE_CHLORINE_UP    free chlorine below the window (and no shock needed).
 *   TAC_UP / CALCIUM_UP alkalinity / calcium hardness below the window.
 *   FLOCCULANT / ALGAECIDE  requested treatments, the algaecide also when the free chlorine is below its critical limit (algae risk).
 *
 * Rule modes: PER_DELTA (empirical product per m3 and per step of change), ACTIVE_CONTENT (delta mg/L * volume / concentration, grams for solids and
 * milliliters for liquids expressed in % w/v) and FIXED (product per m3 whenever triggered). Amounts are in grams or milliliters, with a display value
 * in g / kg / ml / l ready for the technician ("Add 1.40 kg of pH Minus to lower pH from 7.6 to 7.2 for 50 m3").
 *
 * @phpstan-type Range array{min: float|null, max: float|null, ideal_min: float|null, ideal_max: float|null, critical_min: float|null, critical_max: float|null}
 */
final class DosingCalculator
{
    public function __construct(
        private readonly float $breakpointFactor = 10.0,
        private readonly float $referenceAlkalinity = 100.0,
        private readonly float $bufferMinFactor = 0.5,
        private readonly float $bufferMaxFactor = 2.0,
    ) {}

    /**
     * @param  array<string, float|null>  $readings
     * @param  array<string, Range>  $ranges
     * @param  list<DosingRuleSpec>  $rules  rules of every target; the lowest priority of a target wins
     * @param  list<string>  $treatments  extra treatments to dose: FLOCCULANT, ALGAECIDE
     * @return list<array<string, mixed>>
     *
     * @throws InvalidArgumentException when the volume is not positive
     */
    public function calculate(float $volume, array $readings, array $ranges, array $rules, ?DisinfectionSystem $system = null, array $treatments = []): array
    {
        if ($volume <= 0) {
            throw new InvalidArgumentException('The volume must be positive.');
        }

        $items = [];
        $push = function (DosingTarget $target, float $delta, ?float $from, ?float $to, float $buffer = 1.0) use (&$items, $rules, $volume): void {
            $rule = $this->rule($rules, $target);

            if ($rule === null) {
                return;
            }

            $items[] = $this->item($rule, $volume, $delta, $from, $to, $buffer);
        };

        $ph = $readings['ph'] ?? null;
        $phRange = $ranges['ph'] ?? null;

        if ($ph !== null && $phRange !== null && $phRange['ideal_min'] !== null && $phRange['ideal_max'] !== null) {
            $target = round(($phRange['ideal_min'] + $phRange['ideal_max']) / 2, 2);
            $buffer = $this->bufferFactor($readings['total_alkalinity_tac_mg_l'] ?? null);

            if ($ph > $phRange['ideal_max']) {
                $push(DosingTarget::PH_DOWN, $ph - $target, $ph, $target, $buffer);
            } elseif ($ph < $phRange['ideal_min']) {
                $push(DosingTarget::PH_UP, $target - $ph, $ph, $target, $buffer);
            }
        }

        $usesChlorine = ! in_array($system, [DisinfectionSystem::ACTIVE_OXYGEN, DisinfectionSystem::BROMINE], true);
        $free = $readings['free_chlorine_mg_l'] ?? null;
        $combined = $readings['combined_chlorine_mg_l'] ?? null;
        $combinedMax = $ranges['combined_chlorine_mg_l']['max'] ?? null;
        $needsShock = false;

        if ($usesChlorine && $combined !== null && $combinedMax !== null && $combined > $combinedMax) {
            $breakpoint = round($combined * $this->breakpointFactor, 2);
            $add = $breakpoint - (float) ($free ?? 0);

            if ($add > 0) {
                $needsShock = true;
                $push(DosingTarget::SHOCK_CHLORINATION, $add, $free, $breakpoint);
            }
        }

        $freeRange = $ranges['free_chlorine_mg_l'] ?? null;

        if ($usesChlorine && ! $needsShock && $free !== null && $freeRange !== null && $freeRange['ideal_min'] !== null && $freeRange['ideal_max'] !== null && $free < $freeRange['ideal_min']) {
            $target = round(($freeRange['ideal_min'] + $freeRange['ideal_max']) / 2, 2);
            $push(DosingTarget::FREE_CHLORINE_UP, $target - $free, $free, $target);
        }

        foreach ([['total_alkalinity_tac_mg_l', DosingTarget::TAC_UP], ['calcium_hardness_th_mg_l', DosingTarget::CALCIUM_UP]] as [$key, $target]) {
            $value = $readings[$key] ?? null;
            $range = $ranges[$key] ?? null;

            if ($value !== null && $range !== null && $range['ideal_min'] !== null && $range['ideal_max'] !== null && $value < $range['ideal_min']) {
                $mid = round(($range['ideal_min'] + $range['ideal_max']) / 2, 2);
                $push($target, $mid - $value, $value, $mid);
            }
        }

        $algaeRisk = $usesChlorine && $free !== null && $freeRange !== null && $freeRange['critical_min'] !== null && $free < $freeRange['critical_min'];

        if (in_array(DosingTarget::FLOCCULANT->value, $treatments, true)) {
            $push(DosingTarget::FLOCCULANT, 0.0, null, null);
        }

        if ($algaeRisk || in_array(DosingTarget::ALGAECIDE->value, $treatments, true)) {
            $push(DosingTarget::ALGAECIDE, 0.0, null, null);
        }

        return $items;
    }

    /**
     * @return array{amount: float, unit: string, display_amount: float, display_unit: string}
     */
    public function display(float $amount, string $unit): array
    {
        $amount = round($amount, 1);
        $solid = $unit === 'G';

        if (round($amount) >= 1000) {
            return ['amount' => $amount, 'unit' => $unit, 'display_amount' => round($amount / 1000, 2), 'display_unit' => $solid ? 'kg' : 'l'];
        }

        return ['amount' => $amount, 'unit' => $unit, 'display_amount' => $amount >= 10 ? round($amount, 0) : $amount, 'display_unit' => $solid ? 'g' : 'ml'];
    }

    /**
     * @param  list<DosingRuleSpec>  $rules
     */
    private function rule(array $rules, DosingTarget $target): ?DosingRuleSpec
    {
        $candidates = array_values(array_filter($rules, static fn (DosingRuleSpec $rule): bool => $rule->target === $target));

        if ($candidates === []) {
            return null;
        }

        usort($candidates, static fn (DosingRuleSpec $a, DosingRuleSpec $b): int => $a->priority <=> $b->priority);

        return $candidates[0];
    }

    private function bufferFactor(?float $alkalinity): float
    {
        if ($alkalinity === null || $alkalinity <= 0) {
            return 1.0;
        }

        return max($this->bufferMinFactor, min($this->bufferMaxFactor, $alkalinity / $this->referenceAlkalinity));
    }

    /**
     * @return array<string, mixed>
     */
    private function item(DosingRuleSpec $rule, float $volume, float $delta, ?float $from, ?float $to, float $buffer): array
    {
        $amount = match ($rule->mode) {
            CalculationMode::PER_DELTA => $volume * ($delta / max($rule->perDelta, 0.0001)) * $rule->amountPerM3 * ($this->isPhTarget($rule->target) ? $buffer : 1.0),
            CalculationMode::ACTIVE_CONTENT => $volume * $delta * 100 / max($rule->concentrationPercent, 0.0001),
            CalculationMode::FIXED => $volume * $rule->amountPerM3,
        };
        $display = $this->display($amount, $rule->unit);

        return [
            'rule_id' => $rule->ruleId,
            'chemical_code' => $rule->chemicalCode,
            'product_id' => $rule->productId,
            'product_name' => $rule->productName,
            'target' => $rule->target->value,
            'calculation_mode' => $rule->mode->value,
            'delta' => round($delta, 2),
            'amount' => $display['amount'],
            'unit' => $display['unit'],
            'display_amount' => $display['display_amount'],
            'display_unit' => $display['display_unit'],
            'instruction_key' => 'POOL.DOSE.'.$rule->target->value,
            'params' => [
                'amount' => $display['display_amount'],
                'unit' => $display['display_unit'],
                'from' => $from === null ? null : round($from, 2),
                'to' => $to === null ? null : round($to, 2),
                'volume' => round($volume, 2),
                'delta' => round($delta, 2),
            ],
        ];
    }

    private function isPhTarget(DosingTarget $target): bool
    {
        return $target === DosingTarget::PH_DOWN || $target === DosingTarget::PH_UP;
    }
}
