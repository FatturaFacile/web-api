<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use Barryvdh\DomPDF\Facade\Pdf;
use Modules\Wms\Enterprise\Models\WmsCarrierManifest;
use Modules\Wms\Enterprise\Models\WmsShipment;
use Modules\Wms\Picking\Support\Code128;

/**
 * Printable dispatch documents: the carrier shipping label (ZPL or HTML/PDF) and the end-of-day carrier manifest (bordero).
 */
final class DispatchDocumentRenderer
{
    public function labelZpl(WmsShipment $shipment): string
    {
        $shipment->loadMissing('service.carrier');
        $text = static fn (string $value): string => str_replace(['^', '~', "\n"], ' ', $value);
        $recipient = (array) $shipment->recipient;
        $address = implode('\\&', array_map($text, array_filter([(string) ($recipient['address'] ?? ''), trim((string) ($recipient['postal_code'] ?? '').' '.(string) ($recipient['city'] ?? '')), (string) $shipment->destination_country])));

        return implode("\n", [
            '^XA',
            '^CI28',
            '^PW812',
            '^LL1218',
            '^FO40,30^A0N,34,34^FD'.$text((string) $shipment->service?->carrier?->name.' - '.(string) $shipment->service?->name).'^FS',
            '^FO40,100^A0N,52,52^FD'.$text((string) ($recipient['name'] ?? '')).'^FS',
            '^FO40,170^A0N,36,36^FB730,4,6,L,0^FD'.$address.'^FS',
            '^FO40,400^GB730,3,3^FS',
            '^FO40,430^A0N,40,40^FD'.$text($shipment->shipment_number).'^FS',
            '^FO40,490^A0N,60,60^FD'.$text((string) $shipment->parcels_count.' + '.(string) $shipment->pallets_count.' / '.(string) $shipment->chargeable_weight_kg.' kg').'^FS',
            '^FO40,720^GB730,3,3^FS',
            '^BY3,3,220',
            '^FO70,760^BCN,220,N,N,N,N^FD'.$text((string) $shipment->tracking_number).'^FS',
            '^FO70,1000^A0N,40,40^FD'.$text((string) $shipment->tracking_number).'^FS',
            '^XZ',
        ]);
    }

    public function labelHtml(WmsShipment $shipment): string
    {
        $shipment->loadMissing('service.carrier');
        $recipient = (array) $shipment->recipient;
        $barcode = 'data:image/svg+xml;base64,'.base64_encode(Code128::svg(preg_replace('/\D/', '', (string) $shipment->tracking_number) ?: '0', 2, 110));

        return '<html><head><meta charset="utf-8"><style>@page{margin:6mm}body{font-family:Helvetica,Arial,sans-serif;font-size:11px}h1{font-size:20px;margin:6px 0}hr{border:0;border-top:2px solid #000}</style></head><body>'
            .'<div>'.$this->e((string) $shipment->service?->carrier?->name.' - '.(string) $shipment->service?->name).'</div>'
            .'<h1>'.$this->e((string) ($recipient['name'] ?? '')).'</h1>'
            .'<div>'.nl2br($this->e(implode("\n", array_filter([(string) ($recipient['address'] ?? ''), trim((string) ($recipient['postal_code'] ?? '').' '.(string) ($recipient['city'] ?? '')), (string) $shipment->destination_country])))).'</div><hr>'
            .'<div>'.$this->e($shipment->shipment_number).' &middot; '.$this->e(__('wms_enterprise.dispatch.parcels')).': '.$shipment->parcels_count.' &middot; '.$this->e(__('wms_enterprise.dispatch.pallets')).': '.$shipment->pallets_count.'</div>'
            .'<div>'.$this->e(__('wms_enterprise.dispatch.chargeable_weight')).': '.$this->e((string) $shipment->chargeable_weight_kg).' kg</div><hr>'
            .'<img src="'.$barcode.'" style="width:100%;height:70px" alt="tracking"><div style="text-align:center;font-size:14px">'.$this->e((string) $shipment->tracking_number).'</div>'
            .'</body></html>';
    }

    public function manifestHtml(WmsCarrierManifest $manifest): string
    {
        $manifest->loadMissing(['carrier', 'shipments.packages.loadUnit']);
        $rows = '';

        foreach ($manifest->shipments as $shipment) {
            $recipient = (array) $shipment->recipient;
            $sscc = $shipment->packages->map(static fn ($package): string => (string) $package->loadUnit?->sscc)->filter()->implode(', ');
            $rows .= '<tr><td>'.$this->e($shipment->shipment_number).'</td><td>'.$this->e((string) $shipment->tracking_number).'</td><td>'.$this->e((string) ($recipient['name'] ?? '')).'</td><td>'.$this->e((string) $shipment->destination_country).'</td><td>'.($shipment->parcels_count + $shipment->pallets_count).'</td><td>'.$this->e((string) $shipment->gross_weight_kg).'</td><td>'.$this->e($sscc).'</td></tr>';
        }

        $head = implode('', array_map(fn (string $key): string => '<th>'.$this->e(__('wms_enterprise.dispatch.'.$key)).'</th>', ['shipment', 'tracking', 'recipient', 'country', 'parcels', 'weight', 'sscc']));

        return '<html><head><meta charset="utf-8"><style>body{font-family:Helvetica,Arial,sans-serif;font-size:11px}table{width:100%;border-collapse:collapse;margin-bottom:12px}th,td{border:1px solid #444;padding:4px;text-align:left}th{background:#eee}h1{font-size:18px}</style></head><body>'
            .'<h1>'.$this->e(__('wms_enterprise.dispatch.manifest_title')).' '.$this->e($manifest->manifest_number).'</h1>'
            .'<div>'.$this->e((string) $manifest->carrier?->name).' &middot; '.$this->e($manifest->manifest_date->toDateString()).'</div><br>'
            .'<table><thead><tr>'.$head.'</tr></thead><tbody>'.$rows.'</tbody></table>'
            .'<div>'.$this->e(__('wms_enterprise.dispatch.totals')).': '.$manifest->shipments_count.' / '.$manifest->parcels_count.' / '.$this->e((string) $manifest->total_weight_kg).' kg</div>'
            .'</body></html>';
    }

    public function pdf(string $html, bool $label = false): string
    {
        return Pdf::loadHTML($html)->setPaper($label ? [0, 0, 283.46, 425.2] : 'a4')->output();
    }

    private function e(string $value): string
    {
        return htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
    }
}
