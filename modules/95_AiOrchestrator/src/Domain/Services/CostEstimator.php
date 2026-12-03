<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Services;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;

/**
 * Cost of a call from the token counts and the price table (USD per 1M tokens, config ai_orchestrator.pricing), expressed in
 * the budget currency of the company. A local model costs nothing.
 */
final readonly class CostEstimator
{
    /**
     * @param  array<string, array<string, array{input: float|int, output: float|int}>>  $pricing
     * @param  array<string, float|int>  $usdRates  units of one USD per currency
     */
    public function __construct(private array $pricing, private array $usdRates) {}

    public function estimate(AiProvider $provider, string $model, int $inputTokens, int $outputTokens, BudgetCurrency $currency): string
    {
        $price = $this->priceOf($provider, $model);
        $usd = ($inputTokens * (float) $price['input'] + $outputTokens * (float) $price['output']) / 1_000_000;

        return number_format($usd * $this->rate($currency->value), 6, '.', '');
    }

    /**
     * Converts an amount between two budget currencies through the USD rates.
     */
    public function convert(float $amount, string $from, string $to): float
    {
        if ($from === $to) {
            return $amount;
        }

        return $amount / $this->rate($from) * $this->rate($to);
    }

    /**
     * @return array{input: float|int, output: float|int}
     */
    private function priceOf(AiProvider $provider, string $model): array
    {
        $table = $this->pricing[$provider->value] ?? [];
        $needle = strtolower($model);

        foreach ($table as $prefix => $price) {
            if ($prefix !== '*' && str_contains($needle, strtolower($prefix))) {
                return $price;
            }
        }

        return $table['*'] ?? ['input' => 0, 'output' => 0];
    }

    private function rate(string $currency): float
    {
        $rate = (float) ($this->usdRates[$currency] ?? 1.0);

        return $rate > 0 ? $rate : 1.0;
    }
}
