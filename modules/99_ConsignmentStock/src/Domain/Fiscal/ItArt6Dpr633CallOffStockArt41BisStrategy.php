<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Fiscal;

use DateTimeImmutable;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\FiscalJurisdiction;
use Modules\ConsignmentStock\Domain\Enums\IntrastatSection;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;

/**
 * Italy and EU: VAT suspension of the contratto estimatorio, conto deposito and conto visione up to one year from the delivery (Art. 6 co. 2 lett. d DPR 633/1972)
 * and the EU call-off stock (Art. 41-bis DL 331/1993, Art. 17-bis Directive 2006/112/EC) with the register of Art. 50 co. 5-bis DL 331/1993 and the INTRASTAT
 * sections 1-sexies / 2-quinquies. After 365 days the supply is taxable by law: the invoice is mandatory.
 */
final class ItArt6Dpr633CallOffStockArt41BisStrategy implements ConsignmentStockFiscalStrategy
{
    public const int STATUTORY_MAX_DAYS = 365;

    public function jurisdiction(): FiscalJurisdiction
    {
        return FiscalJurisdiction::ItEu;
    }

    public function deadline(DateTimeImmutable $deliveryDate, int $agreementMaxDays): DateTimeImmutable
    {
        $days = max(1, min($agreementMaxDays, self::STATUTORY_MAX_DAYS));

        return $deliveryDate->setTime(0, 0)->modify('+'.$days.' days');
    }

    public function expiryInvoiceIsMandatory(): bool
    {
        return true;
    }

    public function keepsStatutoryRegister(): bool
    {
        return true;
    }

    public function intrastatSection(Direction $direction, RegisterMovementType $movement, bool $crossBorderEu): ?IntrastatSection
    {
        if (! $crossBorderEu) {
            return null;
        }

        return $direction->isOutbound() ? IntrastatSection::Intra1Sexies : IntrastatSection::Intra2Quinquies;
    }

    public function registerNoteKey(Direction $direction, RegisterMovementType $movement): string
    {
        return match ($movement) {
            RegisterMovementType::Dispatch => $direction->isOutbound() ? 'IT_EU.DISPATCH_OUT' : 'IT_EU.RECEIPT_IN',
            RegisterMovementType::Consumption => 'IT_EU.CONSUMPTION',
            RegisterMovementType::Return => 'IT_EU.RETURN',
            RegisterMovementType::ExpiryInvoice => 'IT_EU.EXPIRY',
        };
    }

    public function legalBasisKey(): string
    {
        return 'IT_EU.VALUATION';
    }

    public function valuationTreatment(Direction $direction): string
    {
        return $direction->isOutbound() ? 'balance_sheet' : 'insurance_only';
    }
}
