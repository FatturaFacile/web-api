<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use Barryvdh\DomPDF\Facade\Pdf;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Picking\Support\Code128;

/**
 * The pallet label of a load unit: a GS1-128 barcode of the SSCC (application identifier 00) with the LPN, the container
 * type, the location and the weights, as a ZPL program, as the printable HTML and as a PDF.
 */
final class LoadUnitLabelRenderer
{
    public function __construct(private readonly LoadUnitMetrics $metrics) {}

    /**
     * Label data shared by the three formats.
     *
     * @return array{sscc: string, lpn: string, container_type: string, bin: string, gross_weight_kg: string, net_weight_kg: string, items: list<string>, seal: string}
     */
    public function payload(WmsLoadUnit $unit): array
    {
        $unit->loadMissing(['bin:id,code', 'items.item:id,sku', 'items.lot:id,lot_number']);
        $rollup = $this->metrics->rollup($unit);

        return [
            'sscc' => (string) $unit->sscc,
            'lpn' => $unit->lpn,
            'container_type' => $unit->container_type,
            'bin' => (string) ($unit->bin->code ?? '-'),
            'gross_weight_kg' => $rollup['gross_weight_kg'],
            'net_weight_kg' => $rollup['net_weight_kg'],
            'items' => $unit->items->take(6)->map(static fn ($line): string => (string) $line->item?->sku.' x '.rtrim(rtrim((string) $line->quantity, '0'), '.').($line->lot !== null ? ' ('.$line->lot->lot_number.')' : ''))->all(),
            'seal' => (string) ($unit->seal_number ?? ''),
        ];
    }

    public function zpl(WmsLoadUnit $unit): string
    {
        $label = $this->payload($unit);
        $text = static fn (string $value): string => str_replace(['^', '~', "\n"], ' ', $value);
        $lines = [
            '^XA',
            '^CI28',
            '^PW812',
            '^LL1218',
            '^FO40,30^A0N,60,60^FD'.$text($label['lpn']).'^FS',
            '^FO40,110^A0N,36,36^FD'.$text(__('wms_enterprise.label.container').': '.$label['container_type']).'^FS',
            '^FO40,160^A0N,36,36^FD'.$text(__('wms_enterprise.label.location').': '.$label['bin']).'^FS',
            '^FO40,210^A0N,36,36^FD'.$text(__('wms_enterprise.label.gross_weight').': '.$label['gross_weight_kg'].' kg').'^FS',
        ];
        $y = 270;

        foreach ($label['items'] as $line) {
            $lines[] = '^FO40,'.$y.'^A0N,30,30^FD'.$text($line).'^FS';
            $y += 40;
        }

        if ($label['seal'] !== '') {
            $lines[] = '^FO40,'.$y.'^A0N,30,30^FD'.$text(__('wms_enterprise.label.seal').': '.$label['seal']).'^FS';
        }

        return implode("\n", [
            ...$lines,
            '^FO40,720^GB730,3,3^FS',
            '^BY3,3,220',
            '^FO70,760^BCN,220,N,N,N,N^FD>;>800'.$label['sscc'].'^FS',
            '^FO70,1000^A0N,40,40^FD(00) '.$label['sscc'].'^FS',
            '^XZ',
        ]);
    }

    public function html(WmsLoadUnit $unit): string
    {
        $label = $this->payload($unit);
        $barcode = 'data:image/svg+xml;base64,'.base64_encode(Code128::svg('00'.$label['sscc'], 2, 110));
        $e = static fn (string $value): string => htmlspecialchars($value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');

        return '<html><head><meta charset="utf-8"><style>@page{margin:6mm}body{font-family:Helvetica,Arial,sans-serif;font-size:11px}h1{font-size:24px;margin:6px 0}hr{border:0;border-top:2px solid #000}</style></head><body>'
            .'<h1>'.$e($label['lpn']).'</h1>'
            .'<div>'.$e(__('wms_enterprise.label.container')).': '.$e($label['container_type']).'</div>'
            .'<div>'.$e(__('wms_enterprise.label.location')).': '.$e($label['bin']).'</div>'
            .'<div>'.$e(__('wms_enterprise.label.gross_weight')).': '.$e($label['gross_weight_kg']).' kg</div>'
            .'<div>'.nl2br($e(implode("\n", $label['items']))).'</div>'
            .($label['seal'] !== '' ? '<div>'.$e(__('wms_enterprise.label.seal')).': '.$e($label['seal']).'</div>' : '')
            .'<hr><img src="'.$barcode.'" style="width:100%;height:70px" alt="SSCC"><div style="text-align:center;font-size:14px">(00) '.$e($label['sscc']).'</div>'
            .'</body></html>';
    }

    public function pdf(WmsLoadUnit $unit): string
    {
        return Pdf::loadHTML($this->html($unit))->setPaper([0, 0, 283.46, 425.2])->output();
    }
}
