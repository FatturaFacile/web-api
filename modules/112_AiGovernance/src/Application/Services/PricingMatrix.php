<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Modules\AiGovernance\Domain\Enums\LlmProvider;

/**
 * Price list of the (provider, model) pairs in CHF and EUR. The configured list is in EUR per million tokens; the ledger stores the price of 1000 tokens.
 */
final class PricingMatrix
{
    /**
     * Price of 1000 input and output tokens in the currency.
     *
     * @return array{input: float, output: float}
     */
    public function unitCosts(LlmProvider|string $provider, string $model, string $currency): array
    {
        $provider = $provider instanceof LlmProvider ? $provider->value : $provider;
        $list = (array) config('ai_governance.pricing_eur_per_million', []);
        $price = $list[$provider.':'.$model] ?? $list[$provider.':*'] ?? $list['*'] ?? ['input' => 0.0, 'output' => 0.0];
        $factor = $this->fromEur($currency);

        return [
            'input' => round((float) $price['input'] / 1000 * $factor, 6),
            'output' => round((float) $price['output'] / 1000 * $factor, 6),
        ];
    }

    /**
     * Estimated cost of a call.
     *
     * @param  array{input: float, output: float}  $unit
     */
    public function cost(int $inputTokens, int $outputTokens, array $unit): string
    {
        return number_format($inputTokens / 1000 * $unit['input'] + $outputTokens / 1000 * $unit['output'], 6, '.', '');
    }

    /**
     * Converts an amount between CHF and EUR with the reference rate of the configuration.
     */
    public function convert(float $amount, string $from, string $to): float
    {
        if ($from === $to) {
            return $amount;
        }

        return $to === 'CHF' ? $amount * $this->fromEur('CHF') : $amount / $this->fromEur('CHF');
    }

    private function fromEur(string $currency): float
    {
        return strtoupper($currency) === 'CHF' ? (float) config('ai_governance.chf_per_eur', 0.94) : 1.0;
    }
}
