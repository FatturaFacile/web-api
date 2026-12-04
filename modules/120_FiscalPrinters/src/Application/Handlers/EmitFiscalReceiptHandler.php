<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use Modules\FiscalPrinters\Application\Commands\EmitFiscalReceiptCommand;
use Modules\FiscalPrinters\Application\Services\FiscalReceiptIssuer;
use Modules\FiscalPrinters\Application\Services\ReceiptDraftFactory;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

/**
 * Emits a sale receipt: the order is checked, the strategy of the country of the device validates and splits it (VAT departments and lottery code in
 * Italy, 5 Rappen cash rounding in Switzerland), the protocol payload is built and handed to the device, and the emission is recorded. A POS order
 * has at most one live sale receipt.
 */
final readonly class EmitFiscalReceiptHandler
{
    public function __construct(
        private FiscalReceiptIssuer $issuer,
        private ReceiptDraftFactory $drafts,
    ) {}

    /**
     * @throws FiscalComplianceException
     */
    public function handle(EmitFiscalReceiptCommand $command): FiscalReceiptEmission
    {
        $device = FiscalPrinterDevice::query()->findOrFail($command->fiscalDeviceId);
        $draft = $this->drafts->forSale($device, $command->data);

        return $this->issuer->issue($device, $draft, $command->userId, function () use ($draft): void {
            if ($draft->posOrderId === null) {
                return;
            }

            $live = FiscalReceiptEmission::query()
                ->where('pos_order_id', $draft->posOrderId)
                ->where('document_type', ReceiptDocumentType::SaleReceipt->value)
                ->whereIn('transmission_status', [EmissionTransmissionStatus::Pending->value, EmissionTransmissionStatus::Sent->value, EmissionTransmissionStatus::Simulated->value])
                ->exists();

            if ($live) {
                throw FiscalComplianceException::invalid('pos_order_id', 'order_already_emitted');
            }
        });
    }
}
