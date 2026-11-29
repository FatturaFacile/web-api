<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Contracts\PdfGenerator;
use App\Models\Contact;
use App\Models\DeliveryNote;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\Inventory\Enums\LotComplianceStatus;
use Modules\Inventory\Enums\TraceabilityEventType;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockLotLink;
use Modules\Inventory\Models\StockMovement;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Models\StockTraceabilityLink;
use Modules\Inventory\Support\Quantity;

/**
 * Recall & Precautionary Block Engine (Mod 053).
 *
 * Handles 1-click precautionary quarantine/block (with optional downstream cascade),
 * regulatory recall dossier aggregation, and CSV/PDF export.
 */
final readonly class LotRecallService
{
    public function __construct(
        private LotTraceabilityService $traceability,
        private PdfGenerator $pdfGenerator,
    ) {}

    public function quarantine(
        StockLot $lot,
        ?string $reason = null,
        string $status = 'quarantine',
        bool $cascadeDownstream = false,
        ?string $actorId = null,
    ): StockLot {
        $targetStatus = in_array($status, [LotComplianceStatus::Quarantine->value, LotComplianceStatus::Blocked->value], true)
            ? $status
            : LotComplianceStatus::Quarantine->value;

        return DB::transaction(function () use ($lot, $reason, $targetStatus, $cascadeDownstream, $actorId): StockLot {
            $now = now();
            $lotIds = [$lot->id];

            if ($cascadeDownstream) {
                $tree = $this->traceability->forward($lot);
                $lotIds = array_values(array_unique(array_keys($this->affectedLots($tree))));
            }

            foreach (StockLot::query()->whereIn('id', $lotIds)->get() as $targetLot) {
                $effectiveReason = $reason;
                if ((string) $targetLot->id !== (string) $lot->id && $reason) {
                    $effectiveReason = "[Cascade from {$lot->lot_number}] {$reason}";
                }

                $targetLot->update([
                    'is_quarantined' => true,
                    'compliance_status' => $targetStatus,
                    'block_reason' => $effectiveReason ?? $targetLot->block_reason,
                    'blocked_at' => $now,
                    'blocked_by' => $actorId,
                ]);
            }

            StockSerialNumber::query()
                ->whereIn('lot_id', $lotIds)
                ->whereIn('status', ['in_stock', 'reserved'])
                ->update([
                    'compliance_status' => $targetStatus,
                    'block_reason' => $reason,
                    'blocked_at' => $now,
                    'blocked_by' => $actorId,
                ]);

            return $lot->fresh() ?? $lot;
        });
    }

    public function release(
        StockLot $lot,
        ?string $reason = null,
        bool $cascadeDownstream = false,
        ?string $actorId = null,
    ): StockLot {
        return DB::transaction(function () use ($lot, $reason, $cascadeDownstream): StockLot {
            $lotIds = [$lot->id];
            if ($cascadeDownstream) {
                $tree = $this->traceability->forward($lot);
                $lotIds = array_values(array_unique(array_keys($this->affectedLots($tree))));
            }

            foreach (StockLot::query()->whereIn('id', $lotIds)->get() as $targetLot) {
                $targetLot->update([
                    'is_quarantined' => false,
                    'compliance_status' => LotComplianceStatus::Released->value,
                    'block_reason' => null,
                    'blocked_at' => null,
                    'blocked_by' => null,
                    'notes' => $reason ? trim(($targetLot->notes ? $targetLot->notes."\n" : '')."[Released] {$reason}") : $targetLot->notes,
                ]);
            }

            StockSerialNumber::query()
                ->whereIn('lot_id', $lotIds)
                ->whereIn('compliance_status', [LotComplianceStatus::Quarantine->value, LotComplianceStatus::Blocked->value])
                ->update([
                    'compliance_status' => LotComplianceStatus::Released->value,
                    'block_reason' => null,
                    'blocked_at' => null,
                    'blocked_by' => null,
                ]);

            return $lot->fresh() ?? $lot;
        });
    }

    public function quarantineSerial(
        StockSerialNumber $serial,
        ?string $reason = null,
        string $status = 'blocked',
        ?string $actorId = null,
    ): StockSerialNumber {
        $targetStatus = in_array($status, [LotComplianceStatus::Quarantine->value, LotComplianceStatus::Blocked->value], true)
            ? $status
            : LotComplianceStatus::Blocked->value;

        $serial->update([
            'compliance_status' => $targetStatus,
            'block_reason' => $reason,
            'blocked_at' => now(),
            'blocked_by' => $actorId,
        ]);

        return $serial->fresh() ?? $serial;
    }

    public function releaseSerial(StockSerialNumber $serial, ?string $reason = null): StockSerialNumber
    {
        $serial->update([
            'compliance_status' => LotComplianceStatus::Released->value,
            'block_reason' => null,
            'blocked_at' => null,
            'blocked_by' => null,
            'notes' => $reason ? trim(($serial->notes ? $serial->notes."\n" : '')."[Released] {$reason}") : $serial->notes,
        ]);

        return $serial->fresh() ?? $serial;
    }

    /**
     * @return array<string, mixed>
     */
    public function report(
        StockLot $lot,
        bool $quarantine = false,
        ?string $reason = null,
        string $targetStatus = 'quarantine',
        bool $cascadeDownstream = true,
        ?string $actorId = null,
    ): array {
        $lot->loadMissing(['item', 'supplier']);
        $lots = $this->affectedLots($this->traceability->forward($lot));

        if ($quarantine) {
            if ($cascadeDownstream) {
                $this->quarantine($lot, $reason, $targetStatus, true, $actorId);
            } else {
                $this->quarantine($lot, $reason, $targetStatus, false, $actorId);
            }
            $lot->refresh();
        }

        $affected = [];
        $customers = [];
        $customerDeliveries = [];
        $warehouseBreakdown = [];
        $onHandTotal = '0';
        $availableTotal = '0';
        $quarantinedOrBlockedQty = '0';
        $deliveredTotal = '0';
        $receivedTotal = '0';
        $producedTotal = '0';
        $consumedInProductionTotal = '0';
        $ddtIds = [];
        $invoiceIds = [];

        $affectedLotModels = StockLot::query()
            ->with(['item', 'supplier'])
            ->whereIn('id', array_keys($lots))
            ->orderBy('lot_number')
            ->get();

        foreach ($affectedLotModels as $affectedLot) {
            $quants = StockQuant::query()
                ->with('bin.rack.aisle.zone.warehouse')
                ->where('lot_id', $affectedLot->id)
                ->where('quantity_on_hand', '>', 0)
                ->orderBy('id')
                ->get();

            $stock = $quants->map(static function (StockQuant $quant): array {
                $zone = $quant->bin?->rack?->aisle?->zone;
                $warehouse = $zone?->warehouse;
                $onHand = Quantity::of((string) $quant->quantity_on_hand);
                $reserved = Quantity::of((string) $quant->quantity_reserved);
                $available = Quantity::sub($onHand, $reserved);

                return [
                    'warehouse_id' => $zone?->warehouse_id,
                    'warehouse_code' => $warehouse?->code,
                    'warehouse_name' => $warehouse?->name,
                    'warehouse_bin_id' => (string) $quant->warehouse_bin_id,
                    'bin_barcode' => $quant->bin?->barcode,
                    'bin_code' => $quant->bin?->getAttribute('code') ?? $quant->bin?->barcode,
                    'zone_type' => $zone?->zone_type,
                    'on_hand' => $onHand,
                    'reserved' => $reserved,
                    'available' => $available,
                ];
            })->all();

            $lotCompliance = $affectedLot->effectiveComplianceStatus();
            $lotIsRestricted = $affectedLot->isRestricted();

            foreach ($stock as $stockRow) {
                $warehouseBreakdown[] = array_merge($stockRow, [
                    'lot_id' => (string) $affectedLot->id,
                    'lot_number' => $affectedLot->lot_number,
                    'sku' => $affectedLot->item?->sku,
                    'item_name' => $affectedLot->item?->name,
                    'compliance_status' => $lotCompliance,
                ]);
                $availableTotal = Quantity::add($availableTotal, $stockRow['available']);
                if ($lotIsRestricted) {
                    $quarantinedOrBlockedQty = Quantity::add($quarantinedOrBlockedQty, $stockRow['on_hand']);
                }
            }

            $deliveries = $this->deliveries($affectedLot, $lots[(string) $affectedLot->id]);
            $issues = StockMovement::query()
                ->where('lot_id', $affectedLot->id)
                ->whereNotNull('source_location_id')
                ->whereNull('destination_location_id')
                ->orderBy('executed_at')
                ->get(['id', 'movement_type', 'quantity', 'reference_type', 'reference_id', 'origin_document_type', 'origin_document_id', 'executed_at'])
                ->map(static fn (StockMovement $movement): array => [
                    'movement_id' => (string) $movement->id,
                    'movement_type' => (string) $movement->movement_type,
                    'quantity' => Quantity::of((string) $movement->quantity),
                    'document_type' => $movement->reference_type ?? $movement->origin_document_type,
                    'document_id' => $movement->reference_id ?? $movement->origin_document_id,
                    'executed_at' => $movement->executed_at?->toIso8601String(),
                ])
                ->all();

            // Aggregate inbound / produced / consumed quantities from traceability links & movements
            if (Schema::hasTable('stock_traceability_links')) {
                $inQty = StockTraceabilityLink::query()
                    ->where('child_lot_id', $affectedLot->id)
                    ->where('event_type', TraceabilityEventType::Inbound->value)
                    ->sum('quantity');
                $receivedTotal = Quantity::add($receivedTotal, Quantity::of((string) $inQty));

                $prodQty = StockTraceabilityLink::query()
                    ->where('child_lot_id', $affectedLot->id)
                    ->where('event_type', TraceabilityEventType::Transformation->value)
                    ->sum('quantity');
                $producedTotal = Quantity::add($producedTotal, Quantity::of((string) $prodQty));
            }

            $consumedQty = StockLotLink::query()
                ->where('component_lot_id', $affectedLot->id)
                ->sum('quantity_consumed');
            $consumedInProductionTotal = Quantity::add($consumedInProductionTotal, Quantity::of((string) $consumedQty));

            $contactMap = collect();
            $contactIds = array_values(array_unique(array_filter(array_column($deliveries, 'contact_id'))));
            if ($contactIds !== []) {
                $contactMap = Contact::query()->whereIn('id', $contactIds)->get()->keyBy('id');
            }

            $noteMap = collect();
            $noteIds = array_values(array_unique(array_filter(array_column($deliveries, 'delivery_note_id'))));
            if ($noteIds !== []) {
                $noteMap = DeliveryNote::query()->whereIn('id', $noteIds)->get()->keyBy('id');
            }

            $noteInvoiceIds = $noteMap->pluck('invoice_id')->filter()->unique()->values()->all();
            $invoiceMap = $noteInvoiceIds !== [] && Schema::hasTable('invoices')
                ? DB::table('invoices')->whereIn('id', $noteInvoiceIds)->get(['id', 'invoice_number', 'date'])->keyBy('id')
                : collect();

            foreach ($deliveries as $delivery) {
                $customers[$delivery['contact_id']][$delivery['delivery_note_id']] = true;
                $deliveredTotal = Quantity::add($deliveredTotal, $delivery['quantity']);
                $ddtIds[$delivery['delivery_note_id']] = true;

                /** @var Contact|null $contact */
                $contact = $contactMap->get($delivery['contact_id']);
                /** @var DeliveryNote|null $note */
                $note = $noteMap->get($delivery['delivery_note_id']);
                $noteInvoiceId = $note?->getAttribute('invoice_id');
                $inv = $noteInvoiceId ? $invoiceMap->get($noteInvoiceId) : null;
                if ($inv) {
                    $invoiceIds[(string) $inv->id] = true;
                }

                $serialNums = StockSerialNumber::query()
                    ->where('lot_id', $affectedLot->id)
                    ->where('sales_ddt_id', $delivery['delivery_note_id'])
                    ->pluck('serial_number')
                    ->all();

                $customerDeliveries[] = [
                    'customer_id' => $delivery['contact_id'],
                    'customer_name' => $contact !== null ? (string) ($contact->getAttribute('business_name') ?? $contact->getAttribute('company_name') ?? $contact->getAttribute('name') ?? 'Customer') : 'Customer',
                    'customer_vat' => $contact?->vat_number,
                    'customer_email' => $contact?->email,
                    'ddt_id' => $delivery['delivery_note_id'],
                    'ddt_number' => $delivery['ddt_number'],
                    'ddt_date' => $delivery['date'],
                    'ddt_status' => $note?->status,
                    'invoice_id' => $inv ? (string) $inv->id : null,
                    'invoice_number' => $inv->invoice_number ?? null,
                    'invoice_date' => isset($inv->date) ? substr((string) $inv->date, 0, 10) : null,
                    'lot_id' => (string) $affectedLot->id,
                    'lot_number' => $affectedLot->lot_number,
                    'serial_numbers' => $serialNums,
                    'sku' => $affectedLot->item?->sku,
                    'item_name' => $affectedLot->item?->name,
                    'quantity_delivered' => $delivery['quantity'],
                ];
            }

            $onHand = array_reduce($stock, static fn (string $sum, array $row): string => Quantity::add($sum, $row['on_hand']), '0');
            $onHandTotal = Quantity::add($onHandTotal, $onHand);

            $affected[] = [
                'lot_id' => (string) $affectedLot->id,
                'lot_number' => $affectedLot->lot_number,
                'stock_item_id' => (string) $affectedLot->stock_item_id,
                'sku' => $affectedLot->item?->sku,
                'item_name' => $affectedLot->item?->name,
                'expiration_date' => $affectedLot->expiration_date?->toDateString(),
                'is_quarantined' => (bool) $affectedLot->is_quarantined,
                'compliance_status' => $lotCompliance,
                'block_reason' => $affectedLot->block_reason,
                'on_hand' => $onHand,
                'stock' => $stock,
                'deliveries' => $deliveries,
                'issues' => $issues,
            ];
        }

        // Fallback receivedTotal if no traceability link recorded yet: onHand + consumed + delivered
        if ((float) $receivedTotal === 0.0 && ((float) $onHandTotal > 0 || (float) $deliveredTotal > 0 || (float) $consumedInProductionTotal > 0)) {
            $receivedTotal = Quantity::add(Quantity::add($onHandTotal, $deliveredTotal), $consumedInProductionTotal);
        }

        $affectedSerials = StockSerialNumber::query()
            ->with(['item', 'customer', 'salesDdt', 'invoice', 'warehouse'])
            ->whereIn('lot_id', array_keys($lots))
            ->orderBy('serial_number')
            ->get()
            ->map(static fn (StockSerialNumber $s): array => [
                'serial_id' => (string) $s->id,
                'serial_number' => $s->serial_number,
                'sku' => $s->item?->sku,
                'item_name' => $s->item?->name,
                'status' => $s->status,
                'compliance_status' => $s->compliance_status ?: 'released',
                'warehouse_name' => $s->warehouse?->name,
                'customer_name' => $s->customer !== null ? ($s->customer->getAttribute('business_name') ?? $s->customer->getAttribute('company_name') ?? $s->customer->getAttribute('name')) : null,
                'ddt_number' => $s->salesDdt?->ddt_number,
                'invoice_number' => $s->invoice?->getAttribute('invoice_number'),
                'warranty_start_date' => $s->warranty_start_date?->toDateString(),
                'warranty_end_date' => $s->warranty_end_date?->toDateString(),
            ])
            ->all();

        $customerRows = collect($customers)->map(static fn (array $notes, string $contactId): array => [
            'contact_id' => $contactId,
            'delivery_notes' => array_keys($notes),
        ])->values()->all();

        return [
            'lot_id' => (string) $lot->id,
            'lot_number' => (string) $lot->lot_number,
            'sku' => $lot->item?->sku,
            'item_name' => $lot->item?->name,
            'supplier_name' => $lot->supplier !== null ? ($lot->supplier->getAttribute('business_name') ?? $lot->supplier->getAttribute('company_name') ?? $lot->supplier->getAttribute('name')) : null,
            'coa_reference' => $lot->coa_reference,
            'quarantined' => $quarantine || (bool) $lot->is_quarantined,
            'compliance_status' => $lot->effectiveComplianceStatus(),
            'block_reason' => $lot->block_reason,
            'blocked_at' => $lot->blocked_at?->toIso8601String(),
            'generated_at' => now()->toIso8601String(),
            'affected_lots' => $affected,
            'customers' => $customerRows,
            'totals' => [
                'lots' => count($affected),
                'on_hand' => $onHandTotal,
                'delivered' => $deliveredTotal,
            ],
            'kpis' => [
                'total_received' => $receivedTotal,
                'total_produced' => $producedTotal,
                'total_consumed_in_production' => $consumedInProductionTotal,
                'total_shipped' => $deliveredTotal,
                'remaining_on_hand' => $onHandTotal,
                'remaining_available' => $availableTotal,
                'quarantined_or_blocked_qty' => $quarantinedOrBlockedQty,
                'affected_lots_count' => count($affected),
                'affected_serials_count' => count($affectedSerials),
                'affected_customers_count' => count($customerRows),
                'affected_ddts_count' => count($ddtIds),
                'affected_invoices_count' => count($invoiceIds),
            ],
            'warehouse_breakdown' => $warehouseBreakdown,
            'customer_deliveries' => $customerDeliveries,
            'affected_serials' => $affectedSerials,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function serialRecallReport(StockSerialNumber $serial): array
    {
        $serial->loadMissing(['item', 'lot', 'customer', 'salesDdt', 'invoice', 'warehouse', 'bin']);

        if ($serial->lot instanceof StockLot) {
            $report = $this->report($serial->lot);
            $report['subject_type'] = 'serial';
            $report['serial_id'] = (string) $serial->id;
            $report['serial_number'] = $serial->serial_number;

            return $report;
        }

        $deliveredQty = $serial->sales_ddt_id ? '1.0000' : '0.0000';
        $onHandQty = in_array($serial->status, ['in_stock', 'reserved'], true) ? '1.0000' : '0.0000';
        $customerDeliveries = [];
        if ($serial->sales_ddt_id && $serial->salesDdt) {
            $customerDeliveries[] = [
                'customer_id' => (string) ($serial->customer_id ?? $serial->contact_id ?? ''),
                'customer_name' => $serial->customer !== null ? (string) ($serial->customer->getAttribute('business_name') ?? $serial->customer->getAttribute('company_name') ?? $serial->customer->getAttribute('name') ?? 'Customer') : 'Customer',
                'customer_vat' => $serial->customer?->vat_number,
                'customer_email' => $serial->customer?->email,
                'ddt_id' => (string) $serial->sales_ddt_id,
                'ddt_number' => (string) $serial->salesDdt->ddt_number,
                'ddt_date' => $serial->salesDdt->date->toDateString(),
                'ddt_status' => $serial->salesDdt->status,
                'invoice_id' => $serial->invoice_id ? (string) $serial->invoice_id : null,
                'invoice_number' => $serial->invoice?->getAttribute('invoice_number'),
                'invoice_date' => $serial->invoice?->date?->toDateString(),
                'lot_id' => null,
                'lot_number' => null,
                'serial_numbers' => [$serial->serial_number],
                'sku' => $serial->item?->sku,
                'item_name' => $serial->item?->name,
                'quantity_delivered' => '1.0000',
            ];
        }

        return [
            'subject_type' => 'serial',
            'serial_id' => (string) $serial->id,
            'serial_number' => $serial->serial_number,
            'lot_id' => null,
            'lot_number' => $serial->serial_number,
            'sku' => $serial->item?->sku,
            'item_name' => $serial->item?->name,
            'quarantined' => $serial->isRestricted(),
            'compliance_status' => $serial->compliance_status ?: 'released',
            'block_reason' => $serial->block_reason,
            'blocked_at' => $serial->blocked_at?->toIso8601String(),
            'generated_at' => now()->toIso8601String(),
            'affected_lots' => [],
            'customers' => $serial->customer_id && $serial->sales_ddt_id ? [[
                'contact_id' => (string) $serial->customer_id,
                'delivery_notes' => [(string) $serial->sales_ddt_id],
            ]] : [],
            'totals' => [
                'lots' => 0,
                'on_hand' => $onHandQty,
                'delivered' => $deliveredQty,
            ],
            'kpis' => [
                'total_received' => '1.0000',
                'total_produced' => '0.0000',
                'total_consumed_in_production' => '0.0000',
                'total_shipped' => $deliveredQty,
                'remaining_on_hand' => $onHandQty,
                'remaining_available' => $serial->status === 'in_stock' && ! $serial->isRestricted() ? '1.0000' : '0.0000',
                'quarantined_or_blocked_qty' => $serial->isRestricted() ? $onHandQty : '0.0000',
                'affected_lots_count' => 0,
                'affected_serials_count' => 1,
                'affected_customers_count' => $serial->customer_id ? 1 : 0,
                'affected_ddts_count' => $serial->sales_ddt_id ? 1 : 0,
                'affected_invoices_count' => $serial->invoice_id ? 1 : 0,
            ],
            'warehouse_breakdown' => $onHandQty === '1.0000' ? [[
                'lot_id' => null,
                'lot_number' => $serial->serial_number,
                'sku' => $serial->item?->sku,
                'item_name' => $serial->item?->name,
                'compliance_status' => $serial->compliance_status ?: 'released',
                'warehouse_id' => $serial->current_warehouse_id,
                'warehouse_code' => $serial->warehouse?->code,
                'warehouse_name' => $serial->warehouse?->name,
                'warehouse_bin_id' => $serial->current_warehouse_bin_id,
                'bin_barcode' => $serial->bin?->barcode,
                'bin_code' => $serial->bin?->getAttribute('code') ?? $serial->bin?->barcode,
                'zone_type' => null,
                'on_hand' => '1.0000',
                'reserved' => $serial->status === 'reserved' ? '1.0000' : '0.0000',
                'available' => $serial->status === 'in_stock' ? '1.0000' : '0.0000',
            ]] : [],
            'customer_deliveries' => $customerDeliveries,
            'affected_serials' => [[
                'serial_id' => (string) $serial->id,
                'serial_number' => $serial->serial_number,
                'sku' => $serial->item?->sku,
                'item_name' => $serial->item?->name,
                'status' => $serial->status,
                'compliance_status' => $serial->compliance_status ?: 'released',
                'warehouse_name' => $serial->warehouse?->name,
                'customer_name' => $serial->customer !== null ? ($serial->customer->getAttribute('business_name') ?? $serial->customer->getAttribute('company_name') ?? $serial->customer->getAttribute('name')) : null,
                'ddt_number' => $serial->salesDdt?->ddt_number,
                'invoice_number' => $serial->invoice?->getAttribute('invoice_number'),
                'warranty_start_date' => $serial->warranty_start_date?->toDateString(),
                'warranty_end_date' => $serial->warranty_end_date?->toDateString(),
            ]],
        ];
    }

    /**
     * @param  array<string, mixed>  $dossier
     */
    public function exportCsv(array $dossier): string
    {
        $handle = fopen('php://temp', 'rb+');
        if ($handle === false) {
            return '';
        }

        // UTF-8 BOM for Excel compatibility
        fwrite($handle, "\xEF\xBB\xBF");

        fputcsv($handle, ['REGULATORY RECALL DOSSIER', (string) ($dossier['lot_number'] ?? ''), 'Generated At', (string) ($dossier['generated_at'] ?? '')]);
        fputcsv($handle, ['SKU', (string) ($dossier['sku'] ?? ''), 'Item', (string) ($dossier['item_name'] ?? ''), 'Compliance Status', (string) ($dossier['compliance_status'] ?? '')]);
        fputcsv($handle, ['Block Reason', (string) ($dossier['block_reason'] ?? ''), 'Supplier', (string) ($dossier['supplier_name'] ?? ''), 'CoA Reference', (string) ($dossier['coa_reference'] ?? '')]);
        fputcsv($handle, []);

        $kpis = (array) ($dossier['kpis'] ?? []);
        fputcsv($handle, ['KPI SUMMARY']);
        fputcsv($handle, ['Total Received', 'Total Produced', 'Consumed in Production', 'Total Shipped', 'Remaining On Hand', 'Quarantined/Blocked Qty', 'Affected Customers', 'Affected DDTs']);
        fputcsv($handle, [
            $kpis['total_received'] ?? '0',
            $kpis['total_produced'] ?? '0',
            $kpis['total_consumed_in_production'] ?? '0',
            $kpis['total_shipped'] ?? '0',
            $kpis['remaining_on_hand'] ?? '0',
            $kpis['quarantined_or_blocked_qty'] ?? '0',
            $kpis['affected_customers_count'] ?? 0,
            $kpis['affected_ddts_count'] ?? 0,
        ]);
        fputcsv($handle, []);

        fputcsv($handle, ['AFFECTED CUSTOMERS & DELIVERIES']);
        fputcsv($handle, ['Customer', 'VAT Number', 'Email', 'DDT Number', 'DDT Date', 'Invoice Number', 'Invoice Date', 'Lot Number', 'SKU', 'Item', 'Quantity Delivered']);
        foreach ((array) ($dossier['customer_deliveries'] ?? []) as $row) {
            fputcsv($handle, [
                $row['customer_name'] ?? '',
                $row['customer_vat'] ?? '',
                $row['customer_email'] ?? '',
                $row['ddt_number'] ?? '',
                $row['ddt_date'] ?? '',
                $row['invoice_number'] ?? '',
                $row['invoice_date'] ?? '',
                $row['lot_number'] ?? '',
                $row['sku'] ?? '',
                $row['item_name'] ?? '',
                $row['quantity_delivered'] ?? '0',
            ]);
        }
        fputcsv($handle, []);

        fputcsv($handle, ['WAREHOUSE STOCK BREAKDOWN']);
        fputcsv($handle, ['Lot Number', 'SKU', 'Item', 'Compliance Status', 'Warehouse', 'Bin Code', 'On Hand', 'Reserved', 'Available']);
        foreach ((array) ($dossier['warehouse_breakdown'] ?? []) as $row) {
            fputcsv($handle, [
                $row['lot_number'] ?? '',
                $row['sku'] ?? '',
                $row['item_name'] ?? '',
                $row['compliance_status'] ?? '',
                $row['warehouse_name'] ?? ($row['warehouse_id'] ?? ''),
                $row['bin_code'] ?? ($row['bin_barcode'] ?? ''),
                $row['on_hand'] ?? '0',
                $row['reserved'] ?? '0',
                $row['available'] ?? '0',
            ]);
        }

        rewind($handle);
        $csv = stream_get_contents($handle);
        fclose($handle);

        return is_string($csv) ? $csv : '';
    }

    /**
     * @param  array<string, mixed>  $dossier
     */
    public function exportPdf(array $dossier): string
    {
        return $this->pdfGenerator->render('documents.lot-recall-report', [
            'dossier' => $dossier,
        ]);
    }

    /**
     * Flattens the forward genealogy tree into the affected lots, keeping the deliveries found by batch number.
     *
     * @param  array<string, mixed>  $node
     * @param  array<string, list<array<string, string>>>  $lots
     * @return array<string, list<array<string, string>>>
     */
    private function affectedLots(array $node, array $lots = []): array
    {
        $lots[(string) $node['lot_id']] = array_values((array) ($node['deliveries'] ?? []));

        foreach ((array) ($node['lots'] ?? []) as $child) {
            $lots = $this->affectedLots($child, $lots);
        }

        return $lots;
    }

    /**
     * Delivery notes that carried the lot: by batch number (from the genealogy) and by the lot of the stock issued for a
     * delivery note.
     *
     * @param  list<array<string, string>>  $byBatch
     * @return list<array{delivery_note_id: string, ddt_number: string, contact_id: string, date: string, quantity: string}>
     */
    private function deliveries(StockLot $lot, array $byBatch): array
    {
        $deliveries = [];

        foreach ($byBatch as $delivery) {
            $deliveries[$delivery['delivery_note_id']] = [
                'delivery_note_id' => $delivery['delivery_note_id'],
                'ddt_number' => $delivery['ddt_number'],
                'contact_id' => $delivery['contact_id'],
                'date' => substr($delivery['date'], 0, 10),
                'quantity' => Quantity::of($delivery['quantity']),
            ];
        }

        $morph = (new DeliveryNote)->getMorphClass();
        $issued = StockMovement::query()
            ->where('lot_id', $lot->id)
            ->where('reference_type', $morph)
            ->whereNotNull('source_location_id')
            ->whereNull('destination_location_id')
            ->groupBy('reference_id')
            ->selectRaw('reference_id, SUM(quantity) AS quantity')
            ->toBase()
            ->get();

        $notes = DeliveryNote::query()->whereIn('id', $issued->pluck('reference_id'))->get()->keyBy('id');

        foreach ($issued as $row) {
            $note = $notes->get($row->reference_id);

            if ($note === null || isset($deliveries[(string) $note->id])) {
                continue;
            }

            $deliveries[(string) $note->id] = [
                'delivery_note_id' => (string) $note->id,
                'ddt_number' => (string) $note->ddt_number,
                'contact_id' => (string) $note->contact_id,
                'date' => substr((string) $note->getRawOriginal('date'), 0, 10),
                'quantity' => Quantity::of((string) $row->quantity),
            ];
        }

        return array_values($deliveries);
    }
}
