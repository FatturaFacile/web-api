<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Enums\ProposalStatus;
use Modules\SupplierPortal\Exceptions\OrderCollaborationException;
use Modules\SupplierPortal\Models\OrderChangeProposal;
use Modules\SupplierPortal\Models\OrderChangeProposalLine;
use Modules\SupplierPortal\Support\ProposalVariance;

/**
 * Change proposals of the suppliers on their purchase orders: the supplier proposes a quantity, a unit price and/or a
 * delivery date per line (one open proposal per order at a time) and the buyer approves it, which applies it to the order
 * through the procurement services, or rejects it with a reason. The supplier can withdraw an open proposal.
 */
final readonly class OrderChangeProposalService
{
    public function __construct(
        private SupplierSelfService $self,
        private PurchaseOrderAmendmentService $amendments,
        private OrderCollaborationNotifier $notifier,
        private SupplierPortalLedger $ledger,
    ) {}

    /**
     * The supplier proposes changes to one of its orders.
     *
     * @param  array{header_note?: ?string, lines: list<array{purchase_order_line_id: string, quantity?: string|int|float|null, unit_price?: string|int|float|null, delivery_date?: ?string, note?: ?string}>}  $data
     *
     * @throws OrderCollaborationException
     */
    public function propose(Supplier $supplier, string $orderId, array $data, ?string $portalUserId = null): OrderChangeProposal
    {
        $order = $this->self->purchaseOrder($supplier, $orderId);

        try {
            $proposal = DB::transaction(fn (): OrderChangeProposal => $this->store($supplier, $order, $data, $portalUserId));
        } catch (UniqueConstraintViolationException) {
            throw OrderCollaborationException::because('proposal_already_open');
        }

        $proposal->load('lines');
        $this->notifier->proposalSubmitted($proposal, $order, $supplier);

        return $proposal;
    }

    /**
     * The supplier takes back a proposal that nobody decided yet.
     *
     * @throws OrderCollaborationException
     */
    public function withdraw(Supplier $supplier, string $proposalId): OrderChangeProposal
    {
        return DB::transaction(function () use ($supplier, $proposalId): OrderChangeProposal {
            $proposal = $this->lockOwn($supplier, $proposalId);
            $this->assertPending($proposal);
            $proposal->update(['status' => ProposalStatus::Withdrawn->value, 'open_slot' => null, 'withdrawn_at' => now()]);
            $this->ledger->record('SUPPLIER_ORDER_CHANGE_WITHDRAWN', $proposal, ['supplier_id' => $proposal->supplier_id, 'purchase_order_id' => $proposal->purchase_order_id]);

            return $proposal->load('lines');
        });
    }

    /**
     * The buyer approves a proposal: the order is amended in the same transaction.
     *
     * @throws OrderCollaborationException
     */
    public function approve(OrderChangeProposal $proposal, string $actorId, ?string $note = null): OrderChangeProposal
    {
        $decided = DB::transaction(function () use ($proposal, $actorId, $note): OrderChangeProposal {
            $locked = OrderChangeProposal::query()->whereKey($proposal->id)->lockForUpdate()->firstOrFail();
            $this->assertPending($locked);
            $order = PurchaseOrder::query()->where('tenant_id', $locked->tenant_id)->findOrFail($locked->purchase_order_id);

            $confirmation = $this->amendments->apply($order, $locked, $actorId);

            $locked->update([
                'status' => ProposalStatus::Approved->value,
                'open_slot' => null,
                'decided_by' => $actorId,
                'decided_at' => now(),
                'decision_reason' => $note !== null && trim($note) !== '' ? trim($note) : null,
                'confirmation_id' => $confirmation?->id,
            ]);
            $this->ledger->record('SUPPLIER_ORDER_CHANGE_APPROVED', $locked, ['supplier_id' => $locked->supplier_id, 'purchase_order_id' => $locked->purchase_order_id, 'confirmation_id' => $confirmation?->id]);

            return $locked;
        });

        $this->notifyDecision($decided, true, null);

        return $decided->load('lines');
    }

    /**
     * The buyer rejects a proposal; the order stays as it was.
     *
     * @throws OrderCollaborationException
     */
    public function reject(OrderChangeProposal $proposal, string $actorId, string $reason): OrderChangeProposal
    {
        $decided = DB::transaction(function () use ($proposal, $actorId, $reason): OrderChangeProposal {
            $locked = OrderChangeProposal::query()->whereKey($proposal->id)->lockForUpdate()->firstOrFail();
            $this->assertPending($locked);
            $locked->update(['status' => ProposalStatus::Rejected->value, 'open_slot' => null, 'decided_by' => $actorId, 'decided_at' => now(), 'decision_reason' => $reason]);
            $this->ledger->record('SUPPLIER_ORDER_CHANGE_REJECTED', $locked, ['supplier_id' => $locked->supplier_id, 'purchase_order_id' => $locked->purchase_order_id]);

            return $locked;
        });

        $this->notifyDecision($decided, false, $reason);

        return $decided->load('lines');
    }

    /**
     * The proposals of the supplier, newest first; filters: status, purchase_order_id.
     *
     * @param  array{status?: ?string, purchase_order_id?: ?string}  $filters
     */
    public function paginateForSupplier(Supplier $supplier, array $filters, int $perPage): LengthAwarePaginator
    {
        return OrderChangeProposal::query()
            ->with(['lines', 'purchaseOrder'])
            ->where('tenant_id', $supplier->tenant_id)
            ->where('supplier_id', $supplier->id)
            ->when(! empty($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['purchase_order_id']), static fn ($query) => $query->where('purchase_order_id', (string) $filters['purchase_order_id']))
            ->orderByDesc('created_at')
            ->gridPaginate($perPage);
    }

    /**
     * A proposal of the supplier (404 for any other).
     */
    public function ownProposal(Supplier $supplier, string $proposalId): OrderChangeProposal
    {
        return OrderChangeProposal::query()
            ->with(['lines', 'purchaseOrder'])
            ->where('tenant_id', $supplier->tenant_id)
            ->where('supplier_id', $supplier->id)
            ->findOrFail($proposalId);
    }

    /**
     * The queue of the buyers, newest first; filters: status, supplier_id, purchase_order_id.
     *
     * @param  array{status?: ?string, supplier_id?: ?string, purchase_order_id?: ?string}  $filters
     */
    public function paginateForTenant(string $tenantId, array $filters, int $perPage): LengthAwarePaginator
    {
        return OrderChangeProposal::query()
            ->with(['lines', 'purchaseOrder', 'supplier'])
            ->where('tenant_id', $tenantId)
            ->when(! empty($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['supplier_id']), static fn ($query) => $query->where('supplier_id', (string) $filters['supplier_id']))
            ->when(! empty($filters['purchase_order_id']), static fn ($query) => $query->where('purchase_order_id', (string) $filters['purchase_order_id']))
            ->orderByDesc('created_at')
            ->gridPaginate($perPage);
    }

    public function forTenant(string $tenantId, string $proposalId): OrderChangeProposal
    {
        return OrderChangeProposal::query()->with(['lines', 'purchaseOrder', 'supplier'])->where('tenant_id', $tenantId)->findOrFail($proposalId);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function store(Supplier $supplier, PurchaseOrder $order, array $data, ?string $portalUserId): OrderChangeProposal
    {
        $locked = PurchaseOrder::query()->whereKey($order->id)->lockForUpdate()->firstOrFail();

        if (! in_array((string) $locked->status, OrderWorkspaceService::CollaborationStatuses, true)) {
            throw OrderCollaborationException::because('order_status_not_allowed', ['status' => (string) $locked->status]);
        }

        if (OrderChangeProposal::query()->where('purchase_order_id', $locked->id)->where('status', ProposalStatus::Pending->value)->exists()) {
            throw OrderCollaborationException::because('proposal_already_open');
        }

        $orderLines = PurchaseOrderLine::query()->where('purchase_order_id', $locked->id)->get()->keyBy(static fn (PurchaseOrderLine $line): string => (string) $line->id);
        $today = now()->toDateString();
        $rows = [];
        $seen = [];
        $changed = false;
        $originalTotal = '0.00';
        $proposedTotal = '0.00';
        $touched = [];

        foreach (array_values((array) $data['lines']) as $index => $input) {
            $lineId = (string) ($input['purchase_order_line_id'] ?? '');
            $line = $orderLines->get($lineId) ?? throw OrderCollaborationException::because('proposal_line_not_in_order', ['line' => $index + 1]);

            if (isset($seen[$lineId])) {
                throw OrderCollaborationException::because('proposal_line_duplicate', ['line' => $line->line_number]);
            }

            $seen[$lineId] = true;
            $quantity = $this->changedValue($input['quantity'] ?? null, (string) $line->quantity_ordered);
            $price = $this->changedValue($input['unit_price'] ?? null, (string) $line->unit_price);
            $date = $this->changedDate($input['delivery_date'] ?? null, $line->expected_delivery_date?->toDateString());
            $note = isset($input['note']) && trim((string) $input['note']) !== '' ? trim((string) $input['note']) : null;

            if ($quantity !== null && ! Decimal::isPositive($quantity)) {
                throw OrderCollaborationException::because('proposal_invalid_quantity', ['line' => $line->line_number]);
            }

            if ($quantity !== null && Decimal::cmp($quantity, (string) $line->quantity_received, 4) < 0) {
                throw OrderCollaborationException::because('proposal_quantity_below_received', ['line' => $line->line_number, 'received' => (string) $line->quantity_received]);
            }

            if ($date !== null && $date < $today) {
                throw OrderCollaborationException::because('proposal_date_in_past', ['line' => $line->line_number]);
            }

            if ($quantity === null && $price === null && $date === null && $note === null) {
                continue;
            }

            $changed = $changed || $quantity !== null || $price !== null || $date !== null;
            $touched[$lineId] = [$quantity ?? (string) $line->quantity_ordered, $price ?? (string) $line->unit_price];
            $rows[] = [
                'tenant_id' => $locked->tenant_id,
                'purchase_order_line_id' => $lineId,
                'line_number' => (int) $line->line_number,
                'description' => (string) $line->description,
                'uom' => (string) $line->uom,
                'original_quantity' => Decimal::of((string) $line->quantity_ordered, 4),
                'original_unit_price' => Decimal::of((string) $line->unit_price, 4),
                'original_delivery_date' => $line->expected_delivery_date?->toDateString(),
                'proposed_quantity' => $quantity,
                'proposed_unit_price' => $price,
                'proposed_delivery_date' => $date,
                'quantity_variance_percent' => $quantity !== null ? ProposalVariance::percent((string) $line->quantity_ordered, $quantity) : null,
                'price_variance_percent' => $price !== null ? ProposalVariance::percent((string) $line->unit_price, $price) : null,
                'delivery_variance_days' => $date !== null ? ProposalVariance::days($line->expected_delivery_date?->toDateString(), $date) : null,
                'note' => $note,
            ];
        }

        if (! $changed) {
            throw OrderCollaborationException::because('proposal_no_changes');
        }

        foreach ($orderLines as $lineId => $line) {
            $originalTotal = Decimal::add($originalTotal, (string) $line->line_net_amount, 2);
            $proposedTotal = Decimal::add($proposedTotal, isset($touched[$lineId]) ? Decimal::mul($touched[$lineId][0], $touched[$lineId][1], 2) : (string) $line->line_net_amount, 2);
        }

        $header = isset($data['header_note']) && trim((string) $data['header_note']) !== '' ? trim((string) $data['header_note']) : null;
        $proposal = OrderChangeProposal::create([
            'tenant_id' => $locked->tenant_id,
            'supplier_id' => $supplier->id,
            'purchase_order_id' => $locked->id,
            'status' => ProposalStatus::Pending->value,
            'open_slot' => OrderChangeProposal::OpenSlot,
            'header_note' => $header,
            'requested_by_user_id' => $portalUserId,
            'submitted_at' => now(),
            'original_total_net' => $originalTotal,
            'proposed_total_net' => $proposedTotal,
        ]);

        foreach ($rows as $row) {
            OrderChangeProposalLine::create([...$row, 'proposal_id' => $proposal->id]);
        }

        $this->ledger->record('SUPPLIER_ORDER_CHANGE_PROPOSED', $proposal, ['supplier_id' => $supplier->id, 'purchase_order_id' => $locked->id, 'lines' => count($rows)]);

        return $proposal;
    }

    /**
     * The proposed value, or null when it is absent or equals the current one (nothing to change).
     */
    private function changedValue(mixed $proposed, string $current): ?string
    {
        if ($proposed === null || $proposed === '') {
            return null;
        }

        $value = Decimal::of(is_string($proposed) || is_int($proposed) || is_float($proposed) ? $proposed : null, 4);

        return Decimal::cmp($value, $current, 4) === 0 ? null : $value;
    }

    private function changedDate(mixed $proposed, ?string $current): ?string
    {
        if (! is_string($proposed) || $proposed === '') {
            return null;
        }

        return $proposed === $current ? null : $proposed;
    }

    private function lockOwn(Supplier $supplier, string $proposalId): OrderChangeProposal
    {
        return OrderChangeProposal::query()
            ->where('tenant_id', $supplier->tenant_id)
            ->where('supplier_id', $supplier->id)
            ->whereKey($proposalId)
            ->lockForUpdate()
            ->firstOrFail();
    }

    /**
     * @throws OrderCollaborationException
     */
    private function assertPending(OrderChangeProposal $proposal): void
    {
        if ($proposal->status !== ProposalStatus::Pending) {
            throw OrderCollaborationException::because('proposal_not_pending', ['status' => $proposal->status->value]);
        }
    }

    private function notifyDecision(OrderChangeProposal $proposal, bool $approved, ?string $reason): void
    {
        $order = PurchaseOrder::query()->where('tenant_id', $proposal->tenant_id)->find($proposal->purchase_order_id);
        $supplier = Supplier::query()->where('tenant_id', $proposal->tenant_id)->find($proposal->supplier_id);

        if ($order !== null && $supplier !== null) {
            $this->notifier->proposalDecided($proposal, $order, $supplier, $approved, $reason);
        }
    }
}
