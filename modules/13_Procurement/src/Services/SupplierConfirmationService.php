<?php

declare(strict_types=1);

namespace Modules\Procurement\Services;

use App\Enums\PurchaseOrderStatus;
use App\Models\User;
use Carbon\CarbonImmutable;
use Enterprise\EventBus\Services\EventDispatcher;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Notification;
use Modules\Procurement\Enums\ConfirmationReviewStatus;
use Modules\Procurement\Events\PurchaseOrderMilestoneEvent;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderConfirmation;
use Modules\Procurement\Models\PurchaseOrderConfirmationLine;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Notifications\ConfirmationRejectedNotification;
use Modules\Procurement\Support\Decimal;
use Throwable;

/**
 * Records the order confirmation of the supplier: its number, the confirmed quantities, prices and delivery dates, and
 * the variances against the order. A confirmation within the tolerance of the supplier is accepted automatically; one
 * beyond it (any quantity variance, or a price variance above the tolerance) waits for a buyer: the order keeps its
 * state, its dates and its prices until the confirmation is approved. Once applied, the promised dates reach MRP (it
 * reads `purchase_orders.delivery_due_date`) and the linked sales order, so availability and delivery promises follow
 * the supplier.
 */
final readonly class SupplierConfirmationService
{
    /** States of an order in which a confirmation can still be reviewed. */
    private const array ReviewableStatuses = [
        PurchaseOrderStatus::Approved,
        PurchaseOrderStatus::Sent,
        PurchaseOrderStatus::Confirmed,
        PurchaseOrderStatus::PartiallyReceived,
    ];

    public function __construct(
        private PurchasePricingService $pricing,
        private ProcurementAuditLedgerService $auditLedger,
        private EventDispatcher $dispatcher,
    ) {}

    /**
     * @param  array{confirmation_number: string, confirmed_at?: string|null, confirmed_delivery_date?: string|null, notes?: string|null, lines?: array<int, array<string, mixed>>}  $data
     *
     * @throws ProcurementRuleViolation when the order cannot be confirmed or a line is not part of it
     */
    public function record(PurchaseOrder $order, array $data, ?string $actorId = null): PurchaseOrderConfirmation
    {
        return DB::transaction(function () use ($order, $data, $actorId): PurchaseOrderConfirmation {
            $locked = PurchaseOrder::query()->whereKey($order->id)->lockForUpdate()->firstOrFail();
            $from = (string) $locked->status;

            if (! in_array($from, [PurchaseOrderStatus::Approved->value, PurchaseOrderStatus::Sent->value, PurchaseOrderStatus::Confirmed->value], true)) {
                throw new ProcurementRuleViolation("An order in status {$from} cannot be confirmed by the supplier.", 'status');
            }

            $supplier = Supplier::query()->findOrFail($locked->supplier_id);
            $tolerance = Decimal::of($supplier->price_tolerance_percent ?? '0', 4);
            $orderLines = PurchaseOrderLine::query()->where('purchase_order_id', $locked->id)->get()->keyBy(static fn (PurchaseOrderLine $line): string => (string) $line->id);
            $given = [];

            foreach (array_values($data['lines'] ?? []) as $index => $line) {
                $lineId = (string) ($line['purchase_order_line_id'] ?? '');

                if (! $orderLines->has($lineId)) {
                    throw new ProcurementRuleViolation('Line '.($index + 1).' does not belong to the purchase order.', "lines.{$index}.purchase_order_line_id");
                }

                $given[$lineId] = $line;
            }

            // A newer confirmation replaces the ones still waiting for a review: only one answer of the supplier is current.
            $this->supersedePending($locked, (string) $data['confirmation_number'], $actorId);

            $confirmation = PurchaseOrderConfirmation::create([
                'tenant_id' => $locked->tenant_id,
                'purchase_order_id' => $locked->id,
                'confirmation_number' => $data['confirmation_number'],
                'confirmed_at' => $data['confirmed_at'] ?? now()->toDateString(),
                'confirmed_by' => $actorId,
                'notes' => $data['notes'] ?? null,
                'review_status' => ConfirmationReviewStatus::AutoAccepted->value,
            ]);

            $priceTotal = '0.00';
            $quantityTotal = '0.0000';
            $variance = false;
            $review = false;
            $promised = null;

            foreach ($orderLines as $lineId => $orderLine) {
                $input = $given[$lineId] ?? [];
                $quantity = Decimal::of($input['confirmed_quantity'] ?? $orderLine->quantity_ordered, 4);
                $price = Decimal::of($input['confirmed_unit_price'] ?? $orderLine->unit_price, 4);
                $date = $input['confirmed_delivery_date'] ?? $data['confirmed_delivery_date'] ?? ($orderLine->expected_delivery_date ?? $locked->expected_delivery_date)?->toDateString();
                $requested = ($orderLine->expected_delivery_date ?? $locked->expected_delivery_date)?->toDateString();

                $quantityVariance = Decimal::sub($quantity, (string) $orderLine->quantity_ordered, 4);
                $priceVariance = Decimal::sub($price, (string) $orderLine->unit_price, 4);
                $pricePercent = Decimal::isPositive((string) $orderLine->unit_price) ? Decimal::round(bcmul(bcdiv($priceVariance, (string) $orderLine->unit_price, 10), '100', 10), 4) : '0.0000';
                $totalVariance = Decimal::round(bcmul($priceVariance, $quantity, 6), 2);
                $delay = $date !== null && $requested !== null ? (int) CarbonImmutable::parse($requested)->startOfDay()->diffInDays(CarbonImmutable::parse($date)->startOfDay(), false) : 0;

                $lineVariance = Decimal::cmp($quantityVariance, '0', 4) !== 0 || Decimal::cmp($priceVariance, '0', 4) !== 0 || $delay > 0;
                $lineReview = Decimal::cmp($quantityVariance, '0', 4) !== 0 || Decimal::cmp(Decimal::abs($pricePercent, 4), $tolerance, 4) > 0;

                PurchaseOrderConfirmationLine::create([
                    'tenant_id' => $locked->tenant_id,
                    'purchase_order_confirmation_id' => $confirmation->id,
                    'purchase_order_line_id' => $orderLine->id,
                    'ordered_quantity' => $orderLine->quantity_ordered,
                    'confirmed_quantity' => $quantity,
                    'ordered_unit_price' => $orderLine->unit_price,
                    'confirmed_unit_price' => $price,
                    'requested_delivery_date' => $requested,
                    'confirmed_delivery_date' => $date,
                    'quantity_variance' => $quantityVariance,
                    'quantity_variance_base' => $this->pricing->toBase($quantityVariance, (string) $orderLine->uom_conversion_factor),
                    'price_variance' => $priceVariance,
                    'price_variance_percent' => $pricePercent,
                    'line_total_variance' => $totalVariance,
                    'delivery_delay_days' => $delay,
                    'variance_reason' => $input['variance_reason'] ?? null,
                ]);

                $priceTotal = Decimal::add($priceTotal, $totalVariance, 2);
                $quantityTotal = Decimal::add($quantityTotal, $quantityVariance, 4);
                $variance = $variance || $lineVariance;
                $review = $review || $lineReview;
                $promised = $date !== null && ($promised === null || $date > $promised) ? $date : $promised;
            }

            $confirmation->update([
                'has_variance' => $variance,
                'requires_review' => $review,
                'price_variance_total' => $priceTotal,
                'quantity_variance_total' => $quantityTotal,
                'promised_delivery_date' => $promised,
                'review_status' => ($review ? ConfirmationReviewStatus::Pending : ConfirmationReviewStatus::AutoAccepted)->value,
            ]);

            if ($review) {
                $this->auditLedger->record(action: 'PURCHASE_ORDER_CONFIRMATION_PENDING_REVIEW', model: $locked, payloadBefore: ['status' => $from], payloadAfter: ['confirmation_number' => $data['confirmation_number'], 'promised_delivery_date' => $promised, 'price_variance_total' => $priceTotal, 'quantity_variance_total' => $quantityTotal]);

                $this->dispatcher->publishAndDispatch(new PurchaseOrderMilestoneEvent(
                    name: PurchaseOrderMilestoneEvent::ConfirmationPendingReview,
                    purchaseOrderId: (string) $locked->id,
                    poNumber: (string) ($locked->po_number ?? $locked->order_number),
                    tenantId: (string) $locked->tenant_id,
                    companyId: (string) ($locked->company_id ?? $locked->tenant_id),
                    data: ['confirmation_id' => (string) $confirmation->id, 'confirmation_number' => $data['confirmation_number'], 'promised_delivery_date' => $promised],
                ));
            } else {
                $confirmation->update(['applied_at' => now()]);
                $this->apply($locked, $confirmation, false, $from);
            }

            return $confirmation->fresh(['lines']) ?? $confirmation;
        });
    }

    /**
     * Approves a confirmation that waited for review: its quantities and promised dates reach the order and, when asked,
     * the confirmed prices replace the prices of the order lines.
     *
     * @throws ProcurementRuleViolation when the confirmation is not pending or the order no longer accepts it
     */
    public function approve(PurchaseOrderConfirmation $confirmation, bool $applyPrice, ?string $notes, ?string $actorId = null): PurchaseOrderConfirmation
    {
        return DB::transaction(function () use ($confirmation, $applyPrice, $notes, $actorId): PurchaseOrderConfirmation {
            [$locked, $order] = $this->lockPending($confirmation);
            $from = (string) $order->status;

            if (! in_array(PurchaseOrderStatus::from($from), self::ReviewableStatuses, true)) {
                throw new ProcurementRuleViolation("An order in status {$from} no longer accepts a supplier confirmation.", 'status');
            }

            $locked->update([
                'review_status' => ConfirmationReviewStatus::Approved->value,
                'reviewed_by' => $actorId,
                'reviewed_at' => now(),
                'review_notes' => $notes,
                'price_applied' => $applyPrice,
                'applied_at' => now(),
            ]);

            $this->apply($order, $locked, $applyPrice, $from);

            $this->auditLedger->record(action: 'PURCHASE_ORDER_CONFIRMATION_APPROVED', model: $order, payloadBefore: ['status' => $from], payloadAfter: ['confirmation_number' => $locked->confirmation_number, 'price_applied' => $applyPrice, 'reviewed_by' => $actorId]);

            return $locked->fresh(['lines']) ?? $locked;
        });
    }

    /**
     * Rejects a confirmation that waited for review: the order keeps its dates and prices and the buyer is told why.
     *
     * @throws ProcurementRuleViolation when the confirmation is not pending
     */
    public function reject(PurchaseOrderConfirmation $confirmation, string $reason, ?string $actorId = null): PurchaseOrderConfirmation
    {
        $rejected = DB::transaction(function () use ($confirmation, $reason, $actorId): PurchaseOrderConfirmation {
            [$locked, $order] = $this->lockPending($confirmation);

            $locked->update([
                'review_status' => ConfirmationReviewStatus::Rejected->value,
                'reviewed_by' => $actorId,
                'reviewed_at' => now(),
                'rejection_reason' => $reason,
            ]);

            $this->auditLedger->record(action: 'PURCHASE_ORDER_CONFIRMATION_REJECTED', model: $order, payloadBefore: ['status' => (string) $order->status], payloadAfter: ['confirmation_number' => $locked->confirmation_number, 'reason' => $reason, 'reviewed_by' => $actorId]);

            $this->dispatcher->publishAndDispatch(new PurchaseOrderMilestoneEvent(
                name: PurchaseOrderMilestoneEvent::ConfirmationRejected,
                purchaseOrderId: (string) $order->id,
                poNumber: (string) ($order->po_number ?? $order->order_number),
                tenantId: (string) $order->tenant_id,
                companyId: (string) ($order->company_id ?? $order->tenant_id),
                data: ['confirmation_id' => (string) $locked->id, 'confirmation_number' => $locked->confirmation_number, 'reason' => $reason],
            ));

            return $locked->fresh(['lines']) ?? $locked;
        });

        $this->notifyBuyer($rejected, $reason);

        return $rejected;
    }

    /**
     * Locks the confirmation and its order and checks the confirmation still waits for a review.
     *
     * @return array{0: PurchaseOrderConfirmation, 1: PurchaseOrder}
     */
    private function lockPending(PurchaseOrderConfirmation $confirmation): array
    {
        $order = PurchaseOrder::query()->whereKey($confirmation->purchase_order_id)->lockForUpdate()->firstOrFail();
        $locked = PurchaseOrderConfirmation::query()->whereKey($confirmation->id)->lockForUpdate()->firstOrFail();

        if ($locked->review_status !== ConfirmationReviewStatus::Pending) {
            throw new ProcurementRuleViolation('Only a confirmation waiting for review can be approved or rejected.', 'review_status');
        }

        return [$locked, $order];
    }

    /**
     * Moves the confirmed quantities and dates (and, when asked, the prices) to the order, and the promised date to MRP
     * and to the linked sales order.
     */
    private function apply(PurchaseOrder $order, PurchaseOrderConfirmation $confirmation, bool $applyPrice, string $from): void
    {
        $lines = PurchaseOrderConfirmationLine::query()->where('purchase_order_confirmation_id', $confirmation->id)->get();
        $orderLines = PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->get()->keyBy(static fn (PurchaseOrderLine $line): string => (string) $line->id);
        $promised = null;
        $repriced = false;

        foreach ($lines as $line) {
            $orderLine = $orderLines->get((string) $line->purchase_order_line_id);

            if ($orderLine === null) {
                continue;
            }

            $date = $line->confirmed_delivery_date?->toDateString();

            $orderLine->update([
                'quantity_confirmed' => $line->confirmed_quantity,
                'confirmed_delivery_date' => $date,
                'promised_delivery_date' => $date,
            ]);

            if ($applyPrice && Decimal::cmp((string) $line->confirmed_unit_price, (string) $orderLine->unit_price, 4) !== 0) {
                $this->reprice($orderLine, (string) $line->confirmed_unit_price);
                $repriced = true;
            }

            $promised = $date !== null && ($promised === null || $date > $promised) ? $date : $promised;
        }

        if ($repriced) {
            $this->recalculateTotals($order);
        }

        $confirmable = in_array($from, [PurchaseOrderStatus::Approved->value, PurchaseOrderStatus::Sent->value, PurchaseOrderStatus::Confirmed->value], true);

        $order->update([
            'status' => $confirmable ? PurchaseOrderStatus::Confirmed->value : $from,
            'supplier_confirmation_number' => $confirmation->confirmation_number,
            'confirmed_at' => now(),
            'promised_delivery_date' => $promised,
            // MRP and the delivery reminders read this date: it now is the date the supplier promised.
            'delivery_due_date' => $promised ?? $order->delivery_due_date,
        ]);

        $this->propagateToSalesOrder($order, $promised);

        $this->auditLedger->record(action: 'PURCHASE_ORDER_CONFIRMED', model: $order, payloadBefore: ['status' => $from], payloadAfter: ['confirmation_number' => $confirmation->confirmation_number, 'promised_delivery_date' => $promised, 'has_variance' => $confirmation->has_variance]);

        $this->dispatcher->publishAndDispatch(new PurchaseOrderMilestoneEvent(
            name: PurchaseOrderMilestoneEvent::Confirmed,
            purchaseOrderId: (string) $order->id,
            poNumber: (string) ($order->po_number ?? $order->order_number),
            tenantId: (string) $order->tenant_id,
            companyId: (string) ($order->company_id ?? $order->tenant_id),
            data: ['confirmation_number' => $confirmation->confirmation_number, 'promised_delivery_date' => $promised, 'has_variance' => $confirmation->has_variance, 'requires_review' => $confirmation->requires_review, 'review_status' => $confirmation->review_status->value, 'price_applied' => $applyPrice && $repriced, 'sales_order_id' => $order->sales_order_id],
        ));
    }

    /**
     * The confirmed price is the final net price of the line: the cascade of discounts of the order no longer applies.
     */
    private function reprice(PurchaseOrderLine $line, string $price): void
    {
        $net = Decimal::round(bcmul((string) $line->quantity_ordered, $price, 6), 2);
        $tax = Decimal::round(bcdiv(bcmul($net, Decimal::of($line->tax_rate ?? '0', 2), 8), '100', 8), 2);

        $line->update([
            'unit_price' => $price,
            'list_unit_price' => $price,
            'discount_cascade' => null,
            'discount_percent_effective' => '0',
            'line_net_amount' => $net,
            'line_tax_amount' => $tax,
            'line_total_amount' => Decimal::add($net, $tax, 2),
        ]);
    }

    private function recalculateTotals(PurchaseOrder $order): void
    {
        $net = '0.00';
        $tax = '0.00';

        foreach (PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->get() as $line) {
            $net = Decimal::add($net, (string) $line->line_net_amount, 2);
            $tax = Decimal::add($tax, (string) $line->line_tax_amount, 2);
        }

        $gross = Decimal::add($net, $tax, 2);

        $order->update([
            'net_amount' => $net,
            'total_net' => $net,
            'tax_amount' => $tax,
            'total_tax' => $tax,
            'total_amount' => $gross,
            'total_gross' => $gross,
        ]);
    }

    /**
     * The confirmations of the order still waiting for a review are replaced by the new one.
     */
    private function supersedePending(PurchaseOrder $order, string $newNumber, ?string $actorId): void
    {
        PurchaseOrderConfirmation::query()
            ->where('purchase_order_id', $order->id)
            ->where('review_status', ConfirmationReviewStatus::Pending->value)
            ->get()
            ->each(static function (PurchaseOrderConfirmation $pending) use ($newNumber, $actorId): void {
                $pending->update([
                    'review_status' => ConfirmationReviewStatus::Rejected->value,
                    'reviewed_by' => $actorId,
                    'reviewed_at' => now(),
                    'rejection_reason' => __('confirmation_review.superseded', ['number' => $newNumber]),
                ]);
            });
    }

    /**
     * The buyer who created the order learns that the confirmation was refused. A failed notification never undoes the
     * rejection.
     */
    private function notifyBuyer(PurchaseOrderConfirmation $confirmation, string $reason): void
    {
        try {
            $order = PurchaseOrder::query()->find($confirmation->purchase_order_id);
            $buyer = $order?->created_by !== null ? User::query()->find($order->created_by) : null;

            if ($order === null || $buyer === null) {
                return;
            }

            Notification::send($buyer, new ConfirmationRejectedNotification(
                purchaseOrderId: (string) $order->id,
                poNumber: (string) ($order->po_number ?? $order->order_number),
                confirmationId: (string) $confirmation->id,
                confirmationNumber: (string) $confirmation->confirmation_number,
                reason: $reason,
            ));
        } catch (Throwable $exception) {
            Log::warning('Rejected confirmation not notified.', ['confirmation_id' => (string) $confirmation->id, 'reason' => $exception->getMessage()]);
        }
    }

    /**
     * Linked sales orders (dropshipment) see the promised date as their confirmed delivery date.
     */
    private function propagateToSalesOrder(PurchaseOrder $order, ?string $promised): void
    {
        if ($order->sales_order_id === null || $promised === null) {
            return;
        }

        DB::table('sales_orders')
            ->where('id', $order->sales_order_id)
            ->where('tenant_id', $order->tenant_id)
            ->update(['confirmed_delivery_date' => $promised, 'updated_at' => now()]);
    }
}
