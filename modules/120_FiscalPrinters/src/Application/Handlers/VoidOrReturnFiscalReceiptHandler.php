<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use App\Services\Tenancy\TenantClock;
use Modules\FiscalPrinters\Application\Commands\VoidOrReturnFiscalReceiptCommand;
use Modules\FiscalPrinters\Application\Services\FiscalReceiptIssuer;
use Modules\FiscalPrinters\Application\Services\OpenDayLedger;
use Modules\FiscalPrinters\Application\Services\ReceiptDraftFactory;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\OriginalReceiptReference;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptDraft;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptLine;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

/**
 * Voids or returns a receipt. Both name the original with the tuple the RT needs (serial number, date, Z closure, receipt number), are issued on the
 * device of the original and refund through the same tender. A receipt is voided once, and only while its day is open (in Italy an Annullo is not
 * possible after the Z closure: a Reso is); a return can be repeated until the returned amount reaches the total of the original.
 */
final readonly class VoidOrReturnFiscalReceiptHandler
{
    private const array Live = [EmissionTransmissionStatus::Pending, EmissionTransmissionStatus::Sent, EmissionTransmissionStatus::Simulated];

    public function __construct(
        private FiscalReceiptIssuer $issuer,
        private ReceiptDraftFactory $drafts,
        private OpenDayLedger $day,
        private TenantClock $clock,
    ) {}

    /**
     * @throws FiscalComplianceException
     */
    public function handle(VoidOrReturnFiscalReceiptCommand $command): FiscalReceiptEmission
    {
        $original = FiscalReceiptEmission::query()->findOrFail($command->originalEmissionId);

        if ($original->document_type !== ReceiptDocumentType::SaleReceipt || ! $original->transmission_status->isIssued()) {
            throw FiscalComplianceException::invalid('original_emission_id', 'original_not_issued_sale');
        }

        $device = FiscalPrinterDevice::query()->findOrFail($original->fiscal_device_id);
        $isVoid = $command->documentType === ReceiptDocumentType::VoidReceipt;
        $lines = $isVoid || $command->lines === null || $command->lines === []
            ? $this->drafts->linesOf($original->lines_json ?? [])
            : $this->drafts->linesOf($command->lines);

        $draft = new ReceiptDraft(
            documentType: $command->documentType,
            lines: $lines,
            original: new OriginalReceiptReference(
                emissionId: $original->id,
                matricolaRt: $device->matricola_rt,
                emissionDate: $original->emitted_at === null ? null : $this->clock->businessDate($original->emitted_at),
                zClosureNumber: $original->z_closure_number,
                receiptNumber: $original->receipt_progressive_number,
            ),
            posOrderId: $original->pos_order_id,
        );

        return $this->issuer->issue(
            $device,
            $this->withRefundTender($draft, $original),
            $command->userId,
            fn (FiscalPrinterDevice $locked) => $this->guard($locked, $original, $isVoid, $draft),
            [
                'original_emission_id' => $original->id,
                'original_matricola_rt' => $device->matricola_rt,
                'original_emission_date' => $original->emitted_at === null ? null : $this->clock->businessDate($original->emitted_at),
                'original_z_closure_number' => $original->z_closure_number,
                'original_receipt_number' => $original->receipt_progressive_number,
                'void_reason' => $command->reason === null ? null : mb_substr($command->reason, 0, 255),
            ],
        );
    }

    /**
     * A refund goes back the way the money came: the cash and electronic shares of the original, in proportion to what is taken back. The cash share
     * is the exact one, before any cash rounding.
     */
    private function withRefundTender(ReceiptDraft $draft, FiscalReceiptEmission $original): ReceiptDraft
    {
        $total = array_reduce($draft->lines, static fn (string $sum, ReceiptLine $line): string => bcadd($sum, $line->gross(), 2), '0.00');
        $originalTotal = (string) $original->total_amount;
        $exactCash = bcsub((string) $original->cash_amount, (string) $original->cash_rounding_delta, 2);
        $cash = bccomp($originalTotal, '0', 2) === 0 ? '0.00' : bcround(bcdiv(bcmul($total, $exactCash, 6), $originalTotal, 6), 2);

        return new ReceiptDraft(
            documentType: $draft->documentType,
            lines: $draft->lines,
            cashAmount: $cash,
            electronicAmount: bcsub($total, $cash, 2),
            original: $draft->original,
            posOrderId: $draft->posOrderId,
        );
    }

    /**
     * @throws FiscalComplianceException
     */
    private function guard(FiscalPrinterDevice $device, FiscalReceiptEmission $original, bool $isVoid, ReceiptDraft $draft): void
    {
        $reversals = FiscalReceiptEmission::query()
            ->where('original_emission_id', $original->id)
            ->whereIn('transmission_status', array_map(static fn (EmissionTransmissionStatus $status): string => $status->value, self::Live))
            ->get();

        if ($reversals->contains(fn (FiscalReceiptEmission $row): bool => $row->document_type === ReceiptDocumentType::VoidReceipt)) {
            throw FiscalComplianceException::invalid('original_emission_id', 'already_voided');
        }

        if ($isVoid) {
            if ($reversals->isNotEmpty()) {
                throw FiscalComplianceException::invalid('original_emission_id', 'void_after_return');
            }

            if ($device->country_code === 'IT' && $original->z_closure_number !== $this->day->openZNumber($device)) {
                throw FiscalComplianceException::invalid('original_emission_id', 'void_after_closure');
            }

            return;
        }

        $returned = $reversals->reduce(static fn (string $sum, FiscalReceiptEmission $row): string => bcadd($sum, (string) $row->total_amount, 2), '0.00');
        $requested = array_reduce($draft->lines, static fn (string $sum, ReceiptLine $line): string => bcadd($sum, $line->gross(), 2), '0.00');

        if (bccomp(bcadd($returned, $requested, 2), (string) $original->total_amount, 2) > 0) {
            throw FiscalComplianceException::invalid('lines', 'return_exceeds_original', ['remaining' => bcsub((string) $original->total_amount, $returned, 2)]);
        }
    }
}
