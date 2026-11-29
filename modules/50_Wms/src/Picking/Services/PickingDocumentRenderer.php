<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use Barryvdh\DomPDF\Facade\Pdf;
use Modules\Wms\Picking\Support\Code128;

/**
 * The printable documents of picking and packing, from prepared data: the serpentine pick list, the packing list and
 * the carrier shipping label as raw ZPL (thermal printers) or a 100 x 150 mm PDF. Texts come from the backend
 * dictionaries (`wms_picking.print.*`) in the language of the request.
 */
final class PickingDocumentRenderer
{
    /**
     * @param  array<string, mixed>  $data  PickingWaveService::pickList()
     */
    public function pickListHtml(array $data): string
    {
        $rows = '';

        foreach ($data['tasks'] as $task) {
            $rows .= '<h2>'.$this->e(__('wms_picking.print.task')).' '.$task['handoff_sequence'].' &middot; '.$this->e(__('wms_picking.print.distance')).': '.$this->e((string) $task['estimated_walk_distance_meters']).' m</h2>';
            $rows .= '<table><thead><tr>'.$this->cells(['#', __('wms_picking.print.location'), __('wms_picking.print.item'), __('wms_picking.print.lot'), __('wms_picking.print.quantity'), __('wms_picking.print.destination')], 'th').'</tr></thead><tbody>';

            foreach ($task['lines'] as $line) {
                $destination = $line['slot_code'] ?? implode(', ', array_map(static fn (mixed $order): string => is_array($order) ? $order['order_number'].' ×'.$order['quantity'] : (string) $order, (array) $line['orders']));
                $rows .= '<tr>'.$this->cells([
                    (string) $line['route_sequence'],
                    trim(($line['zone_code'] ?? '').' '.($line['bin_code'] ?? '').' ('.($line['aisle'] ?? '-').'-'.($line['bay'] ?? '-').'-'.($line['level'] ?? '-').')'),
                    trim(($line['sku'] ?? '').' '.($line['name'] ?? '')),
                    (string) ($line['lot_number'] ?? ''),
                    (string) $line['quantity'],
                    (string) $destination,
                ], 'td').'</tr>';
            }

            $rows .= '</tbody></table>';
        }

        return $this->page(
            __('wms_picking.print.pick_list').' '.$data['wave_number'],
            '<p>'.$this->e(__('wms_picking.print.strategy')).': '.$this->e(__('wms_picking.strategy.'.$data['strategy'])).' &middot; '.$this->e(__('wms_picking.print.distance')).': '.$this->e((string) $data['estimated_walk_distance_meters']).' m &middot; '.$this->e(__('wms_picking.print.saved')).': '.$this->e((string) $data['distance_saved_percent']).' %</p>'.$rows,
        );
    }

    /**
     * @param  array<string, mixed>  $data  PackingWorkbenchService::packingListData()
     */
    public function packingListHtml(array $data): string
    {
        $rows = '';

        foreach ($data['parcels'] as $parcel) {
            foreach ($parcel['items'] as $index => $item) {
                $rows .= '<tr>'.$this->cells([
                    $index === 0 ? $parcel['parcel_number'].' / '.$data['parcel_count'] : '',
                    $index === 0 ? (string) ($parcel['sscc_code'] ?? '') : '',
                    trim(($item['sku'] ?? '').' '.($item['description'] ?? '')),
                    (string) ($item['lot_number'] ?? ''),
                    (string) $item['quantity'],
                    $index === 0 ? (string) $parcel['weight_kg'] : '',
                ], 'td').'</tr>';
            }
        }

        return $this->page(
            __('wms_picking.print.packing_list').' '.$data['order_number'],
            '<p>'.$this->e(__('wms_picking.print.customer')).': <strong>'.$this->e((string) $data['customer']).'</strong><br>'.nl2br($this->e(implode("\n", (array) $data['address_lines']))).'</p>'
            .'<p>'.$this->e(__('wms_picking.print.delivery_note')).': '.$this->e((string) ($data['delivery_note_number'] ?? '-')).' &middot; '.$this->e(__('wms_picking.print.total_weight')).': '.$this->e((string) $data['total_weight_kg']).' kg</p>'
            .'<table><thead><tr>'.$this->cells([__('wms_picking.print.parcel'), 'SSCC', __('wms_picking.print.item'), __('wms_picking.print.lot'), __('wms_picking.print.quantity'), __('wms_picking.print.weight')], 'th').'</tr></thead><tbody>'.$rows.'</tbody></table>',
        );
    }

