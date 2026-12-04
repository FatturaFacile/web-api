<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use App\Services\Tenancy\TenantClock;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceStatusReport;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceExchange;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceUnreachableException;
use Modules\FiscalPrinters\Infrastructure\Transport\NetworkDeviceConnection;
use Modules\FiscalPrinters\Infrastructure\Transport\ProtocolBuilderRegistry;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The one door to a fiscal device. It picks how the device is reached: `simulated` (an answer written by the protocol builder from what the
 * application knows, nothing is sent), `network` (HTTP or socket) or `bridge` (a serial or USB device, driven by the local bridge: the payload is
 * returned and the answer comes back later).
 */
final readonly class FiscalDeviceGateway
{
    public function __construct(
        private ProtocolBuilderRegistry $builders,
        private NetworkDeviceConnection $network,
        private OpenDayLedger $day,
        private ZClosureCalculator $calculator,
        private TenantClock $clock,
    ) {}

    public function mode(FiscalPrinterDevice $device): string
    {
        if ((string) config('fiscal_printers.transport') !== 'network') {
            return DeviceExchange::Simulated;
        }

        return $this->isLocalPort((string) $device->ip_address_or_serial_port) && ! $device->driver_protocol->isCloud() ? DeviceExchange::Bridge : DeviceExchange::Network;
    }

    /**
     * A serial or USB address (`COM3`, `/dev/ttyUSB0`, `usb:...`) cannot be reached from the server.
     */
    public function isLocalPort(string $address): bool
    {
        return preg_match('#^(COM\d+|/dev/|usb:|serial:|lpt\d*)#i', trim($address)) === 1;
    }

    /**
     * @throws DeviceUnreachableException
     */
    public function sendReceipt(FiscalPrinterDevice $device, PreparedReceipt $receipt): DeviceExchange
    {
        $builder = $this->builders->forDevice($device);
        $payload = $builder->buildReceipt($receipt, $device);
        $mode = $this->mode($device);

        return match ($mode) {
            DeviceExchange::Simulated => new DeviceExchange($mode, $payload, $builder->simulateReceiptResponse($this->day->openZNumber($device), $this->day->nextProgressive($device))),
            DeviceExchange::Bridge => new DeviceExchange($mode, $payload, null),
            default => $this->timed($mode, $payload, fn (): string => $this->network->exchange($device, NetworkDeviceConnection::OperationReceipt, $payload)),
        };
    }

    /**
     * Asks a device that closes the day itself for its Z report. Where the device does not report one, or is behind the bridge, the answer is null and
     * the totals come from the receipts of the application.
     *
     * @throws DeviceUnreachableException
     */
    public function requestZClosure(FiscalPrinterDevice $device, string $date): DeviceExchange
    {
        $builder = $this->builders->forDevice($device);
        $payload = $builder->buildZClosure($device, $date);
        $mode = $this->mode($device);

        if ($mode === DeviceExchange::Bridge) {
            return new DeviceExchange($mode, $payload, null);
        }

        if ($mode === DeviceExchange::Simulated) {
            $totals = $this->calculator->totals($this->day->openEmissions($device), $this->day->openZNumber($device));

            return new DeviceExchange($mode, $payload, $builder->simulateZResponse($totals));
        }

        return $this->timed($mode, $payload, fn (): string => $this->network->exchange($device, NetworkDeviceConnection::OperationClosure, $payload));
    }

    /**
     * @throws DeviceUnreachableException
     */
    public function requestStatus(FiscalPrinterDevice $device): DeviceExchange
    {
        $builder = $this->builders->forDevice($device);
        $payload = $builder->buildStatusRequest($device);
        $mode = $this->mode($device);

        if ($mode === DeviceExchange::Bridge) {
            return new DeviceExchange($mode, $payload, null);
        }

        if ($mode === DeviceExchange::Simulated) {
            return new DeviceExchange($mode, $payload, $builder->simulateStatusResponse($this->simulatedStatus($device)));
        }

        return $this->timed($mode, $payload, fn (): string => $this->network->exchange($device, NetworkDeviceConnection::OperationStatus, $payload));
    }

    /**
     * Sends the closure of a day to the Agenzia delle Entrate through the cloud channel of the device.
     *
     * @throws DeviceUnreachableException
     */
    public function transmitClosure(FiscalPrinterDevice $device, string $payload): DeviceExchange
    {
        return $this->timed(DeviceExchange::Network, $payload, fn (): string => $this->network->exchange($device, NetworkDeviceConnection::OperationTransmit, $payload));
    }

    /**
     * @return array{reachable: bool, latency_ms: int|null, transport: string, message: string}
     */
    public function ping(FiscalPrinterDevice $device): array
    {
        $mode = $this->mode($device);

        if ($mode !== DeviceExchange::Network) {
            return ['reachable' => true, 'latency_ms' => null, 'transport' => $mode, 'message' => $mode];
        }

        $started = hrtime(true);

        try {
            $this->network->probe($device);
        } catch (DeviceUnreachableException $e) {
            return ['reachable' => false, 'latency_ms' => null, 'transport' => $mode, 'message' => $e->getMessage()];
        }

        return ['reachable' => true, 'latency_ms' => (int) ((hrtime(true) - $started) / 1_000_000), 'transport' => $mode, 'message' => 'ok'];
    }

    /**
     * A simulated device is healthy; it asks for the Z closure once a receipt of a previous day is still open.
     */
    private function simulatedStatus(FiscalPrinterDevice $device): DeviceStatusReport
    {
        $today = $this->clock->today()->toDateString();
        $stale = $this->day->openEmissions($device)->contains(fn ($emission): bool => $emission->emitted_at !== null && $this->clock->businessDate($emission->emitted_at) < $today);

        return new DeviceStatusReport($stale ? DeviceStatus::ZClosureRequired : DeviceStatus::Online, 'SIM-1.0', 3, true, $stale);
    }

    /**
     * @param  callable(): string  $call
     */
    private function timed(string $mode, string $payload, callable $call): DeviceExchange
    {
        $started = hrtime(true);
        $response = $call();

        return new DeviceExchange($mode, $payload, $response, (int) ((hrtime(true) - $started) / 1_000_000));
    }
}
