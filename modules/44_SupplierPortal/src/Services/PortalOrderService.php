<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Enums\PurchaseOrderStatus;
use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierConfirmationService;
use Modules\SupplierPortal\Models\PurchaseOrderAmendment;
use Modules\SupplierPortal\Models\PurchaseOrderAmendmentLine;

/**
 * Order confirmation from the portal: one-click acceptance of a purchase order and counter-proposals (quantity, price or
 * delivery date) that wait for the buyer. Both end in the supplier confirmation of the procurement module, so the promised
 * dates reach MRP and the linked sales orders the same way as a confirmation entered by the buyer.
 */
final readonly class PortalOrderService
{
    public const string AwaitingConfirmation = 'awaiting_confirmation';

    public const string AmendmentPending = 'amendment_pending';

    public const string Confirmed = 'confirmed';

    public const string AmendmentRejected = 'amendment_rejected';

    public function __construct(
        private SupplierSelfService $self,
        private SupplierConfirmationService $confirmations,
        private SupplierPortalLedger $ledger,
    ) {}

    /**
     * Where the order stands for the supplier: waiting for its confirmation, waiting for the buyer to decide on a
     * counter-proposal, confirmed, or confirmation refused by the buyer (the order is still open for acceptance).
     */
    public function confirmationState(PurchaseOrder $order): string
    {
        $latest = PurchaseOrderAmendment::query()->where('purchase_order_id', $order->id)->orderByDesc('requested_at')->orderByDesc('id')->first();

        return match (true) {
            $order->status === PurchaseOrderStatus::Cancelled->value => 'cancelled',
            $latest?->status === PurchaseOrderAmendment::Pending => self::AmendmentPending,
            $order->status !== PurchaseOrderStatus::Sent->value && $order->status !== PurchaseOrderStatus::Approved->value => self::Confirmed,
            $latest?->status === PurchaseOrderAmendment::Rejected => self::AmendmentRejected,
            default => self::AwaitingConfirmation,
        };
    }

    /**
     * One-click full acceptance, with the confirmation number of the supplier when it has one.
     *
     * @throws BusinessRuleException
     */
    public function accept(Supplier $supplier, string $orderId, ?string $confirmationNumber): PurchaseOrder
    {
        $order = $this->self->purchaseOrder($supplier, $orderId);

        if ($this->confirmationState($order) === self::AmendmentPending) {
            throw new BusinessRuleException('A counter-proposal on this order is waiting for the buyer; withdraw it before accepting.');
        }

        if (! in_array($order->status, [PurchaseOrderStatus::Sent->value, PurchaseOrderStatus::Approved->value], true)) {
            throw new BusinessRuleException('This order is not waiting for confirmation.');
        }

        $number = $confirmationNumber !== null && $confirmationNumber !== '' ? $confirmationNumber : 'PORTAL-'.$order->order_number;
        $confirmation = $this->confirmations->record($order, ['confirmation_number' => $number, 'notes' => 'Accepted in full by the supplier on the portal.']);
        $this->ledger->record('SUPPLIER_ORDER_ACCEPTED_FROM_PORTAL', $order, ['supplier_id' => $supplier->id, 'confirmation_id' => $confirmation->id]);

        return $order->refresh();
    }

    /**
     * A counter-proposal: a delivery date for the whole order and/or per line quantity, price and date.
     *
     * @param  array{reason: string, supplier_note?: ?string, proposed_delivery_date?: ?string, price_adjustment_note?: ?string, lines?: list<array{purchase_order_line_id: string, proposed_quantity?: numeric-string|float|int|null, proposed_unit_price?: numeric-string|float|int|null, proposed_delivery_date?: ?string, note?: ?string}>}  $data
     *
     * @throws BusinessRuleException
     */
    public function requestAmendment(Supplier $supplier, string $orderId, array $data): PurchaseOrderAmendment
    {
        return DB::transaction(function () use ($supplier, $orderId, $data): PurchaseOrderAmendment {
            $order = PurchaseOrder::query()->where('supplier_id', $supplier->id)->whereKey($orderId)->lockForUpdate()->firstOrFail();

            if (! in_array($order->status, [PurchaseOrderStatus::Sent->value, PurchaseOrderStatus::Approved->value, PurchaseOrderStatus::Confirmed->value], true)) {
                throw new BusinessRuleException('A counter-proposal cannot be made on an order in status '.$order->status.'.');
            }

            if (PurchaseOrderAmendment::query()->where('purchase_order_id', $order->id)->where('status', PurchaseOrderAmendment::Pending)->exists()) {
                throw new BusinessRuleException('A counter-proposal on this order is already waiting for the buyer.');
            }

            $lines = array_values($data['lines'] ?? []);
            $orderLines = PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->pluck('id')->map(static fn ($id): string => (string) $id)->all();

            foreach ($lines as $index => $line) {
                if (! in_array((string) $line['purchase_order_line_id'], $orderLines, true)) {
                    throw new BusinessRuleException('Line '.($index + 1).' does not belong to the purchase order.');
                }

                if (($line['proposed_quantity'] ?? null) === null && ($line['proposed_unit_price'] ?? null) === null && ($line['proposed_delivery_date'] ?? null) === null) {
                    throw new BusinessRuleException('Line '.($index + 1).' proposes nothing.');
                }
            }

            if ($lines === [] && ($data['proposed_delivery_date'] ?? null) === null && ($data['price_adjustment_note'] ?? null) === null) {
                throw new BusinessRuleException('A counter-proposal needs a proposed date, a line change or a price note.');
            }

            $amendment = PurchaseOrderAmendment::query()->create([
                'tenant_id' => $order->tenant_id,
                'supplier_id' => $supplier->id,
                'purchase_order_id' => $order->id,
                'status' => PurchaseOrderAmendment::Pending,
                'reason' => $data['reason'],
                'supplier_note' => $data['supplier_note'] ?? null,
                'proposed_delivery_date' => $data['proposed_delivery_date'] ?? null,
                'price_adjustment_note' => $data['price_adjustment_note'] ?? null,
                'requested_at' => now(),
            ]);

            foreach ($lines as $line) {
                PurchaseOrderAmendmentLine::query()->create([
                    'tenant_id' => $order->tenant_id,
                    'amendment_id' => $amendment->id,
                    'purchase_order_line_id' => $line['purchase_order_line_id'],
                    'proposed_quantity' => $line['proposed_quantity'] ?? null,
                    'proposed_unit_price' => $line['proposed_unit_price'] ?? null,
                    'proposed_delivery_date' => $line['proposed_delivery_date'] ?? null,
                    'note' => $line['note'] ?? null,
                ]);
            }

            $this->ledger->record('SUPPLIER_ORDER_AMENDMENT_REQUESTED', $amendment, ['supplier_id' => $supplier->id, 'purchase_order_id' => $order->id, 'lines' => count($lines)]);

            return $amendment->load('lines');
        });
    }

    /**
     * The supplier takes its counter-proposal back.
     *
     * @throws BusinessRuleException
     */
    public function withdraw(Supplier $supplier, string $amendmentId): PurchaseOrderAmendment
    {
        return DB::transaction(function () use ($supplier, $amendmentId): PurchaseOrderAmendment {
            $amendment = PurchaseOrderAmendment::query()->where('supplier_id', $supplier->id)->whereKey($amendmentId)->lockForUpdate()->firstOrFail();

            if ($amendment->status !== PurchaseOrderAmendment::Pending) {
                throw new BusinessRuleException('Only a counter-proposal that is still waiting can be withdrawn.');
            }

            $amendment->update(['status' => PurchaseOrderAmendment::Withdrawn]);
            $this->ledger->record('SUPPLIER_ORDER_AMENDMENT_WITHDRAWN', $amendment, ['supplier_id' => $supplier->id]);

            return $amendment->load('lines');
        });
    }

    /**
     * The buyer accepts the counter-proposal: the confirmation of the supplier is recorded with the proposed quantities,
     * prices and dates (the variances against the order are flagged for review by the procurement module).
     *
     * @throws BusinessRuleException
     */
    public function approve(PurchaseOrderAmendment $amendment, string $userId, ?string $note): PurchaseOrderAmendment
    {
        return DB::transaction(function () use ($amendment, $userId, $note): PurchaseOrderAmendment {
            $locked = PurchaseOrderAmendment::query()->whereKey($amendment->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== PurchaseOrderAmendment::Pending) {
                throw new BusinessRuleException('This counter-proposal was already decided or withdrawn.');
            }

            $order = PurchaseOrder::query()->whereKey($locked->purchase_order_id)->firstOrFail();
            $orderDate = $locked->proposed_delivery_date?->toDateString();
            $lines = $locked->lines()->get()->map(static fn (PurchaseOrderAmendmentLine $line): array => array_filter([
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'confirmed_quantity' => $line->proposed_quantity,
                'confirmed_unit_price' => $line->proposed_unit_price,
                'confirmed_delivery_date' => $line->proposed_delivery_date?->toDateString(),
                'variance_reason' => $locked->reason,
            ], static fn ($value): bool => $value !== null))->all();

            $confirmation = $this->confirmations->record($order, array_filter([
                'confirmation_number' => 'AMD-'.$order->order_number.'-'.now()->format('ymdHi'),
                'confirmed_delivery_date' => $orderDate,
                'notes' => trim('Counter-proposal approved. '.(string) $note),
                'lines' => $lines,
            ], static fn ($value): bool => $value !== null), $userId);

            $locked->update(['status' => PurchaseOrderAmendment::Approved, 'decided_by' => $userId, 'decided_at' => now(), 'decision_note' => $note, 'confirmation_id' => $confirmation->id]);
            $this->ledger->record('SUPPLIER_ORDER_AMENDMENT_APPROVED', $locked, ['purchase_order_id' => $order->id, 'confirmation_id' => $confirmation->id]);

            return $locked->load('lines');
        });
    }

    /**
     * The buyer refuses the counter-proposal; the order stays as it was.
     *
     * @throws BusinessRuleException
     */
    public function reject(PurchaseOrderAmendment $amendment, string $userId, string $note): PurchaseOrderAmendment
    {
        return DB::transaction(function () use ($amendment, $userId, $note): PurchaseOrderAmendment {
            $locked = PurchaseOrderAmendment::query()->whereKey($amendment->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== PurchaseOrderAmendment::Pending) {
                throw new BusinessRuleException('This counter-proposal was already decided or withdrawn.');
            }

            $locked->update(['status' => PurchaseOrderAmendment::Rejected, 'decided_by' => $userId, 'decided_at' => now(), 'decision_note' => $note]);
            $this->ledger->record('SUPPLIER_ORDER_AMENDMENT_REJECTED', $locked, ['purchase_order_id' => $locked->purchase_order_id]);

            return $locked->load('lines');
        });
    }
}
