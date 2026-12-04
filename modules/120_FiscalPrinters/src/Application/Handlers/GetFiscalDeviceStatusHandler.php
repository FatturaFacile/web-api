<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use App\Services\Tenancy\TenantClock;
use Modules\FiscalPrinters\Application\Queries\GetFiscalDeviceStatusQuery;
use Modules\FiscalPrinters\Application\Services\FiscalDeviceGateway;
use Modules\FiscalPrinters\Application\Services\OpenDayLedger;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceStatusReport;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceUnreachableException;
use Modules\FiscalPrinters\Infrastructure\Transport\ProtocolBuilderRegistry;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * Asks the device for its status (operating state, firmware, fiscal memory, paper) and stores it. A device that does not answer is `Offline`. The
 * report also lists the days that are still open and past: a Z closure is due for each of them. A device behind the bridge reports nothing, so its
 * last known status is returned.
 */
final readonly class GetFiscalDeviceStatusHandler
{
    private const int MemoryNearFullPercent = 90;

    public function __construct(
        private FiscalDeviceGateway $gateway,
        private ProtocolBuilderRegistry $builders,
        private OpenDayLedger $day,
        private TenantClock $clock,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetFiscalDeviceStatusQuery $query): array
    {
        $device = FiscalPrinterDevice::query()->findOrFail($query->fiscalDeviceId);
        $mode = $this->gateway->mode($device);
        $pending = $this->pendingClosureDates($device);

        try {
            $exchange = $this->gateway->requestStatus($device);
        } catch (DeviceUnreachableException) {
            $device->forceFill(['status' => DeviceStatus::Offline])->save();

            return $this->report($device, new DeviceStatusReport(DeviceStatus::Offline, null, 0, true, $pending !== []), $pending, $mode);
        }

        if (! $exchange->isAnswered()) {
            return $this->report($device, new DeviceStatusReport($device->status, null, 0, true, $device->status === DeviceStatus::ZClosureRequired), $pending, $mode);
        }

        $status = $this->builders->forDevice($device)->parseStatus((string) $exchange->response);
        $resolved = $this->resolve($status, $pending);

        $device->forceFill(['status' => $resolved->status, 'last_ping_at' => now()])->save();

        return $this->report($device, $resolved, $pending, $mode);
    }

    /**
     * The state the device reported, upgraded when the application knows more: a Z closure is due when a past day is still open, and the fiscal memory
     * may be nearly full.
     *
     * @param  list<string>  $pending
     */
    private function resolve(DeviceStatusReport $status, array $pending): DeviceStatusReport
    {
        $due = $status->zClosureRequired || $pending !== [];
        $state = $status->status;

        if ($state === DeviceStatus::Online && $due) {
            $state = DeviceStatus::ZClosureRequired;
        } elseif ($state === DeviceStatus::Online && ! $status->paperOk) {
            $state = DeviceStatus::PaperOut;
        } elseif ($state === DeviceStatus::Online && $status->fiscalMemoryUsedPercent >= self::MemoryNearFullPercent) {
            $state = DeviceStatus::FiscalMemoryNearFull;
        }

        return new DeviceStatusReport($state, $status->firmwareVersion, $status->fiscalMemoryUsedPercent, $status->paperOk, $due);
    }

    /**
     * @return list<string> the business dates, before today, with receipts of the open day
     */
    private function pendingClosureDates(FiscalPrinterDevice $device): array
    {
        $today = $this->clock->today()->toDateString();

        return $this->day->openEmissions($device)
            ->map(fn ($emission): ?string => $emission->emitted_at === null ? null : $this->clock->businessDate($emission->emitted_at))
            ->filter(fn (?string $date): bool => $date !== null && $date < $today)
            ->unique()->sort()->values()->all();
    }

    /**
     * @param  list<string>  $pending
     * @return array<string, mixed>
     */
    private function report(FiscalPrinterDevice $device, DeviceStatusReport $status, array $pending, string $mode): array
    {
        return [
            'device_id' => $device->id,
            'status' => $status->status->value,
            'firmware_version' => $status->firmwareVersion,
            'fiscal_memory_used_percent' => $status->fiscalMemoryUsedPercent,
            'z_closure_required' => $status->zClosureRequired,
            'paper_ok' => $status->paperOk,
            'pending_z_closure_dates' => $pending,
            'checked_at' => now()->toIso8601String(),
            'transport' => $mode,
        ];
    }
}
