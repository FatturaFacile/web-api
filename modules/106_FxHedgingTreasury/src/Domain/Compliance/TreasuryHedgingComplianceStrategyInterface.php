<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\AssetClass;
use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;
use Modules\FxHedgingTreasury\Domain\Enums\Jurisdiction;

/**
 * Jurisdiction rules of the treasury: the accounting of derivatives (OIC 32 in Italy, Art. 960b CO and Swiss GAAP FER 27 in Switzerland), the
 * validation of intercompany interest rates (ESTV safe harbour) and the withholding taxes on interest. The resolver picks the implementation from
 * the jurisdiction of the company.
 */
interface TreasuryHedgingComplianceStrategyInterface
{
    public function jurisdiction(): Jurisdiction;

    /** The accounting standard that governs the valuation (a stable code: OIC32, FER27). */
    public function standard(): string;

    /** What the books show for a derivative of a fair value; a standard may recognise less than the fair value. */
    public function carryingAmount(HedgePurpose $purpose, string $fairValue, bool $observableMarket): string;

    /**
     * Entries of a revaluation (year end or any valuation date).
     *
     * @return list<ProposedEntryLine>
     */
    public function valuationEntries(DerivativeAccountingContext $context): array;

    /**
     * Entries of the cash settlement of a share of a derivative.
     *
     * @return list<ProposedEntryLine>
     */
    public function settlementEntries(SettlementAccountingContext $context): array;

    /**
     * Release of the hedge reserve (or the deferred hedge result) to the income statement when the hedged cash flow occurs.
     *
     * @return list<ProposedEntryLine>
     */
    public function recyclingEntries(SettlementAccountingContext $context): array;

    /**
     * Structured data of the notes (Nota Integrativa / Swiss GAAP FER 27 disclosure) from the derivative rows of the year.
     *
     * @param  list<array<string, mixed>>  $derivatives
     * @return array<string, mixed>
     */
    public function disclosure(array $derivatives, int $year): array;

    public function validateIntercompanyRate(RateCheckInput $input): SafeHarbourVerdict;

    /** Withholding tax on the interest of an intercompany financing paid to a company of the given jurisdiction. */
    public function withholdingOnIntercompanyInterest(string $grossInterest, string $payeeJurisdiction, bool $associatedCompany): WithholdingResult;

    /** Withholding tax on the income (coupon, interest) of a security. */
    public function withholdingOnSecurityIncome(AssetClass $class, string $grossIncome): WithholdingResult;
}
