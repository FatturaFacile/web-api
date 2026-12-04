<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Contracts\PdfGenerator;
use App\Models\Tenant;
use Illuminate\Support\Collection;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Models\AsnLogisticUnit;
use Modules\SupplierPortal\Support\Gs1128Barcode;

/**
 * The printable documents of a shipping notice: the packing list (what is on which pallet or box) and the sheet of GS1-128
 * SSCC labels of its logistic units. Both are rendered in the language of the request.
 */
final readonly class AsnDocumentService
{
    public function __construct(private PdfGenerator $pdf) {}

    /**
     * The packing list: header of the notice, the lines, and for every logistic unit its SSCC with the packed lines.
     */
    public function packingList(Asn $asn): string
    {
        $asn->loadMissing(['lines', 'logisticUnits.unitLines', 'purchaseOrder', 'supplier']);
        $lines = $asn->lines->keyBy('id');

        $units = $asn->logisticUnits->sortBy('sscc')->values()->map(fn (AsnLogisticUnit $unit): array => [
            'sscc' => Gs1128Barcode::humanReadable($unit->sscc),
            'type' => $unit->unit_type,
            'weight' => $unit->gross_weight_kg,
            'lines' => $unit->unitLines->map(fn ($packed): array => [
                'line' => $lines->get($packed->asn_line_id)?->line_number,
                'sku' => $lines->get($packed->asn_line_id)?->item_sku,
                'description' => $lines->get($packed->asn_line_id)?->description,
                'uom' => $lines->get($packed->asn_line_id)?->uom,
                'quantity' => $packed->quantity,
            ])->all(),
        ])->all();

        return $this->pdf->render('order-collaboration::asn-packing-list', [
            'asn' => $asn,
            'buyer' => $this->buyer($asn),
            'supplierName' => $asn->supplier?->company_name,
            'orderNumber' => $asn->purchaseOrder?->po_number,
            'lines' => $asn->lines->sortBy('line_number')->values(),
            'units' => $units,
        ]);
    }

    /**
     * One GS1-128 label per logistic unit (or only the chosen SSCC codes), with the shipment data a receiving dock needs.
     *
     * @param  list<string>|null  $only  SSCC codes to print; null prints every unit of the notice
     */
    public function ssccLabels(Asn $asn, ?array $only = null): string
    {
        $asn->loadMissing(['logisticUnits.unitLines', 'lines', 'purchaseOrder', 'supplier']);
        $lines = $asn->lines->keyBy('id');

        /** @var Collection<int, AsnLogisticUnit> $units */
        $units = $asn->logisticUnits->sortBy('sscc')
            ->when($only !== null, static fn (Collection $units): Collection => $units->whereIn('sscc', $only))
            ->values();

        $labels = $units->map(fn (AsnLogisticUnit $unit): array => [
            'sscc' => $unit->sscc,
            'readable' => Gs1128Barcode::humanReadable($unit->sscc),
            'barcode' => Gs1128Barcode::dataUri($unit->sscc),
            'type' => $unit->unit_type,
            'weight' => $unit->gross_weight_kg,
            'contents' => $unit->unitLines->map(fn ($packed): string => trim((string) data_get($lines->get($packed->asn_line_id), 'item_sku', '').' x '.rtrim(rtrim((string) $packed->quantity, '0'), '.')))->all(),
        ])->all();

        return $this->pdf->render('order-collaboration::asn-sscc-labels', [
            'asn' => $asn,
            'buyer' => $this->buyer($asn),
            'supplierName' => $asn->supplier?->company_name,
            'orderNumber' => $asn->purchaseOrder?->po_number,
            'labels' => $labels,
        ]);
    }

    public function packingListFileName(Asn $asn): string
    {
        return 'packing-list-'.$this->slug($asn).'.pdf';
    }

    public function labelsFileName(Asn $asn): string
    {
        return 'sscc-labels-'.$this->slug($asn).'.pdf';
    }

    private function slug(Asn $asn): string
    {
        return (string) preg_replace('/[^A-Za-z0-9_-]+/', '-', $asn->asn_number);
    }

    private function buyer(Asn $asn): string
    {
        return (string) (Tenant::query()->whereKey($asn->tenant_id)->value('name') ?? '');
    }
}
