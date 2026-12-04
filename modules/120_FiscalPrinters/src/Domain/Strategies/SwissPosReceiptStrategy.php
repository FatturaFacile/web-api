<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Strategies;

use Modules\FiscalPrinters\Domain\Contracts\PosFiscalComplianceStrategy;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\Services\SwissCashRounding;
use Modules\FiscalPrinters\Domain\Services\SwissUidMwst;
use Modules\FiscalPrinters\Domain\Services\TenderSplitter;
use Modules\FiscalPrinters\Domain\Services\VatBreakdownCalculator;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptDraft;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The Swiss rules of a till receipt (Kassenbon): the MWST rates 8.1% standard, 2.6% reduced, 3.8% accommodation and 0.0% exempt, the UID-MWST of the
 * company on the receipt and the 5 Rappen rounding of the cash share only (cards, TWINT and other electronic amounts stay exact to CHF 0.01). The
 * rounding is recorded as a delta, so that the till and the ledger can book it.
 */
final readonly class SwissPosReceiptStrategy implements PosFiscalComplianceStrategy
{
    /** @var list<string> */
    public const array Rates = ['8.10', '2.60', '3.80', '0.00'];

    /** @var list<string> */
    public const array DisplayRates = ['8.1', '2.6', '3.8', '0.0'];

    public function __construct(
        private VatBreakdownCalculator $breakdown = new VatBreakdownCalculator,
        private TenderSplitter $tender = new TenderSplitter,
        private SwissCashRounding $rounding = new SwissCashRounding,
    ) {}

    public function countryCode(): string
    {
        return 'CH';
    }

    public function prepare(ReceiptDraft $draft, FiscalPrinterDevice $device): PreparedReceipt
    {
        if ($draft->lines === []) {
            throw FiscalComplianceException::invalid('lines', 'no_lines');
        }

        foreach ($draft->lines as $line) {
            if (bccomp($line->quantity, '0', 4) <= 0 || bccomp($line->unitPrice, '0', 4) < 0 || trim($line->description) === '') {
                throw FiscalComplianceException::invalid('lines', 'line_invalid');
            }

            if (! in_array(bcadd($line->taxRate, '0', 2), self::Rates, true)) {
                throw FiscalComplianceException::invalid('lines', 'swiss_vat_rate_invalid', ['rate' => $line->taxRate]);
            }
        }

        if ($draft->lotteryCode !== null && $draft->lotteryCode !== '') {
            throw FiscalComplianceException::invalid('lottery_code', 'lottery_not_applicable');
        }

        $uid = $this->uidMwst($device);
        $total = $this->breakdown->total($draft->lines);

        if (bccomp($total, '0', 2) <= 0) {
            throw FiscalComplianceException::invalid('lines', 'total_not_positive');
        }

        $tender = $this->tender->split($total, $draft->cashAmount, $draft->electronicAmount);
        $cash = $this->rounding->round($tender['cash']);

        return new PreparedReceipt(
            documentType: $draft->documentType,
            countryCode: 'CH',
            lines: $draft->lines,
            lineDepartments: array_fill(0, count($draft->lines), 1),
            totalAmount: $total,
            cashAmount: $cash,
            electronicAmount: $tender['electronic'],
            cashRoundingDelta: $this->rounding->delta($tender['cash']),
            vatBreakdown: $this->breakdown->calculate($draft->lines, static fn (): ?string => null, static fn (): ?int => null),
            lotteryCode: null,
            customerTaxId: null,
            original: $draft->original,
            originalReferenceText: $this->referenceText($draft),
            uidMwst: $uid,
            posOrderId: $draft->posOrderId,
        );
    }

    /**
     * @throws FiscalComplianceException
     */
    private function uidMwst(FiscalPrinterDevice $device): string
    {
        $uid = trim((string) $device->uid_mwst);

        if ($uid === '') {
            throw FiscalComplianceException::invalid('uid_mwst', 'uid_mwst_missing');
        }

        return SwissUidMwst::normalize($uid) ?? throw FiscalComplianceException::invalid('uid_mwst', 'uid_mwst_invalid');
    }

    private function referenceText(ReceiptDraft $draft): ?string
    {
        $original = $draft->original;

        if (! $draft->documentType->isReversal() || $original === null || $original->receiptNumber === null) {
            return null;
        }

        return sprintf('REF %d %s', $original->receiptNumber, (string) $original->emissionDate);
    }
}
