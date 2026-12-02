<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\Jurisdiction;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;

/**
 * Picks the compliance strategy of a jurisdiction (CH or IT). Any other jurisdiction is refused: there is no rule set for it.
 */
final readonly class ComplianceStrategyResolver
{
    public function __construct(
        private ChEstvSafeHarbourInterestFer27Strategy $switzerland,
        private ItOic32StrumentiFinanziariDerivatiStrategy $italy,
    ) {}

    /**
     * @throws FxHedgingException unsupported_jurisdiction
     */
    public function forJurisdiction(string $jurisdiction): TreasuryHedgingComplianceStrategyInterface
    {
        return match (Jurisdiction::tryFrom(strtoupper(trim($jurisdiction)))) {
            Jurisdiction::Ch => $this->switzerland,
            Jurisdiction::It => $this->italy,
            default => throw FxHedgingException::because('unsupported_jurisdiction', ['jurisdiction' => $jurisdiction]),
        };
    }

    public function supports(string $jurisdiction): bool
    {
        return Jurisdiction::tryFrom(strtoupper(trim($jurisdiction))) !== null;
    }
}
