<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Fiscal;

use DateTimeImmutable;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\FiscalJurisdiction;
use Modules\ConsignmentStock\Domain\Enums\IntrastatSection;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;

/**
 * Fiscal rules of a consignment / call-off stock agreement per jurisdiction (the IConsignmentStockFiscalStrategy of the issue): the deadline of the tax
 * suspension, the taxable event, the register annotations and the balance-sheet treatment of the stock.
 */
interface ConsignmentStockFiscalStrategy
{
    public function jurisdiction(): FiscalJurisdiction;

    /** Last day of the suspension: the delivery date plus the days of the agreement, capped by the statutory limit where the law sets one. */
    public function deadline(DateTimeImmutable $deliveryDate, int $agreementMaxDays): DateTimeImmutable;

    /** Whether the invoice for the taxable event at the deadline is a legal obligation (otherwise it follows the flag of the agreement). */
    public function expiryInvoiceIsMandatory(): bool;

    /** Whether the movements are written to the register of Art. 50 co. 5-bis DL 331/1993. */
    public function keepsStatutoryRegister(): bool;

    /** INTRASTAT section of the movement, null where the movement is not reported (domestic, CH). */
    public function intrastatSection(Direction $direction, RegisterMovementType $movement, bool $crossBorderEu): ?IntrastatSection;

    /** Key of the legal annotation written to the register (translation CONSIGNMENT.LEGAL.<KEY>). */
    public function registerNoteKey(Direction $direction, RegisterMovementType $movement): string;

    /** Key of the legal basis shown by the valuation report. */
    public function legalBasisKey(): string;

    /** Treatment of the stock at the year end: balance_sheet (own goods at third parties) or insurance_only (third party goods at our premises). */
    public function valuationTreatment(Direction $direction): string;
}
