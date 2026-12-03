<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Fiscal;

use DateTimeImmutable;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\FiscalJurisdiction;
use Modules\ConsignmentStock\Domain\Enums\IntrastatSection;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;

/**
 * Switzerland: the Konsignationslager of the ESTV practice (MWST-Info 04 and 06), domestic and cross-border. The supply takes place when the goods are withdrawn
 * from the consignment stock (no statutory one year limit: the deadline is the contractual one of the agreement). At the year end the own goods at third parties
 * stay on the balance sheet (CO Art. 959c, OIC 13 for the Italian group accounts) while the supplier goods at our premises are kept off the assets and tracked
 * for the insurance value (fire, theft). There is no INTRASTAT in Switzerland.
 */
final class ChKonsignationslagerZollMwStStrategy implements ConsignmentStockFiscalStrategy
{
    public function jurisdiction(): FiscalJurisdiction
    {
        return FiscalJurisdiction::Ch;
    }

    public function deadline(DateTimeImmutable $deliveryDate, int $agreementMaxDays): DateTimeImmutable
    {
        return $deliveryDate->setTime(0, 0)->modify('+'.max(1, $agreementMaxDays).' days');
    }

    public function expiryInvoiceIsMandatory(): bool
    {
        return false;
    }

    public function keepsStatutoryRegister(): bool
    {
        return true;
    }

    public function intrastatSection(Direction $direction, RegisterMovementType $movement, bool $crossBorderEu): ?IntrastatSection
    {
        return null;
    }

    public function registerNoteKey(Direction $direction, RegisterMovementType $movement): string
    {
        return match ($movement) {
            RegisterMovementType::Dispatch => $direction->isOutbound() ? 'CH.DISPATCH_OUT' : 'CH.RECEIPT_IN',
            RegisterMovementType::Consumption => 'CH.CONSUMPTION',
            RegisterMovementType::Return => 'CH.RETURN',
            RegisterMovementType::ExpiryInvoice => 'CH.EXPIRY',
        };
    }

    public function legalBasisKey(): string
    {
        return 'CH.VALUATION';
    }

    public function valuationTreatment(Direction $direction): string
    {
        return $direction->isOutbound() ? 'balance_sheet' : 'insurance_only';
    }
}