    /**
     * @param  array<string, mixed>  $label
     */
    public function labelZpl(array $label): string
    {
        $text = fn (string $value): string => str_replace(['^', '~', "\n"], [' ', ' ', ' '], $value);
        $address = implode('\\&', array_map($text, array_slice((array) $label['address_lines'], 0, 5)));
        $sscc = (string) $label['sscc'];

        return implode("\n", [
            '^XA',
            '^CI28',
            '^PW812',
            '^LL1218',
            '^FO40,30^A0N,30,30^FD'.$text((string) $label['sender']).'^FS',
            '^FO40,100^A0N,48,48^FD'.$text((string) $label['recipient']).'^FS',
            '^FO40,170^A0N,34,34^FB730,5,6,L,0^FD'.$address.'^FS',
            '^FO40,400^GB730,3,3^FS',
            '^FO40,430^A0N,38,38^FD'.$text(__('wms_picking.print.order').' '.$label['order_number']).'^FS',
            '^FO40,480^A0N,32,32^FD'.$text(__('wms_picking.print.wave').' '.($label['wave_number'] ?? '-')).'^FS',
            '^FO40,540^A0N,80,80^FD'.$text(__('wms_picking.print.parcel').' '.$label['parcel_number'].' / '.$label['parcel_count']).'^FS',
            '^FO40,650^A0N,40,40^FD'.$text(__('wms_picking.print.weight').' '.$label['weight_kg'].' kg').'^FS',
            '^FO40,720^GB730,3,3^FS',
            '^BY3,3,220',
            '^FO70,760^BCN,220,N,N,N,N^FD>;>800'.$sscc.'^FS',
            '^FO70,1000^A0N,40,40^FD(00) '.$sscc.'^FS',
            isset($label['tracking']) ? '^FO70,1060^A0N,34,34^FD'.$text(__('wms_picking.print.tracking').': '.$label['tracking']).'^FS' : '',
            '^XZ',
        ]);
    }

    /**
     * @param  array<string, mixed>  $label
     */
    public function labelHtml(array $label): string
    {
        $barcode = 'data:image/svg+xml;base64,'.base64_encode(Code128::svg('00'.$label['sscc'], 2, 110));

        return '<html><head><meta charset="utf-8"><style>@page{margin:6mm}body{font-family:Helvetica,Arial,sans-serif;font-size:11px}h1{font-size:20px;margin:6px 0}.big{font-size:26px;font-weight:bold}hr{border:0;border-top:2px solid #000}</style></head><body>'
            .'<div>'.$this->e((string) $label['sender']).'</div><h1>'.$this->e((string) $label['recipient']).'</h1><div>'.nl2br($this->e(implode("\n", (array) $label['address_lines']))).'</div><hr>'
            .'<div>'.$this->e(__('wms_picking.print.order')).' '.$this->e((string) $label['order_number']).' &middot; '.$this->e(__('wms_picking.print.wave')).' '.$this->e((string) ($label['wave_number'] ?? '-')).'</div>'
            .'<div class="big">'.$this->e(__('wms_picking.print.parcel')).' '.$label['parcel_number'].' / '.$label['parcel_count'].'</div>'
            .'<div>'.$this->e(__('wms_picking.print.weight')).' '.$this->e((string) $label['weight_kg']).' kg</div><hr>'
            .'<img src="'.$barcode.'" style="width:100%;height:70px" alt="SSCC"><div style="text-align:center;font-size:14px">(00) '.$this->e((string) $label['sscc']).'</div>'
            .(isset($label['tracking']) ? '<div>'.$this->e(__('wms_picking.print.tracking')).': '.$this->e((string) $label['tracking']).'</div>' : '')
            .'</body></html>';
    }

    public function pdf(string $html, bool $label = false): string
    {
        $pdf = Pdf::loadHTML($html);

        return $pdf->setPaper($label ? [0, 0, 283.46, 425.2] : 'a4')->output();
    }

    /**
     * @param  list<string>  $values
     */
    private function cells(array $values, string $tag): string
    {
        return implode('', array_map(fn (string $value): string => '<'.$tag.'>'.$this->e($value).'</'.$tag.'>', $values));
    }

    private function page(string $title, string $body): string
    {
        return '<html><head><meta charset="utf-8"><style>body{font-family:Helvetica,Arial,sans-serif;font-size:11px}table{width:100%;border-collapse:collapse;margin-bottom:12px}th,td{border:1px solid #444;padding:4px;text-align:left}th{background:#eee}h1{font-size:18px}h2{font-size:14px}</style></head><body><h1>'.$this->e($title).'</h1>'.$body.'</body></html>';
    }

    private function e(string $value): string
    {
        return htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
    }
}
