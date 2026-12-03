<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Commands;

/**
 * Calculate the royalty statement of an agreement and a period (sales, deductions, tiers, advance recoupment, minimum guarantee shortfall, withholding);
 * with `persist` the calculation is saved as the draft of the period.
 */
final readonly class CalculateQuarterlyRoyaltyStatementAndShortfallCommand
{
    /**
     * @param  array<string, mixed>  $overrides  figures reported by the counterparty
     */
    public function __construct(
        public string $agreementId,
        public string $periodStart,
        public string $periodEnd,
        public array $overrides,
        public bool $persist,
        public ?string $userId,
    ) {}
}
