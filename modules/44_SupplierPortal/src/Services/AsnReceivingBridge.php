<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\AsnStatus;
use Modules\SupplierPortal\Exceptions\OrderCollaborationException;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Models\AsnLine;
use Modules\SupplierPortal\Models\AsnLogisticUnit;
use Modules\SupplierPortal\Support\Sscc;
use Throwable;

/**
 * The bridge between the shipping notices and the goods receiving of the warehouse. The warehouse looks a notice up by
 * the SSCC on a pallet label, by the notice number or by the supplier delivery note, and gets the lines, lots and expiry
 * dates ready to receive (together with the payload of a goods receipt on the purchase order, so nothing is keyed in
 * again). When goods are received against the order, the notice follows: RECEIVING while quantities are missing, RECEIVED
 * when everything announced arrived.
 */
final readonly class AsnReceivingBridge
{
    public function __construct(private SupplierPortalLedger $ledger) {}

    /**
     * The notice a code points to: an SSCC (also as scanned from a GS1-128 label, with its "00" identifier), a notice
     * number or a supplier delivery note number. Drafts are invisible. When several suppliers used the same delivery note
     * number, the notice still receivable and then the latest wins.
     */
    public function lookup(string $tenantId, string $code): ?Asn
    {
        $code = trim($code);

        if ($code === '') {
            return null;
        }

        $sscc = Sscc::normalize($code);

        if (Sscc::isValid($sscc)) {
            $unit = AsnLogisticUnit::query()->where('tenant_id', $tenantId)->where('sscc', $sscc)->first();
            $asn = $unit !== null ? $this->visible($tenantId)->find($unit->asn_id) : null;

            if ($asn !== null) {
                return $asn;
            }
        }

        $byNumber = $this->visible($tenantId)->where('asn_number', $code)->first();

        if ($byNumber !== null) {
            return $byNumber;
        }

        return $this->visible($tenantId)
            ->where('supplier_ddt_number', $code)
            ->orderByDesc('submitted_at')
            ->limit(10)
            ->get()
            ->sortByDesc(fn (Asn $asn): int => $this->isReceivable($asn) ? 1 : 0)
            ->first();
    }

    /**
     * What the warehouse needs to receive the notice, or only the pallet or box with the given SSCC.
     *
     * @return array<string, mixed>
     */
    public function prefill(Asn $asn, ?string $sscc = null): array
    {
        $asn->loadMissing(['lines', 'logisticUnits.unitLines', 'purchaseOrder']);
        $code = $sscc !== null && $sscc !== '' ? Sscc::normalize($sscc) : null;
        $unit = $code !== null ? $asn->logisticUnits->firstWhere('sscc', $code) : null;

        if ($code !== null && $unit === null) {
            throw OrderCollaborationException::because('asn_sscc_not_on_notice', ['sscc' => $code], 404);
        }

        $packed = $unit === null ? null : $unit->unitLines->pluck('quantity', 'asn_line_id');
        $lines = [];

        foreach ($asn->lines as $line) {
            $expected = $packed === null
                ? Decimal::max('0', Decimal::sub((string) $line->quantity_shipped, (string) $line->quantity_received, 4), 4)
                : Decimal::of((string) ($packed->get($line->id) ?? '0'), 4);

            if (! Decimal::isPositive($expected)) {
                continue;
            }

            $lines[] = [
                'asn_line_id' => (string) $line->id,
                'line_number' => (int) $line->line_number,
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'stock_item_id' => $line->stock_item_id,
                'sku' => $line->item_sku,
                'description' => $line->description,
                'uom' => $line->uom,
                'quantity_shipped' => (string) $line->quantity_shipped,
                'quantity_received' => (string) $line->quantity_received,
                'quantity_expected' => $expected,
                'lot_number' => $line->supplier_lot_number,
                'production_date' => $line->production_date?->toDateString(),
                'expiration_date' => $line->lot_expiry_date?->toDateString(),
            ];
        }

        return [
            'asn' => [
                'id' => (string) $asn->id,
                'asn_number' => (string) $asn->asn_number,
                'status' => $asn->status->value,
                'supplier_ddt_number' => (string) $asn->supplier_ddt_number,
                'supplier_ddt_date' => $asn->supplier_ddt_date?->toDateString(),
                'expected_arrival_date' => $asn->expected_arrival_date?->toDateString(),
                'carrier_name' => $asn->carrier_name,
                'tracking_number' => $asn->tracking_number,
            ],
            'purchase_order' => [
                'id' => (string) $asn->purchase_order_id,
                'order_number' => (string) data_get($asn, 'purchaseOrder.order_number', ''),
                'status' => (string) data_get($asn, 'purchaseOrder.status', ''),
            ],
            'supplier_id' => (string) $asn->supplier_id,
            'receivable' => $this->isReceivable($asn),
            'logistic_unit' => $unit === null ? null : ['sscc' => (string) $unit->sscc, 'unit_type' => (string) $unit->unit_type],
            'logistic_units' => $asn->logisticUnits->map(static fn (AsnLogisticUnit $item): array => [
                'sscc' => (string) $item->sscc,
                'unit_type' => (string) $item->unit_type,
                'gross_weight_kg' => $item->gross_weight_kg,
                'lines' => $item->unitLines->map(static fn ($link): array => ['asn_line_id' => (string) $link->asn_line_id, 'quantity' => (string) $link->quantity])->values()->all(),
            ])->values()->all(),
            'lines' => $lines,
            'receipt' => [
                'purchase_order_id' => (string) $asn->purchase_order_id,
                'supplier_delivery_note_ref' => (string) $asn->supplier_ddt_number,
                'lines' => array_map(static fn (array $line): array => [
                    'purchase_order_line_id' => $line['purchase_order_line_id'],
                    'quantity_received' => $line['quantity_expected'],
                    'lot_number' => $line['lot_number'],
                    'expiration_date' => $line['expiration_date'],
                ], $lines),
            ],
        ];
    }

    /**
     * The warehouse starts receiving the notice.
     *
     * @throws OrderCollaborationException
     */
    public function startReceiving(Asn $asn): Asn
    {
        return DB::transaction(function () use ($asn): Asn {
            $locked = Asn::query()->whereKey($asn->id)->lockForUpdate()->firstOrFail();

            if ($locked->status === AsnStatus::Receiving) {
                return $locked;
            }

            if (! $locked->status->canTransitionTo(AsnStatus::Receiving)) {
                throw OrderCollaborationException::because('asn_not_receivable', ['status' => $locked->status->value]);
            }

            $locked->update(['status' => AsnStatus::Receiving->value, 'receiving_started_at' => now()]);
            $this->ledger->record('SUPPLIER_ASN_RECEIVING_STARTED', $locked, ['asn_number' => $locked->asn_number]);

            return $locked;
        });
    }

    /**
     * Books the quantities of a posted goods receipt on the notice (explicit alternative to the event listener).
     *
     * @throws OrderCollaborationException when the receipt is not of the order of the notice or matches none of its lines
     */
    public function applyPostedReceipt(Asn $asn, string $receiptId): Asn
    {
        $receipt = PurchaseReceipt::query()->with('lines')->where('tenant_id', $asn->tenant_id)->findOrFail($receiptId);

        if ((string) $receipt->purchase_order_id !== (string) $asn->purchase_order_id) {
            throw OrderCollaborationException::because('asn_receipt_not_matching');
        }

        $applied = $this->applyReceipt($asn, $receipt->lines->map(static fn (PurchaseReceiptLine $line): array => [
            'purchase_order_line_id' => (string) $line->purchase_order_line_id,
            'quantity' => (string) $line->quantity_received,
            'lot_number' => $line->lot_number,
        ])->all(), (string) $receipt->id);

        if ($applied === null) {
            throw OrderCollaborationException::because('asn_receipt_not_matching');
        }

        return $applied;
    }

    /**
     * Listener of the goods receipts: a receipt that quotes the supplier delivery note (or the notice number) of an announced
     * shipment moves that notice forward. Receipts without a matching reference are left alone: nothing is guessed.
     */
    public function handle(GoodsReceivedEvent $event): void
    {
        $reference = trim($event->supplierDeliveryNoteRef);

        if ($reference === '') {
            return;
        }

        try {
            $candidates = Asn::query()
                ->where('tenant_id', $event->tenantId)
                ->where('purchase_order_id', $event->purchaseOrderId)
                ->whereIn('status', [AsnStatus::Submitted->value, AsnStatus::Receiving->value])
                ->get()
                ->filter(static fn (Asn $asn): bool => strcasecmp((string) $asn->supplier_ddt_number, $reference) === 0 || strcasecmp((string) $asn->asn_number, $reference) === 0);

            foreach ($candidates as $asn) {
                $this->applyReceipt($asn, array_map(static fn (array $line): array => [
                    'purchase_order_line_id' => (string) $line['purchase_order_line_id'],
                    'quantity' => (string) $line['quantity_received'],
                    'lot_number' => $line['lot_number'] ?? null,
                ], $event->receivedLines), $event->receiptId);
            }
        } catch (Throwable $exception) {
            // A shipping notice must never block a goods receipt.
            report($exception);
        }
    }

    /**
     * Allocates received quantities to the lines of the notice (the line of the same lot first, then in line order) and
     * moves the notice to RECEIVING or RECEIVED.
     *
     * @param  list<array{purchase_order_line_id: string, quantity: string, lot_number?: ?string}>  $received
     * @return Asn|null the notice, or null when nothing of the receipt belongs to it
     *
     * @throws OrderCollaborationException when the notice is not in a receivable status
     */
    public function applyReceipt(Asn $asn, array $received, ?string $receiptId): ?Asn
    {
        return DB::transaction(function () use ($asn, $received, $receiptId): ?Asn {
            $locked = Asn::query()->whereKey($asn->id)->lockForUpdate()->firstOrFail();

            if (! in_array($locked->status, AsnStatus::inTransit(), true)) {
                throw OrderCollaborationException::because('asn_not_receivable', ['status' => $locked->status->value]);
            }

            /** @var Collection<int, AsnLine> $lines */
            $lines = AsnLine::query()->where('asn_id', $locked->id)->orderBy('line_number')->lockForUpdate()->get();
            $applied = false;

            foreach ($received as $entry) {
                $remaining = Decimal::of($entry['quantity'], 4);
                $lot = isset($entry['lot_number']) ? mb_strtolower(trim((string) $entry['lot_number'])) : '';

                $candidates = $lines
                    ->filter(static fn (AsnLine $line): bool => (string) $line->purchase_order_line_id === $entry['purchase_order_line_id'])
                    ->sortBy(static fn (AsnLine $line): int => $lot !== '' && mb_strtolower((string) $line->supplier_lot_number) === $lot ? 0 : 1);

                foreach ($candidates as $line) {
                    if (! Decimal::isPositive($remaining)) {
                        break;
                    }

                    $room = Decimal::sub((string) $line->quantity_shipped, (string) $line->quantity_received, 4);

                    if (! Decimal::isPositive($room)) {
                        continue;
                    }

                    $take = Decimal::min($room, $remaining, 4);
                    $line->update(['quantity_received' => Decimal::add((string) $line->quantity_received, $take, 4)]);
                    $remaining = Decimal::sub($remaining, $take, 4);
                    $applied = true;
                }
            }

            if (! $applied) {
                return null;
            }

            $complete = $lines->every(static fn (AsnLine $line): bool => Decimal::cmp((string) $line->quantity_received, (string) $line->quantity_shipped, 4) >= 0);
            $locked->update([
                'status' => ($complete ? AsnStatus::Received : AsnStatus::Receiving)->value,
                'receiving_started_at' => $locked->receiving_started_at ?? now(),
                'received_at' => $complete ? now() : null,
                'last_purchase_receipt_id' => $receiptId ?? $locked->last_purchase_receipt_id,
            ]);
            $this->ledger->record($complete ? 'SUPPLIER_ASN_RECEIVED' : 'SUPPLIER_ASN_PARTIALLY_RECEIVED', $locked, ['asn_number' => $locked->asn_number, 'purchase_receipt_id' => $receiptId]);

            return $locked;
        });
    }

    public function isReceivable(Asn $asn): bool
    {
        return in_array($asn->status, AsnStatus::inTransit(), true);
    }

    /**
     * @return Builder<Asn>
     */
    private function visible(string $tenantId): Builder
    {
        return Asn::query()->where('tenant_id', $tenantId)->where('status', '!=', AsnStatus::Draft->value);
    }
}
