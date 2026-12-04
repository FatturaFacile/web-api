<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use Closure;
use Illuminate\Support\Facades\DB;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\Services\ComplianceStrategyResolver;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptDraft;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceExchange;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceUnreachableException;
use Modules\FiscalPrinters\Infrastructure\Transport\ProtocolBuilderRegistry;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

/**
 * Takes a receipt draft through the rules of the country, the device and the record: the emission is recorded as `Pending` and committed, the device is
 * called afterwards (never inside a transaction, no lock is held while it prints) and the answer is written back under the lock of the device, which
 * is what keeps the progressive numbers in sequence. A device behind the local bridge leaves the emission `Pending` until the bridge confirms it.
 */
final readonly class FiscalReceiptIssuer
{
    public function __construct(
        private ComplianceStrategyResolver $strategies,
        private ProtocolBuilderRegistry $builders,
        private FiscalDeviceGateway $gateway,
        private OpenDayLedger $day,
    ) {}

    /**
     * Validates and renders the receipt without recording or sending anything.
     *
     * @throws FiscalComplianceException
     */
    public function preview(FiscalPrinterDevice $device, ReceiptDraft $draft): PreparedReceipt
    {
        $this->assertCountryMatchesDriver($device);

        return $this->strategies->forDevice($device)->prepare($draft, $device);
    }

    /**
     * @param  Closure(FiscalPrinterDevice): void|null  $guard  extra checks, run under the lock of the device before the receipt is recorded
     * @param  array<string, mixed>  $extra  attributes of the emission (original receipt, reason)
     *
     * @throws FiscalComplianceException
     */
    public function issue(FiscalPrinterDevice $device, ReceiptDraft $draft, ?string $userId, ?Closure $guard = null, array $extra = []): FiscalReceiptEmission
    {
        $builder = $this->builders->forDevice($device);

        [$emission, $locked, $prepared] = DB::transaction(function () use ($device, $draft, $userId, $guard, $extra, $builder): array {
            $locked = FiscalPrinterDevice::query()->lockForUpdate()->findOrFail($device->id);
            $this->assertReady($locked);

            if ($guard instanceof Closure) {
                $guard($locked);
            }

            $prepared = $this->preview($locked, $draft);

            return [FiscalReceiptEmission::query()->create([
                'pos_order_id' => $prepared->posOrderId,
                'fiscal_device_id' => $locked->id,
                'document_type' => $prepared->documentType,
                'lottery_code' => $prepared->lotteryCode,
                'customer_tax_id_for_invoice' => $prepared->customerTaxId,
                'cash_amount' => $prepared->cashAmount,
                'electronic_amount' => $prepared->electronicAmount,
                'cash_rounding_delta' => $prepared->cashRoundingDelta,
                'total_amount' => $prepared->totalAmount,
                'vat_breakdown_json' => $prepared->vatBreakdown,
                'lines_json' => array_map(static fn ($line): array => [
                    'description' => $line->description, 'quantity' => $line->quantity, 'unit_price' => $line->unitPrice,
                    'tax_rate' => bcadd($line->taxRate, '0', 2), 'vat_nature' => $line->vatNature,
                ], $prepared->lines),
                'raw_request_payload' => $builder->buildReceipt($prepared, $locked),
                'transmission_status' => EmissionTransmissionStatus::Pending,
                'issued_by_user_id' => $userId,
                ...$extra,
            ]), $locked, $prepared];
        });

        return $this->send($emission, $locked, $prepared);
    }

    /**
     * The local bridge reports what the printer did with the payload of a `Pending` emission.
     *
     * @throws FiscalComplianceException
     */
    public function confirm(FiscalReceiptEmission $emission, string $rawResponse): FiscalReceiptEmission
    {
        if ($emission->transmission_status !== EmissionTransmissionStatus::Pending) {
            throw FiscalComplianceException::invalid('emission', 'emission_not_pending');
        }

        $device = FiscalPrinterDevice::query()->findOrFail($emission->fiscal_device_id);

        return $this->apply($emission, $device, DeviceExchange::Bridge, $rawResponse);
    }

    private function send(FiscalReceiptEmission $emission, FiscalPrinterDevice $device, PreparedReceipt $prepared): FiscalReceiptEmission
    {
        try {
            $exchange = $this->gateway->sendReceipt($device, $prepared);
        } catch (DeviceUnreachableException $e) {
            DB::transaction(function () use ($emission, $device, $e): void {
                $emission->forceFill(['transmission_status' => EmissionTransmissionStatus::Failed, 'raw_device_response' => mb_substr($e->getMessage(), 0, 2000)])->save();
                $device->forceFill(['status' => DeviceStatus::Offline])->save();
            });

            throw FiscalComplianceException::invalid('fiscal_device_id', 'device_unreachable', ['message' => $e->getMessage()]);
        }

        if (! $exchange->isAnswered()) {
            return $emission;
        }

        return $this->apply($emission, $device, $exchange->mode, (string) $exchange->response);
    }

    private function apply(FiscalReceiptEmission $emission, FiscalPrinterDevice $device, string $mode, string $response): FiscalReceiptEmission
    {
        $builder = $this->builders->forDevice($device);
        $result = $builder->parseReceiptResponse($response);

        return DB::transaction(function () use ($emission, $device, $mode, $response, $result): FiscalReceiptEmission {
            $locked = FiscalPrinterDevice::query()->lockForUpdate()->findOrFail($device->id);

            if (! $result->accepted) {
                $emission->forceFill(['transmission_status' => EmissionTransmissionStatus::Failed, 'raw_device_response' => $response])->save();
                $locked->forceFill(['status' => DeviceStatus::Error])->save();

                throw FiscalComplianceException::invalid('fiscal_device_id', 'device_rejected', ['message' => (string) $result->message]);
            }

            $numbered = $mode === DeviceExchange::Simulated || $result->progressiveNumber === null || $result->zClosureNumber === null;

            $emission->forceFill([
                'z_closure_number' => $numbered ? $this->day->openZNumber($locked) : $result->zClosureNumber,
                'receipt_progressive_number' => $numbered ? $this->day->nextProgressive($locked) : $result->progressiveNumber,
                'transmission_status' => $mode === DeviceExchange::Simulated ? EmissionTransmissionStatus::Simulated : EmissionTransmissionStatus::Sent,
                'raw_device_response' => $response,
                'emitted_at' => now(),
            ])->save();

            $locked->forceFill(['status' => DeviceStatus::Online, 'last_ping_at' => now()])->save();

            return $emission->refresh();
        });
    }

    /**
     * @throws FiscalComplianceException
     */
    private function assertReady(FiscalPrinterDevice $device): void
    {
        if (in_array($device->status, [DeviceStatus::ZClosureRequired, DeviceStatus::PaperOut, DeviceStatus::Error], true)) {
            throw FiscalComplianceException::invalid('fiscal_device_id', 'device_not_ready', ['status' => $device->status->value]);
        }
    }

    /**
     * @throws FiscalComplianceException
     */
    private function assertCountryMatchesDriver(FiscalPrinterDevice $device): void
    {
        if (! $device->driver_protocol->supportsCountry($device->country_code)) {
            throw FiscalComplianceException::invalid('driver_protocol', 'driver_country_mismatch', ['driver' => $device->driver_protocol->value, 'country' => $device->country_code]);
        }
    }
}
