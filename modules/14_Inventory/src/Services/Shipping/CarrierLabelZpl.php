<?php

declare(strict_types=1);

namespace Modules\Inventory\Services\Shipping;

use Modules\Inventory\Models\Shipment;

/**
 * A 4x6 inch ZPL II shipping label for carriers that return parcel numbers but no printable label: recipient block,
 * the tracking number as Code 128 barcode and the shipment number. Every value is stripped of the ZPL control characters.
 */
final class CarrierLabelZpl
{
    public function render(Shipment $shipment, string $carrierName, string $trackingNumber): string
    {
        /** @var array<string, mixed> $recipient */
        $recipient = (array) $shipment->recipient;
        $address = implode('\\&', array_filter([
            $this->text((string) ($recipient['address'] ?? '')),
            $this->text(trim((string) ($recipient['postal_code'] ?? '').' '.(string) ($recipient['city'] ?? ''))),
            $this->text(strtoupper((string) ($recipient['country'] ?? ''))),
        ], static fn (string $line): bool => $line !== ''));
        $parcels = max(1, (int) $shipment->packages_count);

        return implode("\n", [
            '^XA',
            '^CI28',
            '^PW812',
            '^LL1218',
            '^FO40,30^A0N,34,34^FD'.$this->text($carrierName).'^FS',
            '^FO40,90^A0N,48,48^FD'.$this->text((string) ($recipient['name'] ?? '')).'^FS',
            '^FO40,160^A0N,36,36^FB720,4,0,L,0^FD'.$address.'^FS',
            '^FO40,380^BY3^BCN,200,Y,N,N^FD'.$this->text($trackingNumber).'^FS',
            '^FO40,650^A0N,30,30^FD'.$this->text($shipment->shipment_number).'  '.$parcels.' pcs^FS',
            '^XZ',
        ]);
    }

    private function text(string $value): string
    {
        return trim(str_replace(['^', '~', "\r", "\n"], ' ', $value));
    }
}
