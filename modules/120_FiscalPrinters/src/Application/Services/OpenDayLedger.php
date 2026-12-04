<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

/**
 * What the application knows about the open fiscal day of a device: the Z closure number the next receipts belong to (the one after the last closure),
 * the next progressive number and the receipts issued so far. Callers hold the lock of the device row while they number a receipt.
 */
final class OpenDayLedger
{
    public function openZNumber(FiscalPrinterDevice $device): int
    {
        return ((int) DailyCorrispettiviClosure::query()->where('fiscal_device_id', $device->id)->max('z_report_number')) + 1;
    }

    public function nextProgressive(FiscalPrinterDevice $device): int
    {
        return ((int) FiscalReceiptEmission::query()
            ->where('fiscal_device_id', $device->id)
            ->where('z_closure_number', $this->openZNumber($device))
            ->max('receipt_progressive_number')) + 1;
    }

    /**
     * The receipts of the open day the device accepted, oldest first.
     *
     * @return Collection<int, FiscalReceiptEmission>
     */
    public function openEmissions(FiscalPrinterDevice $device): Collection
    {
        return FiscalReceiptEmission::query()
            ->where('fiscal_device_id', $device->id)
            ->where('z_closure_number', $this->openZNumber($device))
            ->whereIn('transmission_status', [EmissionTransmissionStatus::Sent->value, EmissionTransmissionStatus::Simulated->value])
            ->orderBy('emitted_at')
            ->get();
    }
}
