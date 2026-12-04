<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Data;

use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Result of the current rate translation of one entity: its lines (without the CTA line) and the Cumulative Translation Adjustment that balances them.
 * `assets`, `equity` and `netAssetsClosing` are debit minus credit sums in the presentation currency turned into natural (positive) amounts; `liabilities`,
 * `equity`, `netIncome` and `cta` are credit amounts. net assets at closing rate = historical equity + result at average rate + CTA.
 */
final readonly class TranslationResult
{
    /**
     * @param  list<TranslatedLine>  $lines  The trial balance lines at the rates of their nature (memo lines included, translated at the closing rate)
     * @param  list<TranslatedLine>  $openingLines  The balance sheet lines of the opening balances, translated at the opening rate
     */
    public function __construct(
        public string $nodeId,
        public string $localCurrency,
        public string $presentationCurrency,
        public Rates $rates,
        public array $lines,
        public array $openingLines,
        public string $assets,
        public string $liabilities,
        public string $equity,
        public string $netIncome,
        public string $netAssetsClosing,
        public string $cta,
    ) {}

    /**
     * The CTA reserve as a debit minus credit balance (a positive adjustment is a credit).
     */
    public function ctaBalance(): string
    {
        return Dec::neg($this->cta);
    }
}
