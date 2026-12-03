<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

/**
 * Outcome of the classification: the regime the data point to, the one in force, and the anomalies as codes.
 */
final readonly class FrontierClassification
{
    /**
     * @param  list<string>  $issues
     */
    public function __construct(
        public FrontierRegime $suggested,
        public FrontierRegime $effective,
        public array $issues,
    ) {}

    public function regimeMatches(): bool
    {
        return $this->suggested === $this->effective;
    }

    /**
     * @return array{suggested_regime: string, effective_regime: string, regime_matches: bool, issues: list<string>}
     */
    public function toArray(): array
    {
        return [
            'suggested_regime' => $this->suggested->value,
            'effective_regime' => $this->effective->value,
            'regime_matches' => $this->regimeMatches(),
            'issues' => $this->issues,
        ];
    }
}
