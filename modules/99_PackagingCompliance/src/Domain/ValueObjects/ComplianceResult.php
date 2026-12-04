<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Support\Dec;

/**
 * Outcome of a compliance strategy: the contributions, how they are shown and the legal notices to print.
 */
final readonly class ComplianceResult
{
    /**
     * @param  list<ContributionLine>  $contributions
     * @param  list<LegalNotice>  $notices
     */
    public function __construct(
        public string $country,
        public DisplayMode $displayMode,
        public array $contributions,
        public array $notices,
    ) {}

    /**
     * The lines to print on the document: the contributions with an amount to charge, only when they are itemized.
     *
     * @return list<ContributionLine>
     */
    public function chargedLines(): array
    {
        if ($this->displayMode !== DisplayMode::Itemized) {
            return [];
        }

        return array_values(array_filter($this->contributions, static fn (ContributionLine $line): bool => Dec::isPositive($line->netAmount)));
    }

    public function totalNet(): string
    {
        return array_reduce($this->contributions, static fn (string $sum, ContributionLine $line): string => Dec::add($sum, $line->netAmount), '0');
    }

    public function totalGross(): string
    {
        return array_reduce($this->contributions, static fn (string $sum, ContributionLine $line): string => Dec::add($sum, $line->grossAmount), '0');
    }

    public function totalExempt(): string
    {
        return array_reduce($this->contributions, static fn (string $sum, ContributionLine $line): string => Dec::add($sum, $line->exemptAmount), '0');
    }
}
