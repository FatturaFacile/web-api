<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Strategies;

use Modules\FiscalPrinters\Domain\Contracts\PosFiscalComplianceStrategy;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\Services\ItalianVatDepartments;
use Modules\FiscalPrinters\Domain\Services\LotteryCode;
use Modules\FiscalPrinters\Domain\Services\TenderSplitter;
use Modules\FiscalPrinters\Domain\Services\VatBreakdownCalculator;
use Modules\FiscalPrinters\Domain\ValueObjects\OriginalReceiptReference;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptDraft;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The Italian rules of the Registratore Telematico: lines booked on the RT departments (22%, 10%, 5%, 4% and the natures N1 to N6), the total split
 * between cash and electronic payment, the optional Lotteria degli Scontrini code (only with an electronic payment, never on a void or a return)
 * and, for a void (Annullo) or a return (Reso), the tuple that identifies the original receipt: RT serial number, date, Z closure and number.
 */
final readonly class ItalianRegistratoreTelematicoStrategy implements PosFiscalComplianceStrategy
{
    public function __construct(
        private VatBreakdownCalculator $breakdown = new VatBreakdownCalculator,
        private TenderSplitter $tender = new TenderSplitter,
    ) {}

    public function countryCode(): string
    {
        return 'IT';
    }

    public function prepare(ReceiptDraft $draft, FiscalPrinterDevice $device): PreparedReceipt
    {
        if ($draft->lines === []) {
            throw FiscalComplianceException::invalid('lines', 'no_lines');
        }

        $mapping = ItalianVatDepartments::mapping($device->vat_department_mapping_json);
        $departments = [];

        foreach ($draft->lines as $line) {
            if (bccomp($line->quantity, '0', 4) <= 0 || bccomp($line->unitPrice, '0', 4) < 0 || trim($line->description) === '') {
                throw FiscalComplianceException::invalid('lines', 'line_invalid');
            }

            $departments[] = ItalianVatDepartments::departmentOf($line->taxRate, ItalianVatDepartments::natureOf($line), $mapping);
        }

        $total = $this->breakdown->total($draft->lines);

        if (bccomp($total, '0', 2) <= 0) {
            throw FiscalComplianceException::invalid('lines', 'total_not_positive');
        }

        $tender = $this->tender->split($total, $draft->cashAmount, $draft->electronicAmount);

        return new PreparedReceipt(
            documentType: $draft->documentType,
            countryCode: 'IT',
            lines: $draft->lines,
            lineDepartments: $departments,
            totalAmount: $total,
            cashAmount: $tender['cash'],
            electronicAmount: $tender['electronic'],
            cashRoundingDelta: '0.00',
            vatBreakdown: $this->breakdown->calculate(
                $draft->lines,
                ItalianVatDepartments::natureOf(...),
                static fn (string $rate, ?string $nature): int => ItalianVatDepartments::departmentOf($rate, $nature, $mapping),
            ),
            lotteryCode: $this->lottery($draft, $tender['electronic']),
            customerTaxId: $this->customerTaxId($draft->customerTaxId),
            original: $draft->original,
            originalReferenceText: $this->referenceText($draft),
            uidMwst: null,
            posOrderId: $draft->posOrderId,
        );
    }

    /**
     * @throws FiscalComplianceException
     */
    private function lottery(ReceiptDraft $draft, string $electronic): ?string
    {
        if ($draft->lotteryCode === null || $draft->lotteryCode === '') {
            return null;
        }

        if ($draft->documentType->isReversal()) {
            throw FiscalComplianceException::invalid('lottery_code', 'lottery_not_on_reversal');
        }

        LotteryCode::assertValid($draft->lotteryCode);

        if (bccomp($electronic, '0', 2) <= 0) {
            throw FiscalComplianceException::invalid('lottery_code', 'lottery_requires_electronic');
        }

        return $draft->lotteryCode;
    }

    /**
     * The Codice Fiscale (16 characters) or the Partita IVA (11 digits) of a customer who asks for the invoice.
     *
     * @throws FiscalComplianceException
     */
    private function customerTaxId(?string $taxId): ?string
    {
        if ($taxId === null || trim($taxId) === '') {
            return null;
        }

        $taxId = strtoupper(preg_replace('/\s+/', '', $taxId) ?? '');

        if (preg_match('/^([A-Z0-9]{16}|\d{11})$/', $taxId) !== 1) {
            throw FiscalComplianceException::invalid('customer_tax_id', 'customer_tax_id_invalid');
        }

        return $taxId;
    }

    /**
     * `VOID 0001 0023 25092025 99IEC000123`: the keyword, the Z closure, the receipt number, the date as ddmmyyyy and the serial number of the RT.
     *
     * @throws FiscalComplianceException
     */
    private function referenceText(ReceiptDraft $draft): ?string
    {
        if (! $draft->documentType->isReversal()) {
            return null;
        }

        $original = $draft->original;

        if (! $original instanceof OriginalReceiptReference) {
            throw FiscalComplianceException::invalid('original_emission_id', 'reference_required');
        }

        if (! $original->isComplete()) {
            throw FiscalComplianceException::invalid('original_emission_id', 'reference_incomplete');
        }

        return sprintf(
            '%s %04d %04d %s %s',
            $draft->documentType === ReceiptDocumentType::VoidReceipt ? 'VOID' : 'REFUND',
            (int) $original->zClosureNumber,
            (int) $original->receiptNumber,
            date('dmY', (int) strtotime((string) $original->emissionDate)),
            $original->matricolaRt,
        );
    }
}
