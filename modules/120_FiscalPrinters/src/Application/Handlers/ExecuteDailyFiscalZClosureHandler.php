<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use App\Services\Tenancy\TenantClock;
use Illuminate\Support\Facades\DB;
use Modules\FiscalPrinters\Application\Commands\ExecuteDailyFiscalZClosureCommand;
use Modules\FiscalPrinters\Application\Services\ClosureLedgerPoster;
use Modules\FiscalPrinters\Application\Services\ClosureTransmitter;
use Modules\FiscalPrinters\Application\Services\ClosureXmlBuilder;
use Modules\FiscalPrinters\Application\Services\CorrispettiviRegisterWriter;
use Modules\FiscalPrinters\Application\Services\FiscalDeviceGateway;
use Modules\FiscalPrinters\Application\Services\OpenDayLedger;
use Modules\FiscalPrinters\Application\Services\ZClosureCalculator;
use Modules\FiscalPrinters\Domain\Enums\ClosureTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\ValueObjects\ZReportTotals;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceExchange;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceUnreachableException;
use Modules\FiscalPrinters\Infrastructure\Transport\ProtocolBuilderRegistry;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;
use Throwable;

/**
 * Closes the fiscal day of a device. The device (or, for a printer that does not close the day, the receipts of the application) gives the totals; the
 * closure is recorded once per device and day, entered in the corrispettivi register (Mod 029), sent to the Agenzia delle Entrate and posted to the
 * ledger (Mod 012). The device is called before and the ledger and the tax authority after the transaction, so a failure of either never undoes a Z
 * report the printer already made: the closure stays, and the retry completes what is missing.
 */
final readonly class ExecuteDailyFiscalZClosureHandler
{
    public function __construct(
        private FiscalDeviceGateway $gateway,
        private ProtocolBuilderRegistry $builders,
        private OpenDayLedger $day,
        private ZClosureCalculator $calculator,
        private ClosureXmlBuilder $xml,
        private CorrispettiviRegisterWriter $register,
        private ClosureLedgerPoster $ledger,
        private ClosureTransmitter $transmitter,
        private TenantClock $clock,
    ) {}

    /**
     * @throws FiscalComplianceException
     */
    public function handle(ExecuteDailyFiscalZClosureCommand $command): DailyCorrispettiviClosure
    {
        $device = FiscalPrinterDevice::query()->findOrFail($command->fiscalDeviceId);
        $date = $command->closureDate ?? $this->clock->today()->toDateString();

        if ($date > $this->clock->today()->toDateString()) {
            throw FiscalComplianceException::invalid('closure_date', 'closure_future_day');
        }

        $this->assertNotClosed($device, $date);

        if (FiscalReceiptEmission::query()->where('fiscal_device_id', $device->id)->where('transmission_status', EmissionTransmissionStatus::Pending->value)->exists()) {
            throw FiscalComplianceException::invalid('fiscal_device_id', 'closure_pending_emissions');
        }

        $builder = $this->builders->forDevice($device);

        try {
            $exchange = $this->gateway->requestZClosure($device, $date);
        } catch (DeviceUnreachableException $e) {
            $device->forceFill(['status' => DeviceStatus::Offline])->save();

            throw FiscalComplianceException::invalid('fiscal_device_id', 'device_unreachable', ['message' => $e->getMessage()]);
        }

        $totals = $builder->reportsZClosure() && $exchange->isAnswered() && $exchange->mode !== DeviceExchange::Bridge
            ? $builder->parseZReport((string) $exchange->response)
            : $this->localTotals($device);

        $closure = DB::transaction(function () use ($device, $date, $totals, $command): DailyCorrispettiviClosure {
            $locked = FiscalPrinterDevice::query()->lockForUpdate()->findOrFail($device->id);
            $this->assertNotClosed($locked, $date);

            $closure = DailyCorrispettiviClosure::query()->create([
                'fiscal_device_id' => $locked->id,
                'closure_date' => $date,
                'z_report_number' => $totals->zReportNumber,
                'receipts_count' => $totals->receiptsCount,
                'voids_count' => $totals->voidsCount,
                'returns_count' => $totals->returnsCount,
                'total_cash' => $totals->totalCash,
                'total_electronic_payment' => $totals->totalElectronic,
                'total_amount' => $totals->totalAmount,
                'total_vat_breakdown_json' => $totals->vatBreakdown,
                'raw_z_xml_payload' => $this->xml->build($locked, $date, $totals),
                'ade_transmission_id' => $totals->transmissionId,
                'transmission_status' => $totals->transmissionId !== null ? ClosureTransmissionStatus::Transmitted : ClosureTransmissionStatus::Pending,
                'closed_by_user_id' => $command->userId,
                'closed_at' => now(),
            ]);

            $closure->forceFill(['corrispettivi_register_entry_id' => $this->register->register($closure)])->save();
            $locked->forceFill(['last_z_closure_at' => now(), 'status' => DeviceStatus::Online, 'last_ping_at' => now()])->save();

            return $closure;
        });

        return $this->complete($closure, $device, $command->userId);
    }

    /**
     * The steps after the commit: the transmission and the ledger entry. Each can fail without losing the closure.
     */
    public function complete(DailyCorrispettiviClosure $closure, FiscalPrinterDevice $device, ?string $userId): DailyCorrispettiviClosure
    {
        if ($closure->transmission_status !== ClosureTransmissionStatus::Transmitted || $closure->ade_transmission_id === null) {
            $closure = $this->transmitter->transmit($closure, $device);
        }

        try {
            $journalId = $this->ledger->post($closure, $userId);

            if ($journalId !== null) {
                $closure->forceFill(['journal_entry_id' => $journalId])->save();
            }
        } catch (Throwable $e) {
            report($e);
        }

        return $closure->refresh();
    }

    private function localTotals(FiscalPrinterDevice $device): ZReportTotals
    {
        return $this->calculator->totals($this->day->openEmissions($device), $this->day->openZNumber($device));
    }

    /**
     * @throws FiscalComplianceException
     */
    private function assertNotClosed(FiscalPrinterDevice $device, string $date): void
    {
        if (DailyCorrispettiviClosure::query()->where('fiscal_device_id', $device->id)->whereDate('closure_date', $date)->exists()) {
            throw FiscalComplianceException::invalid('closure_date', 'closure_exists', ['date' => $date]);
        }
    }
}
