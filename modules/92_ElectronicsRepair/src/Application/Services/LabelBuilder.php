<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Services;

use Modules\ElectronicsRepair\Models\RepairTicket;

/**
 * Thermal label payloads of an intake: the ESD tray label that follows the device on the bench and the customer receipt carrying the QR
 * code of the live tracking page. The payloads are plain lines plus the QR content; the client prints them on the roll (62 mm).
 * Credentials never appear on a label.
 */
final class LabelBuilder
{
    public function __construct(private readonly CustomerNotifier $notifier) {}

    /**
     * @return array{esd_tray: array<string, mixed>, receipt: array<string, mixed>}
     */
    public function build(RepairTicket $ticket): array
    {
        $device = trim(($ticket->device_brand ?? '').' '.($ticket->device_model ?? ''));
        $label = (array) config('erepair.label');
        $url = $this->notifier->trackingUrl($ticket->tracking_token);

        return [
            'esd_tray' => [
                'width_mm' => $label['width_mm'] ?? 62,
                'height_mm' => $label['esd_tray_height_mm'] ?? 29,
                'tray' => $ticket->esd_tray_number,
                'ticket_number' => $ticket->ticket_number,
                'barcode' => $ticket->ticket_number,
                'lines' => array_values(array_filter([$device, $ticket->imei_or_serial, $ticket->damage_type->value])),
                'flags' => array_values(array_filter([
                    $ticket->liquid_damage_no_warranty ? 'LIQUID' : null,
                    $ticket->untestable_on_intake_blank_screen ? 'UNTESTED' : null,
                    $ticket->fmi_status->value === 'ON' ? 'FMI_ON' : null,
                ])),
            ],
            'receipt' => [
                'width_mm' => $label['width_mm'] ?? 62,
                'height_mm' => $label['receipt_height_mm'] ?? 100,
                'ticket_number' => $ticket->ticket_number,
                'customer_name' => $ticket->customer_name,
                'device' => $device,
                'imei_or_serial' => $ticket->imei_or_serial,
                'quoted_amount' => $ticket->quoted_amount,
                'currency' => $ticket->currency,
                'estimated_completion_at' => $ticket->estimated_completion_at?->toIso8601String(),
                'qr_url' => $url,
                'waiver_liquid' => $ticket->liquid_damage_no_warranty,
                'waiver_untested' => $ticket->untestable_on_intake_blank_screen,
                'auto_wipe' => $ticket->auto_wipe_on_pickup,
            ],
        ];
    }
}
