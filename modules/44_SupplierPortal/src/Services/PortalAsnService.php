<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Procurement\DTOs\ProcessGoodsReceiptDTO;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\ProcurementService;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Models\SupplierAsn;
use Modules\SupplierPortal\Models\SupplierAsnLine;
use Modules\SupplierPortal\Models\SupplierAsnOrder;
use Modules\SupplierPortal\Models\SupplierPortalAttachment;

/**
 * Advance shipping notices: a supplier announces what it ships against its confirmed purchase orders (carrier, waybill,
 * arrival date, packages and, per line, quantity, batch and expiry). A submitted notice is registered at once as expected
 * inbound goods: the warehouse receives against it, which books one goods receipt per order with the batch numbers of
 * the notice.
 */
final readonly class PortalAsnService
{
    /**
     * Order statuses an ASN can be created for: confirmed by the supplier and not yet fully received.
     *
     * @var list<string>
     */
    public const array ShippableOrderStatuses = ['confirmed', 'partially_received'];

    public function __construct(
        private ProcurementService $procurement,
        private SupplierDocumentStorage $storage,
        private SupplierPortalLedger $ledger,
    ) {}

    /**
     * Creates a notice, as a draft or submitted at once.
     *
     * @param  array{purchase_order_ids: list<string>, carrier_name?: ?string, tracking_number?: ?string, waybill_number?: ?string, shipped_at?: ?string, estimated_arrival_date?: ?string, package_count?: ?int, gross_weight_kg?: numeric-string|float|int|null, net_weight_kg?: numeric-string|float|int|null, volume_m3?: numeric-string|float|int|null, length_cm?: numeric-string|float|int|null, width_cm?: numeric-string|float|int|null, height_cm?: numeric-string|float|int|null, notes?: ?string, lines: list<array{purchase_order_line_id: string, quantity_shipped: numeric-string|float|int, batch_number?: ?string, expiry_date?: ?string, package_reference?: ?string}>}  $data
     *
     * @throws BusinessRuleException
     */
    public function create(Supplier $supplier, array $data, bool $submit, ?UploadedFile $deliveryNote = null): SupplierAsn
    {
        $asn = DB::transaction(function () use ($supplier, $data, $submit): SupplierAsn {
            $orderIds = array_values(array_unique($data['purchase_order_ids']));
            $orders = PurchaseOrder::query()->where('supplier_id', $supplier->id)->whereIn('id', $orderIds)->lockForUpdate()->get()->keyBy(static fn (PurchaseOrder $order): string => (string) $order->id);

            foreach ($orderIds as $orderId) {
                $order = $orders->get($orderId) ?? throw new BusinessRuleException('A purchase order of the notice does not belong to the supplier.');

                if (! in_array($order->status, self::ShippableOrderStatuses, true)) {
                    throw new BusinessRuleException('Order '.$order->order_number.' is not confirmed, so it cannot be shipped yet.');
                }
            }

            $asn = SupplierAsn::query()->create([
                'tenant_id' => $supplier->tenant_id,
                'supplier_id' => $supplier->id,
                'asn_number' => $this->nextNumber(),
                'status' => SupplierAsn::Draft,
                ...array_intersect_key($data, array_flip(['carrier_name', 'tracking_number', 'waybill_number', 'shipped_at', 'estimated_arrival_date', 'package_count', 'gross_weight_kg', 'net_weight_kg', 'volume_m3', 'length_cm', 'width_cm', 'height_cm', 'notes'])),
            ]);

            foreach ($orderIds as $orderId) {
                SupplierAsnOrder::query()->create(['tenant_id' => $supplier->tenant_id, 'asn_id' => $asn->id, 'purchase_order_id' => $orderId]);
            }

            $this->writeLines($asn, $orderIds, $data['lines']);

            if ($submit) {
                $this->markSubmitted($asn);
            }

            $this->ledger->record($submit ? 'SUPPLIER_ASN_SUBMITTED' : 'SUPPLIER_ASN_DRAFTED', $asn, ['supplier_id' => $supplier->id, 'orders' => count($orderIds), 'lines' => count($data['lines'])]);

            return $asn;
        });

        if ($deliveryNote !== null) {
            $this->storage->store($supplier, SupplierPortalAttachment::OwnerAsn, (string) $asn->id, $deliveryNote);
        }

        return $asn->load(['orders', 'lines']);
    }

    /**
     * Submits a draft: from now on it is expected inbound goods for the warehouse.
     *
     * @throws BusinessRuleException
     */
    public function submit(Supplier $supplier, string $asnId): SupplierAsn
    {
        return DB::transaction(function () use ($supplier, $asnId): SupplierAsn {
            $asn = SupplierAsn::query()->where('supplier_id', $supplier->id)->whereKey($asnId)->lockForUpdate()->firstOrFail();

            if ($asn->status !== SupplierAsn::Draft) {
                throw new BusinessRuleException('Only a draft can be submitted.');
            }

            $this->revalidateQuantities($asn);
            $this->markSubmitted($asn);
            $this->ledger->record('SUPPLIER_ASN_SUBMITTED', $asn, ['supplier_id' => $supplier->id]);

            return $asn->load(['orders', 'lines']);
        });
    }

    /**
     * The supplier withdraws a notice before the goods are received.
     *
     * @throws BusinessRuleException
     */
    public function cancel(Supplier $supplier, string $asnId): SupplierAsn
    {
        return DB::transaction(function () use ($supplier, $asnId): SupplierAsn {
            $asn = SupplierAsn::query()->where('supplier_id', $supplier->id)->whereKey($asnId)->lockForUpdate()->firstOrFail();

            if (! in_array($asn->status, [SupplierAsn::Draft, SupplierAsn::Submitted], true)) {
                throw new BusinessRuleException('This notice can no longer be cancelled.');
            }

            $asn->update(['status' => SupplierAsn::Cancelled]);
            $this->ledger->record('SUPPLIER_ASN_CANCELLED', $asn, ['supplier_id' => $supplier->id]);

            return $asn->load(['orders', 'lines']);
        });
    }

    /**
     * Receives a submitted notice in the warehouse: one goods receipt per order, with the shipped quantities and batch
     * numbers; the receipts are linked to the notice and the notice is closed.
     *
     * @return list<string> the ids of the goods receipts
     *
     * @throws BusinessRuleException
     */
    public function receive(string $asnId, string $userId, ?string $receivedDate, ?string $warehouseId, bool $inspectionRequired): array
    {
        return DB::transaction(function () use ($asnId, $userId, $receivedDate, $warehouseId, $inspectionRequired): array {
            $asn = SupplierAsn::query()->whereKey($asnId)->lockForUpdate()->firstOrFail();

            if ($asn->status !== SupplierAsn::Submitted) {
                throw new BusinessRuleException('Only a submitted notice can be received.');
            }

            $lines = SupplierAsnLine::query()->where('asn_id', $asn->id)->get()->groupBy('purchase_order_id');
            $receipts = [];

            foreach (SupplierAsnOrder::query()->where('asn_id', $asn->id)->get() as $asnOrder) {
                $receipt = $this->procurement->processGoodsReceipt(new ProcessGoodsReceiptDTO(
                    purchaseOrderId: (string) $asnOrder->purchase_order_id,
                    supplierDeliveryNoteRef: (string) ($asn->waybill_number ?: $asn->asn_number),
                    receivedDate: $receivedDate ?? now()->toDateString(),
                    receivedByUserId: $userId,
                    lines: $lines->get($asnOrder->purchase_order_id, collect())->map(static fn (SupplierAsnLine $line): array => [
                        'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                        'quantity_received' => (string) $line->quantity_shipped,
                        'lot_number' => $line->batch_number,
                    ])->values()->all(),
                    warehouseId: $warehouseId,
                    notes: 'Received against advance shipping notice '.$asn->asn_number.'.',
                    inspectionRequired: $inspectionRequired,
                ));

                $asnOrder->update(['purchase_receipt_id' => $receipt->id]);
                $receipts[] = (string) $receipt->id;
            }

            $asn->update(['status' => SupplierAsn::Received, 'received_at' => now(), 'received_by' => $userId]);
            $this->ledger->record('SUPPLIER_ASN_RECEIVED', $asn, ['receipts' => count($receipts)]);

            return $receipts;
        });
    }

    /**
     * Quantity still open on an order line for new notices: ordered, minus cancelled, received and already announced.
     */
    public function openQuantity(PurchaseOrderLine $line, ?string $exceptAsnId = null): string
    {
        $announced = (string) SupplierAsnLine::query()
            ->where('purchase_order_line_id', $line->id)
            ->whereIn('asn_id', SupplierAsn::query()->where('status', SupplierAsn::Submitted)->when($exceptAsnId !== null, static fn ($query) => $query->whereKeyNot($exceptAsnId))->select('id'))
            ->sum('quantity_shipped');

        $open = Decimal::sub((string) $line->quantity_ordered, (string) ($line->quantity_cancelled ?? '0'), 4);
        $open = Decimal::sub($open, (string) $line->quantity_received, 4);

        return Decimal::sub($open, Decimal::of($announced, 4), 4);
    }

    /**
     * @param  list<string>  $orderIds
     * @param  list<array{purchase_order_line_id: string, quantity_shipped: numeric-string|float|int, batch_number?: ?string, expiry_date?: ?string, package_reference?: ?string}>  $lines
     *
     * @throws BusinessRuleException
     */
    private function writeLines(SupplierAsn $asn, array $orderIds, array $lines): void
    {
        $orderLines = PurchaseOrderLine::query()->whereIn('purchase_order_id', $orderIds)->get()->keyBy(static fn (PurchaseOrderLine $line): string => (string) $line->id);
        $perLine = [];

        foreach (array_values($lines) as $index => $line) {
            $orderLine = $orderLines->get((string) $line['purchase_order_line_id']) ?? throw new BusinessRuleException('Line '.($index + 1).' is not a line of the selected orders.');
            $perLine[(string) $orderLine->id] = Decimal::add($perLine[(string) $orderLine->id] ?? '0', Decimal::of($line['quantity_shipped'], 4), 4);

            if (Decimal::cmp($perLine[(string) $orderLine->id], $this->openQuantity($orderLine, (string) $asn->id), 4) > 0) {
                throw new BusinessRuleException('Line '.($index + 1).': the shipped quantity exceeds the quantity still open on the order.');
            }

            SupplierAsnLine::query()->create([
                'tenant_id' => $asn->tenant_id,
                'asn_id' => $asn->id,
                'purchase_order_id' => $orderLine->purchase_order_id,
                'purchase_order_line_id' => $orderLine->id,
                'quantity_shipped' => Decimal::of($line['quantity_shipped'], 4),
                'batch_number' => $line['batch_number'] ?? null,
                'expiry_date' => $line['expiry_date'] ?? null,
                'package_reference' => $line['package_reference'] ?? null,
            ]);
        }
    }

    /**
     * @throws BusinessRuleException
     */
    private function revalidateQuantities(SupplierAsn $asn): void
    {
        $sums = SupplierAsnLine::query()->where('asn_id', $asn->id)->get()->groupBy('purchase_order_line_id');

        foreach ($sums as $lineId => $group) {
            $line = PurchaseOrderLine::query()->whereKey($lineId)->firstOrFail();
            $total = $group->reduce(static fn (string $carry, SupplierAsnLine $item): string => Decimal::add($carry, (string) $item->quantity_shipped, 4), '0');

            if (Decimal::cmp($total, $this->openQuantity($line, (string) $asn->id), 4) > 0) {
                throw new BusinessRuleException('A shipped quantity exceeds the quantity still open on the order.');
            }
        }
    }

    /**
     * @throws BusinessRuleException
     */
    private function markSubmitted(SupplierAsn $asn): void
    {
        $asn->refresh();

        if ((string) $asn->carrier_name === '' || $asn->estimated_arrival_date === null) {
            throw new BusinessRuleException('A notice needs the carrier and the estimated arrival date to be submitted.');
        }

        if (! SupplierAsnLine::query()->where('asn_id', $asn->id)->exists()) {
            throw new BusinessRuleException('A notice needs at least one line to be submitted.');
        }

        $asn->update(['status' => SupplierAsn::Submitted, 'submitted_at' => now()]);
    }

    private function nextNumber(): string
    {
        do {
            $number = 'ASN-'.now()->format('Ymd').'-'.Str::upper(Str::random(5));
        } while (SupplierAsn::query()->where('asn_number', $number)->exists());

        return $number;
    }
}
