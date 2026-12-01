<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Services;

use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;

/**
 * Forecast consumption (netting): turns the statistical forecast and the firm customer orders of each bucket into the
 * demand the plan has to cover.
 *
 * - MaxOfForecastOrActual: net = max(forecast, firm); the firm orders consume the forecast of their own bucket.
 * - ForecastPlusActual: net = forecast + firm; the forecast is not consumed.
 * - BackwardForwardForecastConsumption: a firm order first consumes the forecast of its own bucket, then the unconsumed
 *   forecast of up to `backward` earlier buckets (nearest first) and `forward` later buckets (nearest first); net = the
 *   forecast left in the bucket + its firm orders. With no spare forecast around it equals max(forecast, firm).
 */
final class ForecastNettingEngine
{
    /**
     * @param  list<float>  $forecast
     * @param  list<float>  $firm
     * @return list<array{consumed: float, net: float}> one entry per bucket, in order
     */
    public function net(array $forecast, array $firm, NetDemandConsumptionRule $rule, int $backward = 1, int $forward = 1): array
    {
        $forecast = array_map(static fn (float $value): float => max(0.0, $value), $forecast);
        $firm = array_map(static fn (float $value): float => max(0.0, $value), $firm);
        $count = count($forecast);
        $firm = array_pad(array_slice($firm, 0, $count), $count, 0.0);

        return match ($rule) {
            NetDemandConsumptionRule::MaxOfForecastOrActual => $this->maxOfBoth($forecast, $firm),
            NetDemandConsumptionRule::ForecastPlusActual => $this->plusBoth($forecast, $firm),
            NetDemandConsumptionRule::BackwardForwardForecastConsumption => $this->windowed($forecast, $firm, max(0, $backward), max(0, $forward)),
        };
    }

    /**
     * @param  list<float>  $forecast
     * @param  list<float>  $firm
     * @return list<array{consumed: float, net: float}>
     */
    private function maxOfBoth(array $forecast, array $firm): array
    {
        $result = [];
        foreach ($forecast as $index => $value) {
            $result[] = ['consumed' => $this->q(min($value, $firm[$index])), 'net' => $this->q(max($value, $firm[$index]))];
        }

        return $result;
    }

    /**
     * @param  list<float>  $forecast
     * @param  list<float>  $firm
     * @return list<array{consumed: float, net: float}>
     */
    private function plusBoth(array $forecast, array $firm): array
    {
        $result = [];
        foreach ($forecast as $index => $value) {
            $result[] = ['consumed' => 0.0, 'net' => $this->q($value + $firm[$index])];
        }

        return $result;
    }

    /**
     * @param  list<float>  $forecast
     * @param  list<float>  $firm
     * @return list<array{consumed: float, net: float}>
     */
    private function windowed(array $forecast, array $firm, int $backward, int $forward): array
    {
        $count = count($forecast);
        $remaining = $forecast;

        for ($index = 0; $index < $count; $index++) {
            $toConsume = $firm[$index];
            foreach ($this->consumptionOrder($index, $count, $backward, $forward) as $target) {
                if ($toConsume <= 0.0) {
                    break;
                }
                $take = min($toConsume, $remaining[$target]);
                $remaining[$target] -= $take;
                $toConsume -= $take;
            }
        }

        $result = [];
        foreach ($forecast as $index => $value) {
            $result[] = ['consumed' => $this->q($value - $remaining[$index]), 'net' => $this->q($remaining[$index] + $firm[$index])];
        }

        return $result;
    }

    /**
     * Own bucket, then 1..backward earlier, then 1..forward later buckets.
     *
     * @return list<int>
     */
    private function consumptionOrder(int $index, int $count, int $backward, int $forward): array
    {
        $order = [$index];
        for ($step = 1; $step <= $backward; $step++) {
            if ($index - $step >= 0) {
                $order[] = $index - $step;
            }
        }
        for ($step = 1; $step <= $forward; $step++) {
            if ($index + $step < $count) {
                $order[] = $index + $step;
            }
        }

        return $order;
    }

    private function q(float $value): float
    {
        return round(max(0.0, $value), 4);
    }
}
