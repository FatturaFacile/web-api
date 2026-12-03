<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Illuminate\Support\Collection;
use Modules\Procurement\Contracts\PurchaseBudgetCommitmentInterface;
use Modules\Procurement\Contracts\SpendControlInterface;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderConfirmation;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\SupplierContract;
use Modules\Procurement\Models\SupplierContractLine;
use Modules\Procurement\Services\ProcurementAuditLedgerService;
use Modules\Procurement\Services\ProcurementService;
use Modules\Procurement\Services\PurchasePricingService;
use Modules\Procurement\Services\SupplierConfirmationService;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Exceptions\OrderCollaborationException;
use Modules\SupplierPortal\Models\OrderChangeProposal;
use Modules\SupplierPortal\Models\OrderChangeProposalLine;

/**
 * Applies an approved change proposal to the purchase order, through the services of the procurement module so that
 * everything that depends on the order stays right: the supplier confirmation (with its variances against the order as it
 * was, the promised dates that MRP and the linked sales order read), the line and order totals, the framework agreement
 * consumption, the budget spend lock and the budget commitment. Call it inside the transaction of the approval.
 */
final readonly class PurchaseOrderAmendmentService
{
    public function __construct(
        private SupplierConfirmationService $confirmations,
        private PurchasePricingService $pricing,
        private PurchaseBudgetCommitmentInterface $budget,
        private SpendControlInterface $spendControl,
        private ProcurementAuditLedgerService $auditLedger,
    ) {}

    /**
     * @return PurchaseOrderConfirmation|null the confirmation written (none for an order already partially received, which
     *                                        the procurement module no longer lets the supplier confirm)
     *
     * @throws OrderCollaborationException when the order or its lines changed since the proposal, or a quantity is not allowed
     */
    public function apply(PurchaseOrder $order, OrderChangeProposal $proposal, ?string $actorId): ?PurchaseOrderConfirmation
    {
        $locked = PurchaseOrder::query()->whereKey($order->id)->lockForUpdate()->firstOrFail();
        $status = (string) $locked->status;

        if (! in_array($status, OrderWorkspaceService::CollaborationStatuses, true)) {
            throw OrderCollaborationException::because('order_status_not_allowed', ['status' => $status]);
        }

        $before = ['status' => $status, 'total_net' => $locked->total_net, 'total_gross' => $locked->total_gross];
        $lines = PurchaseOrderLine::query()->where('purchase_order_id', $locked->id)->lockForUpdate()->get()->keyBy(static fn (PurchaseOrderLine $line): string => (string) $line->id);
        $changes = $proposal->lines()->get()->keyBy(static fn (OrderChangeProposalLine $line): string => (string) $line->purchase_order_line_id);

        $this->assertStillApplicable($lines, $changes);

        $confirmation = $status === 'partially_received' ? null : $this->confirmations->record($locked, [
            'confirmation_number' => sprintf('%s/R%d', $locked->order_number, PurchaseOrderConfirmation::query()->where('purchase_order_id', $locked->id)->count() + 1),
            'confirmed_at' => now()->toDateString(),
            'notes' => $proposal->header_note,
            'lines' => $changes->map(static fn (OrderChangeProposalLine $change): array => [
                'purchase_order_line_id' => (string) $change->purchase_order_line_id,
                'confirmed_quantity' => (string) ($change->proposed_quantity ?? $change->original_quantity),
                'confirmed_unit_price' => (string) ($change->proposed_unit_price ?? $change->original_unit_price),
                'confirmed_delivery_date' => ($change->proposed_delivery_date ?? $change->original_delivery_date)?->toDateString(),
                'variance_reason' => $change->note,
            ])->values()->all(),
        ], $actorId);

        $locked->refresh();
        $contractDelta = '0.00';
        $linesChanged = 0;
        $closedChanged = false;

        foreach ($changes as $lineId => $change) {
            if (! $change->hasChange()) {
                continue;
            }

            $result = $this->applyLine($lines->get($lineId), $change);
            $contractDelta = Decimal::add($contractDelta, $result['net_delta'], 2);
            $closedChanged = $closedChanged || $result['closed_changed'];
            $linesChanged++;
        }

        $this->adjustContract($locked, $contractDelta);
        $totals = $this->refreshTotals($locked);
        $locked->refresh();

        if (Decimal::cmp($totals['gross'], Decimal::of($before['total_gross'] ?? '0', 2), 2) > 0) {
            $this->spendControl->check($locked, SpendControlInterface::StageApprove);
        }

        if ($locked->is_budget_encumbered && Decimal::cmp($totals['gross'], Decimal::of($before['total_gross'] ?? '0', 2), 2) !== 0) {
            $this->budget->releaseBudget($locked);
            $this->budget->encumberBudget($locked->refresh());
        }

        if ($status === 'partially_received' && $closedChanged && ! PurchaseOrderLine::query()->where('purchase_order_id', $locked->id)->where('is_closed', false)->exists()) {
            app(ProcurementService::class)->refreshReceivingStatus($locked->refresh());
        }

        $this->auditLedger->record(
            action: 'PURCHASE_ORDER_AMENDED_FROM_SUPPLIER_PROPOSAL',
            model: $locked,
            payloadBefore: $before,
            payloadAfter: ['proposal_id' => (string) $proposal->id, 'total_net' => $totals['net'], 'total_gross' => $totals['gross'], 'lines_changed' => $linesChanged],
        );

        return $confirmation;
    }

    /**
     * The order lines must still be what the supplier saw, and no quantity may drop below what was received.
     *
     * @param  Collection<string, PurchaseOrderLine>  $lines
     * @param  Collection<string, OrderChangeProposalLine>  $changes
     */
    private function assertStillApplicable(Collection $lines, Collection $changes): void
    {
        foreach ($changes as $lineId => $change) {
            $line = $lines->get($lineId);

            if ($line === null
                || Decimal::cmp((string) $line->quantity_ordered, (string) $change->original_quantity, 4) !== 0
                || Decimal::cmp((string) $line->unit_price, (string) $change->original_unit_price, 4) !== 0) {
                throw OrderCollaborationException::because('proposal_stale');
            }

            $quantity = Decimal::of($change->proposed_quantity ?? $line->quantity_ordered, 4);

            if (Decimal::cmp($quantity, (string) $line->quantity_received, 4) < 0) {
                throw OrderCollaborationException::because('proposal_quantity_below_received', ['line' => $line->line_number, 'received' => (string) $line->quantity_received]);
            }
        }
    }

    /**
     * @return array{net_delta: string, closed_changed: bool}
     */
    private function applyLine(PurchaseOrderLine $line, OrderChangeProposalLine $change): array
    {
        $oldQuantity = Decimal::of((string) $line->quantity_ordered, 4);
        $oldPrice = Decimal::of((string) $line->unit_price, 4);
        $oldNet = Decimal::of((string) $line->line_net_amount, 2);
        $quantity = Decimal::of($change->proposed_quantity ?? $oldQuantity, 4);
        $price = Decimal::of($change->proposed_unit_price ?? $oldPrice, 4);
        $quantityChanged = Decimal::cmp($quantity, $oldQuantity, 4) !== 0;
        $priceChanged = Decimal::cmp($price, $oldPrice, 4) !== 0;
        $attributes = [];
        $netDelta = '0.00';
        $closedChanged = false;

        if ($quantityChanged || $priceChanged) {
            $net = Decimal::mul($quantity, $price, 2);
            $tax = Decimal::round(bcdiv(bcmul($net, Decimal::of((string) $line->tax_rate, 2), 8), '100', 8), 2);
            $netDelta = Decimal::sub($net, $oldNet, 2);
            $attributes = [
                'quantity_ordered' => $quantity,
                'quantity_base_ordered' => $this->pricing->toBase($quantity, (string) $line->uom_conversion_factor),
                'unit_price' => $price,
                'line_net_amount' => $net,
                'line_tax_amount' => $tax,
                'line_total_amount' => Decimal::add($net, $tax, 2),
            ];
        }

        if ($priceChanged && is_array($line->discount_cascade) && $line->discount_cascade !== []) {
            // The supplier proposes the net price of the line; the list price it derives from follows the discount cascade.
            $attributes['list_unit_price'] = Decimal::div($price, $this->pricing->cascadeFactor($this->pricing->normalizeCascade($line->discount_cascade)), 4);
        }

        if ($quantityChanged) {
            $received = Decimal::of((string) $line->quantity_received, 4);
            $closed = Decimal::isPositive($received) && Decimal::cmp($received, Decimal::sub($quantity, (string) $line->quantity_cancelled, 4), 4) >= 0;
            $closedChanged = $closed !== (bool) $line->is_closed;
            $attributes['is_closed'] = $closed;
        }

        if ($change->proposed_delivery_date !== null) {
            $attributes['expected_delivery_date'] = $change->proposed_delivery_date->toDateString();
        }

        if ($attributes !== []) {
            $line->update($attributes);
        }

        if ($quantityChanged && $line->supplier_contract_line_id !== null) {
            $contractLine = SupplierContractLine::query()->whereKey($line->supplier_contract_line_id)->lockForUpdate()->first();
            $contractLine?->update(['released_quantity' => Decimal::max('0', Decimal::add((string) $contractLine->released_quantity, Decimal::sub($quantity, $oldQuantity, 4), 4), 4)]);
        }

        return ['net_delta' => $netDelta, 'closed_changed' => $closedChanged];
    }

    /**
     * The framework agreement of the order follows the new net amount.
     *
     * @throws OrderCollaborationException when the order would exceed the amount committed in the agreement
     */
    private function adjustContract(PurchaseOrder $order, string $delta): void
    {
        if ($order->supplier_contract_id === null || Decimal::cmp($delta, '0', 2) === 0) {
            return;
        }

        $contract = SupplierContract::query()->whereKey($order->supplier_contract_id)->lockForUpdate()->first();

        if ($contract === null) {
            return;
        }

        $consumed = Decimal::max('0', Decimal::add((string) $contract->consumed_amount, $delta, 2), 2);

        if (Decimal::cmp($delta, '0', 2) > 0 && Decimal::isPositive((string) $contract->total_committed_amount) && Decimal::cmp($consumed, (string) $contract->total_committed_amount, 2) > 0) {
            throw OrderCollaborationException::because('contract_exceeded');
        }

        $contract->update(['consumed_amount' => $consumed]);
    }

    /**
     * Header totals from the lines, and the promised date (read by MRP and the delivery reminders) from the latest line date.
     *
     * @return array{net: string, tax: string, gross: string}
     */
    private function refreshTotals(PurchaseOrder $order): array
    {
        $net = '0.00';
        $tax = '0.00';
        $latest = null;

        foreach (PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->get() as $line) {
            $net = Decimal::add($net, (string) $line->line_net_amount, 2);
            $tax = Decimal::add($tax, (string) $line->line_tax_amount, 2);
            $date = $line->expected_delivery_date?->toDateString();
            $latest = $date !== null && ($latest === null || $date > $latest) ? $date : $latest;
        }

        $gross = Decimal::add($net, $tax, 2);
        $update = ['net_amount' => $net, 'tax_amount' => $tax, 'total_amount' => $gross, 'total_net' => $net, 'total_tax' => $tax, 'total_gross' => $gross];

        if ($latest !== null) {
            $update['promised_delivery_date'] = $latest;
            $update['delivery_due_date'] = $latest;
        }

        $order->update($update);

        return ['net' => $net, 'tax' => $tax, 'gross' => $gross];
    }
}
