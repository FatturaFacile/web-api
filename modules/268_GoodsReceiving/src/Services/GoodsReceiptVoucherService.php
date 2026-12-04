<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Barryvdh\DomPDF\Facade\Pdf;
use Illuminate\Support\Facades\DB;
use Modules\GoodsReceiving\Enums\ReceiptStatus;
use Modules\GoodsReceiving\Exceptions\GoodsReceivingException;
use Modules\GoodsReceiving\Models\GoodsReceiptLine;
use Modules\Inventory\Models\Warehouse;

/**
 * The internal goods receipt voucher (buono di entrata merci interno): receipt data, supplier DDT, carrier, package condition, line quantities with the
 * lot / serial / expiry breakdown, storage locations and quarantine flags — as a structured payload and as a PDF.
 */
final readonly class GoodsReceiptVoucherService
{
    public function __construct(private GoodsReceiptService $receipts) {}

    /**
     * @return array<string, mixed>
     *
     * @throws GoodsReceivingException when the receipt is not posted
     */
    public function payload(string $receiptId): array
    {
        $receipt = $this->receipts->find($receiptId);

        if (! in_array($receipt->status, [ReceiptStatus::Posted, ReceiptStatus::InQualityInspection], true)) {
            throw GoodsReceivingException::because('receipt_not_posted', ['status' => $receipt->status->value], 409);
        }

        $warehouse = $receipt->warehouse_id !== null ? Warehouse::query()->whereKey($receipt->warehouse_id)->first(['id', 'code', 'name']) : null;
        $supplier = DB::table('suppliers')->where('id', $receipt->supplier_id)->first(['id', 'supplier_code', 'company_name']);
        $locationIds = $receipt->lines->flatMap(static fn (GoodsReceiptLine $line) => [$line->destination_location_id, ...$line->tracking->pluck('storage_location_id')->all()])->filter()->unique()->all();
        $codes = $locationIds === [] ? [] : DB::table('warehouse_bins')->whereIn('id', $locationIds)->pluck('code', 'id')->all();
        $descriptions = DB::table('purchase_order_lines')->whereIn('id', $receipt->lines->pluck('purchase_order_line_id')->all())->pluck('description', 'id')->all();
        $items = DB::table('stock_items')->whereIn('id', $receipt->lines->pluck('item_id')->filter()->unique()->all())->get(['id', 'sku', 'name'])->keyBy('id');

        return [
            'receipt_number' => $receipt->receipt_number,
            'status' => $receipt->status->value,
            'generated_at' => now()->toIso8601String(),
            'purchase_order_number' => $receipt->getAttribute('purchase_order_number'),
            'supplier' => ['id' => (string) $receipt->supplier_id, 'code' => $supplier->supplier_code ?? null, 'name' => $supplier->company_name ?? null],
            'warehouse' => $warehouse === null ? null : ['id' => (string) $warehouse->id, 'code' => (string) $warehouse->code, 'name' => (string) $warehouse->name],
            'supplier_ddt_number' => $receipt->supplier_ddt_number,
            'supplier_ddt_date' => $receipt->supplier_ddt_date?->toDateString(),
            'physical_arrival_date' => $receipt->physical_arrival_date->toDateString(),
            'carrier_name' => $receipt->carrier_name,
            'tracking_number' => $receipt->tracking_number,
            'package_count' => $receipt->package_count,
            'package_condition' => $receipt->package_condition->value,
            'package_condition_notes' => $receipt->package_condition_notes,
            'notes' => $receipt->notes,
            'lines' => $receipt->lines->map(static function (GoodsReceiptLine $line) use ($items, $codes, $descriptions): array {
                $item = $items->get($line->item_id);

                return [
                    'line_number' => (int) $line->line_number,
                    'sku' => $item->sku ?? null,
                    'description' => $descriptions[$line->purchase_order_line_id] ?? ($item->name ?? null),
                    'unit_of_measure' => $line->unit_of_measure,
                    'ordered_quantity' => (string) $line->ordered_quantity,
                    'previously_received_quantity' => (string) $line->previously_received_quantity,
                    'received_quantity' => (string) $line->received_quantity,
                    'accepted_quantity' => (string) $line->accepted_quantity,
                    'quarantined_quantity' => (string) $line->quarantined_quantity,
                    'rejected_quantity' => (string) $line->rejected_quantity,
                    'tolerance_status' => $line->tolerance_status->value,
                    'quality_status' => $line->quality_status->value,
                    'is_quarantined' => $line->requires_quality_control && $line->quality_status->value === 'pending_inspection',
                    'destination_location' => $line->destination_location_id !== null ? ($codes[$line->destination_location_id] ?? null) : null,
                    'tracking' => $line->tracking->map(static fn ($entry): array => [
                        'lot_number' => $entry->lot_number,
                        'serial_number' => $entry->serial_number,
                        'expiration_date' => $entry->expiration_date?->toDateString(),
                        'manufacturing_date' => $entry->manufacturing_date?->toDateString(),
                        'quantity' => (string) $entry->quantity,
                        'storage_location' => $entry->storage_location_id !== null ? ($codes[$entry->storage_location_id] ?? null) : null,
                    ])->values()->all(),
                ];
            })->values()->all(),
        ];
    }

    /**
     * @throws GoodsReceivingException when the receipt is not posted
     */
    public function pdf(string $receiptId): string
    {
        return Pdf::loadView('goods-receiving::voucher', ['voucher' => $this->payload($receiptId)])->setPaper('a4')->output();
    }
}
