<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Services;

use Modules\FiscalPrinters\Domain\Enums\ClosureTransmissionStatus;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceExchange;
use Modules\FiscalPrinters\Infrastructure\Transport\DeviceUnreachableException;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * Hands the corrispettivi of a closure to the Agenzia delle Entrate. A Swiss closure has no tax authority channel and is `Accepted` at once. A device
 * with AdE cloud credentials sends the XML itself and the answer of the service sets the status; a hardware RT without them transmits on its own
 * after the Z closure, so the closure is recorded as handed over. With the simulated transport nothing is sent and the closure is `Transmitted`.
 */
final readonly class ClosureTransmitter
{
    public function __construct(private FiscalDeviceGateway $gateway) {}

    /**
     * Whether the device has a channel of its own to send a closure (so that a rejected one can be sent again).
     */
    public function canSend(FiscalPrinterDevice $device): bool
    {
        return $this->gateway->mode($device) === DeviceExchange::Simulated || $device->driverSetting('ade_base_url') !== null;
    }

    public function transmit(DailyCorrispettiviClosure $closure, FiscalPrinterDevice $device): DailyCorrispettiviClosure
    {
        if ($device->country_code !== 'IT') {
            return $this->mark($closure, ClosureTransmissionStatus::Accepted, null, null);
        }

        if ($this->gateway->mode($device) === DeviceExchange::Simulated) {
            return $this->mark($closure, ClosureTransmissionStatus::Transmitted, $closure->ade_transmission_id ?? 'SIM-Z-'.$closure->z_report_number, null);
        }

        if ($device->driverSetting('ade_base_url') === null) {
            return $this->mark($closure, ClosureTransmissionStatus::Transmitted, $closure->ade_transmission_id, null);
        }

        try {
            $exchange = $this->gateway->transmitClosure($device, (string) json_encode([
                'formato' => 'COR10', 'matricola_rt' => $device->matricola_rt, 'numero_chiusura' => $closure->z_report_number, 'xml' => $closure->raw_z_xml_payload,
            ], JSON_UNESCAPED_SLASHES));
        } catch (DeviceUnreachableException $e) {
            return $this->mark($closure, ClosureTransmissionStatus::Pending, $closure->ade_transmission_id, mb_substr($e->getMessage(), 0, 500));
        }

        $answer = json_decode((string) $exchange->response, true);
        $answer = is_array($answer) ? $answer : [];

        $status = match (strtolower((string) ($answer['stato'] ?? ''))) {
            'accepted', 'accettato' => ClosureTransmissionStatus::Accepted,
            'rejected', 'scartato' => ClosureTransmissionStatus::Rejected,
            default => ($answer['esito'] ?? null) === 'OK' ? ClosureTransmissionStatus::Transmitted : ClosureTransmissionStatus::Rejected,
        };

        return $this->mark(
            $closure,
            $status,
            isset($answer['id_trasmissione']) ? (string) $answer['id_trasmissione'] : $closure->ade_transmission_id,
            $status === ClosureTransmissionStatus::Rejected ? mb_substr((string) ($answer['motivo'] ?? $answer['messaggio'] ?? 'rejected'), 0, 500) : null,
        );
    }

    private function mark(DailyCorrispettiviClosure $closure, ClosureTransmissionStatus $status, ?string $transmissionId, ?string $reason): DailyCorrispettiviClosure
    {
        $closure->forceFill(['transmission_status' => $status, 'ade_transmission_id' => $transmissionId, 'rejection_reason' => $reason])->save();

        return $closure;
    }
}
