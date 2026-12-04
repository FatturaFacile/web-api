<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use Modules\FiscalPrinters\Application\Commands\EmitFiscalReceiptCommand;
use Modules\FiscalPrinters\Application\Services\FiscalReceiptIssuer;
use Modules\FiscalPrinters\Application\Services\ReceiptDraftFactory;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\Services\SwissCashRounding;
use Modules\FiscalPrinters\Infrastructure\Transport\ProtocolBuilderRegistry;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * What a receipt would look like on a device, without recording or sending anything: the totals with the tender split and the cash rounding, the VAT
 * breakdown, the raw protocol payload and the lottery barcode. The till uses it for the live Swiss rounding calculator and the payload inspector.
 */
final readonly class PreviewFiscalReceiptHandler
{
    public function __construct(
        private FiscalReceiptIssuer $issuer,
        private ReceiptDraftFactory $drafts,
        private ProtocolBuilderRegistry $builders,
    ) {}

    /**
     * @return array<string, mixed>
     *
     * @throws FiscalComplianceException
     */
    public function handle(EmitFiscalReceiptCommand $command): array
    {
        $device = FiscalPrinterDevice::query()->findOrFail($command->fiscalDeviceId);
        $prepared = $this->issuer->preview($device, $this->drafts->forSale($device, $command->data));
        $builder = $this->builders->forDevice($device);

        return [
            'document_type' => $prepared->documentType->value,
            'total_amount' => $prepared->totalAmount,
            'cash_amount' => $prepared->cashAmount,
            'electronic_amount' => $prepared->electronicAmount,
            'cash_rounding_delta' => $prepared->cashRoundingDelta,
            'cash_rounding_step' => $prepared->countryCode === 'CH' ? SwissCashRounding::Step : null,
            'vat_breakdown' => $prepared->vatBreakdown,
            'payload' => $builder->buildReceipt($prepared, $device),
            'payload_format' => $device->driver_protocol->payloadFormat(),
            'uid_mwst' => $prepared->uidMwst,
            'lottery_barcode' => $prepared->lotteryCode === null ? null : ['symbology' => 'CODE128', 'data' => $prepared->lotteryCode],
            'warnings' => $prepared->warnings,
        ];
    }
}
